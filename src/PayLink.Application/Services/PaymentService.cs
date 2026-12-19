using System.Collections.Concurrent;
using Microsoft.EntityFrameworkCore;
using PayLink.Application.Billers;
using PayLink.Application.Events;
using PayLink.Application.Interfaces;
using PayLink.Application.PaymentStates;
using PayLink.Domain.Entities;

namespace PayLink.Application.Services;

// This class follows the steps in section 2.2 of the brief:
// limits -> fee and total -> fraud checks -> hold money -> call biller -> confirm.
// Every status change goes through TransitionTo, which asks the State
// pattern (PaymentStateMachine) whether that move is even allowed.
public class PaymentService : IPaymentService
{
    private readonly IPayLinkDbContext _context;
    private readonly IFeeService _feeService;
    private readonly IBillerAdapterResolver _billerAdapterResolver;
    private readonly IPaymentStateMachine _stateMachine;
    private readonly IFraudCheckService _fraudCheckService;
    private readonly IEventPublisher _eventPublisher;

    // Hard case 4: two payments from the same wallet at the same moment must
    // not both pass the balance check. One lock per wallet id serializes the
    // check-then-hold section. NOTE: this only protects a single process -
    // running several Api instances still needs a database-level lock.
    private static readonly ConcurrentDictionary<int, SemaphoreSlim> _walletLocks = new();

    public PaymentService(IPayLinkDbContext context, IFeeService feeService,
        IBillerAdapterResolver billerAdapterResolver, IPaymentStateMachine stateMachine,
        IFraudCheckService fraudCheckService, IEventPublisher eventPublisher)
    {
        _context = context;
        _feeService = feeService;
        _billerAdapterResolver = billerAdapterResolver;
        _stateMachine = stateMachine;
        _fraudCheckService = fraudCheckService;
        _eventPublisher = eventPublisher;
    }

    public async Task<Payment> PayAsync(int customerId, int serviceId, decimal amountDue, int? agentId, string idempotencyKey, string billerInput)
    {
        // Step 1: the same request sent twice returns the first result (FR-10).
        var existingPayment = await _context.Payments
            .FirstOrDefaultAsync(p => p.IdempotencyKey == idempotencyKey);
        if (existingPayment != null)
        {
            return existingPayment;
        }

        var customer = await _context.Customers.FindAsync(customerId)
            ?? throw new KeyNotFoundException("Customer not found.");

        var wallet = await _context.Wallets.FirstOrDefaultAsync(w => w.CustomerId == customerId)
            ?? throw new KeyNotFoundException("This customer has no wallet.");

        var service = await _context.Services.FindAsync(serviceId)
            ?? throw new KeyNotFoundException("Service not found.");

        var biller = await _context.Billers.FindAsync(service.BillerId)
            ?? throw new KeyNotFoundException("Biller not found.");

        // Step 2: fee and total (bill inquiry already happened before this call).
        var fee = await _feeService.CalculateFeeAsync(serviceId, amountDue);
        var total = amountDue + fee;

        // Step 3: validation and fraud checks. Any failure here creates a
        // Rejected payment (so support can see it) and stops - no money moves.
        if (amountDue < service.MinAmount || amountDue > service.MaxAmount)
        {
            return await RejectAsync(customer.Id, wallet.Id, serviceId, agentId, amountDue, fee, total, idempotencyKey,
                $"Amount must be between {service.MinAmount} and {service.MaxAmount} EGP for this service.");
        }

        // Blocked account -> velocity -> daily limit, as a Chain of Responsibility.
        var fraudResult = await _fraudCheckService.RunChecksAsync(customer, total);
        if (!fraudResult.Passed)
        {
            return await RejectAsync(customer.Id, wallet.Id, serviceId, agentId, amountDue, fee, total, idempotencyKey,
                fraudResult.Reason!);
        }

        // Step 4+5: check the balance and hold the money as one locked section,
        // so two requests for the same wallet cannot both see "enough money".
        var walletLock = _walletLocks.GetOrAdd(wallet.Id, _ => new SemaphoreSlim(1, 1));
        await walletLock.WaitAsync();
        Payment payment;
        try
        {
            var availableBalance = await GetAvailableBalanceAsync(wallet.Id);
            if (availableBalance < total)
            {
                return await RejectAsync(customer.Id, wallet.Id, serviceId, agentId, amountDue, fee, total, idempotencyKey,
                    "Not enough money in the wallet.");
            }

            payment = new Payment
            {
                IdempotencyKey = idempotencyKey,
                CustomerId = customer.Id,
                WalletId = wallet.Id,
                AgentId = agentId,
                ServiceId = serviceId,
                AmountDue = amountDue,
                Fee = fee,
                Total = total,
                Status = "Initiated",
                Date = DateTime.UtcNow
            };
            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();
            AddHistory(payment.Id, "Initiated", null);

            // Hold the money - move it out of Available and into Held. Not spent yet.
            _context.Transactions.Add(new Transaction { WalletId = wallet.Id, Type = "Available", Amount = -total, PaymentId = payment.Id, Date = DateTime.UtcNow });
            _context.Transactions.Add(new Transaction { WalletId = wallet.Id, Type = "Held", Amount = total, PaymentId = payment.Id, Date = DateTime.UtcNow });
            TransitionTo(payment, "FundsHeld", "Money held while we contact the biller.");
            await _context.SaveChangesAsync();
        }
        finally
        {
            walletLock.Release();
        }

        // Step 6: call the biller, through its adapter. PaymentService does
        // not know or care whether that is REST, SOAP-style XML or anything
        // else - that is the whole point of the Adapter pattern.
        TransitionTo(payment, "SentToBiller", null);
        await _context.SaveChangesAsync();

        var adapter = _billerAdapterResolver.Resolve(biller.Name);
        var timeoutSeconds = await GetBillerTimeoutSecondsAsync();

        var payTask = adapter.PayAsync(amountDue, billerInput);
        var finishedFirst = await Task.WhenAny(payTask, Task.Delay(TimeSpan.FromSeconds(timeoutSeconds)));

        if (finishedFirst != payTask)
        {
            // Hard case 2: the biller did not answer in time. The money stays
            // held - we do not know yet if it went through - until a later
            // callback or manual check resolves it (FR per section 2.5).
            TransitionTo(payment, "Unknown", "No answer from the biller within the timeout.");
            await _context.SaveChangesAsync();
            return payment;
        }

        var result = await payTask;
        if (!result.Success)
        {
            await FailAndRefundAsync(wallet, payment, result.ErrorMessage ?? "The biller refused the payment.");
        }
        else
        {
            await CompletePaymentAsync(wallet, payment, result.Reference);
        }

        return payment;
    }

    public async Task<Payment> HandleCallbackAsync(long paymentId, bool success, string? reference, string? reason)
    {
        var payment = await _context.Payments.FindAsync(paymentId)
            ?? throw new KeyNotFoundException("Payment not found.");

        // Hard case 6: a second callback for a payment that is already
        // finished is ignored and logged, not reprocessed.
        if (payment.Status is "Completed" or "Refunded" or "Rejected")
        {
            _context.AuditLogs.Add(new AuditLog
            {
                Entity = "Payment",
                EntityId = payment.Id.ToString(),
                Action = "DuplicateCallbackIgnored",
                PerformedBy = "System",
                Date = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();
            return payment;
        }

        var wallet = await _context.Wallets.FindAsync(payment.WalletId)
            ?? throw new KeyNotFoundException("Wallet not found.");

        if (success)
        {
            await CompletePaymentAsync(wallet, payment, reference);
        }
        else
        {
            await FailAndRefundAsync(wallet, payment, reason ?? "Biller callback reported failure.");
        }

        return payment;
    }

    public async Task<Payment> RefundCompletedPaymentAsync(long paymentId, string reason)
    {
        var payment = await _context.Payments.FindAsync(paymentId)
            ?? throw new KeyNotFoundException("Payment not found.");

        if (payment.Status != "Completed")
        {
            throw new InvalidOperationException("Only a completed payment can be refunded this way.");
        }

        var wallet = await _context.Wallets.FindAsync(payment.WalletId)
            ?? throw new KeyNotFoundException("Wallet not found.");

        // Give the money back to the wallet, then record the refund.
        _context.Transactions.Add(new Transaction { WalletId = wallet.Id, Type = "Available", Amount = payment.Total, PaymentId = payment.Id, Date = DateTime.UtcNow });
        TransitionTo(payment, "Refunded", reason);

        _context.AuditLogs.Add(new AuditLog
        {
            Entity = "Payment",
            EntityId = payment.Id.ToString(),
            Action = "RefundedAfterCompletion",
            PerformedBy = "Support",
            Date = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();
        await _eventPublisher.PublishPaymentFinishedAsync(new PaymentFinishedEvent(payment.Id, "Failed")); // reuse the "money returned" template

        return payment;
    }

    public async Task<Payment> RetryUnknownPaymentAsync(long paymentId)
    {
        var payment = await _context.Payments.FindAsync(paymentId)
            ?? throw new KeyNotFoundException("Payment not found.");

        if (payment.Status != "Unknown")
        {
            return payment;
        }

        var service = await _context.Services.FindAsync(payment.ServiceId)
            ?? throw new KeyNotFoundException("Service not found.");
        var biller = await _context.Billers.FindAsync(service.BillerId)
            ?? throw new KeyNotFoundException("Biller not found.");
        var adapter = _billerAdapterResolver.Resolve(biller.Name);

        payment.RetryCount++;
        var result = await adapter.PayAsync(payment.Total, "RETRY");

        if (result.Success)
        {
            return await HandleCallbackAsync(paymentId, true, result.Reference, null);
        }

        if (payment.RetryCount >= 3)
        {
            return await HandleCallbackAsync(paymentId, false, null, "Still unknown after 3 retries.");
        }

        await _context.SaveChangesAsync(); // persist RetryCount, payment stays Unknown
        return payment;
    }

    private async Task CompletePaymentAsync(Wallet wallet, Payment payment, string? reference)
    {
        // Step 7b: the biller confirms. The hold becomes a final, spent charge.
        payment.BillerReference = reference;
        _context.Transactions.Add(new Transaction { WalletId = wallet.Id, Type = "Held", Amount = -payment.Total, PaymentId = payment.Id, Date = DateTime.UtcNow });
        TransitionTo(payment, "Completed", "Biller confirmed the payment.");

        // Step 8: pay the agent's commission, if an agent made this payment (FR-17).
        if (payment.AgentId.HasValue)
        {
            await CreditAgentCommissionAsync(payment.AgentId.Value, payment.Id, payment.Fee);
        }

        // Step 9: audit trail - every money movement is recorded with who, when, why (FR-25).
        _context.AuditLogs.Add(new AuditLog
        {
            Entity = "Payment",
            EntityId = payment.Id.ToString(),
            Action = "Completed",
            PerformedBy = "System",
            Date = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();

        // Tell every notification channel the payment succeeded (FR-22).
        await _eventPublisher.PublishPaymentFinishedAsync(new PaymentFinishedEvent(payment.Id, "Completed"));
    }

    private async Task FailAndRefundAsync(Wallet wallet, Payment payment, string reason)
    {
        // Step 7a: the biller refused - release the hold back to the wallet.
        TransitionTo(payment, "Failed", reason);

        _context.Transactions.Add(new Transaction { WalletId = wallet.Id, Type = "Held", Amount = -payment.Total, PaymentId = payment.Id, Date = DateTime.UtcNow });
        _context.Transactions.Add(new Transaction { WalletId = wallet.Id, Type = "Available", Amount = payment.Total, PaymentId = payment.Id, Date = DateTime.UtcNow });
        TransitionTo(payment, "Refunded", "Hold released back to the wallet.");

        await _context.SaveChangesAsync();

        // Tell every notification channel the payment failed (FR-22).
        await _eventPublisher.PublishPaymentFinishedAsync(new PaymentFinishedEvent(payment.Id, "Failed"));
    }

    // FR-17: the agent earns 40% of the service fee. Agents are paid through
    // their own wallet, same as customers (a Transaction, not a stored balance).
    private async Task CreditAgentCommissionAsync(int agentId, long paymentId, decimal fee)
    {
        var amount = fee * 0.40m;
        _context.Commissions.Add(new Commission { PaymentId = paymentId, AgentId = agentId, Amount = amount });

        var agentWallet = await _context.Wallets.FirstOrDefaultAsync(w => w.AgentId == agentId);
        if (agentWallet != null)
        {
            _context.Transactions.Add(new Transaction { WalletId = agentWallet.Id, Type = "Available", Amount = amount, PaymentId = paymentId, Date = DateTime.UtcNow });
        }
    }

    private async Task<Payment> RejectAsync(int customerId, int walletId, int serviceId, int? agentId,
        decimal amountDue, decimal fee, decimal total, string idempotencyKey, string reason)
    {
        var payment = new Payment
        {
            IdempotencyKey = idempotencyKey,
            CustomerId = customerId,
            WalletId = walletId,
            AgentId = agentId,
            ServiceId = serviceId,
            AmountDue = amountDue,
            Fee = fee,
            Total = total,
            Status = "Initiated",
            Date = DateTime.UtcNow
        };
        _context.Payments.Add(payment);
        await _context.SaveChangesAsync();
        AddHistory(payment.Id, "Initiated", null);

        TransitionTo(payment, "Rejected", reason);
        await _context.SaveChangesAsync();
        return payment;
    }

    // Every status change in this class goes through here, so none of them
    // can skip a step the state diagram (section 2.5) does not allow.
    private void TransitionTo(Payment payment, string nextStatus, string? reason)
    {
        _stateMachine.EnsureTransitionAllowed(payment.Status, nextStatus);
        payment.Status = nextStatus;
        AddHistory(payment.Id, nextStatus, reason);
    }

    private void AddHistory(long paymentId, string status, string? reason)
    {
        _context.PaymentHistories.Add(new PaymentHistory
        {
            PaymentId = paymentId,
            Status = status,
            Reason = reason,
            Date = DateTime.UtcNow
        });
    }

    private async Task<decimal> GetAvailableBalanceAsync(int walletId)
    {
        return await _context.Transactions
            .Where(t => t.WalletId == walletId && t.Type == "Available")
            .SumAsync(t => (decimal?)t.Amount) ?? 0m;
    }

    private async Task<int> GetBillerTimeoutSecondsAsync()
    {
        var setting = await _context.Settings.FindAsync("BillerTimeoutSeconds");
        return setting == null ? 10 : int.Parse(setting.SettingValue);
    }
}
