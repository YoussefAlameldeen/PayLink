using Microsoft.EntityFrameworkCore;
using PayLink.Application.Billers;
using PayLink.Domain.Entities;
using Xunit;

namespace PayLink.Tests;

// One test per hard case in section 2.7 of the brief.
public class HardCaseTests
{
    [Fact]
    public async Task HardCase1_duplicate_request_returns_the_first_result()
    {
        var (db, service) = PaymentServiceTestHelper.Build();
        var (customer, _) = PaymentServiceTestHelper.SeedCustomerWithWallet(db, 1000);
        var serviceId = PaymentServiceTestHelper.GetServiceId(db);

        var first = await service.PayAsync(customer.Id, serviceId, 50, null, "dup-key", "");
        var second = await service.PayAsync(customer.Id, serviceId, 50, null, "dup-key", "");

        Assert.Equal(first.Id, second.Id);
        Assert.Equal(1, await db.Payments.CountAsync());
    }

    [Fact]
    public async Task HardCase2_biller_does_not_answer_in_time_becomes_Unknown()
    {
        var (db, service) = PaymentServiceTestHelper.Build(new SlowBillerAdapter(), slowBiller: true);
        var (customer, _) = PaymentServiceTestHelper.SeedCustomerWithWallet(db, 1000);

        // Point this service at the slow biller.
        var slowBiller = new Biller { Name = "SlowCo", IsActive = true };
        db.Billers.Add(slowBiller);
        await db.SaveChangesAsync();
        var slowService = new PayLink.Domain.Entities.Service { BillerId = slowBiller.Id, MinAmount = 5, MaxAmount = 10000 };
        db.Services.Add(slowService);
        await db.SaveChangesAsync();
        db.Fees.Add(new Fee { ServiceId = slowService.Id, Type = "Fixed", Amount = 2.50m });
        await db.SaveChangesAsync();

        var payment = await service.PayAsync(customer.Id, slowService.Id, 50, null, "slow-key", "");

        Assert.Equal("Unknown", payment.Status);
    }

    [Fact]
    public async Task HardCase3_biller_refuses_money_is_released_with_a_clear_reason()
    {
        var (db, service) = PaymentServiceTestHelper.Build();
        var (customer, wallet) = PaymentServiceTestHelper.SeedCustomerWithWallet(db, 1000);
        var serviceId = PaymentServiceTestHelper.GetServiceId(db);

        var payment = await service.PayAsync(customer.Id, serviceId, 50, null, "fail-key", "FAIL");

        Assert.Equal("Refunded", payment.Status);
        Assert.NotNull((await db.PaymentHistories.FirstOrDefaultAsync(h => h.PaymentId == payment.Id && h.Status == "Failed"))?.Reason);

        var balance = await db.Transactions.Where(t => t.WalletId == wallet.Id && t.Type == "Available").SumAsync(t => t.Amount);
        Assert.Equal(1000, balance); // fully back to where it started
    }

    [Fact]
    public async Task HardCase4_two_payments_at_once_cannot_both_overdraw_the_wallet()
    {
        var (db, service) = PaymentServiceTestHelper.Build();
        var (customer, wallet) = PaymentServiceTestHelper.SeedCustomerWithWallet(db, 60); // only enough for one 52.50 payment
        var serviceId = PaymentServiceTestHelper.GetServiceId(db);

        var task1 = service.PayAsync(customer.Id, serviceId, 50, null, "race-1", "");
        var task2 = service.PayAsync(customer.Id, serviceId, 50, null, "race-2", "");
        var results = await Task.WhenAll(task1, task2);

        var succeeded = results.Count(p => p.Status is "Completed" or "FundsHeld" or "SentToBiller" or "Unknown");
        var rejected = results.Count(p => p.Status == "Rejected");

        Assert.Equal(1, succeeded);
        Assert.Equal(1, rejected);

        var balance = await db.Transactions.Where(t => t.WalletId == wallet.Id && t.Type == "Available").SumAsync(t => t.Amount);
        Assert.True(balance >= 0, "Wallet must never go negative.");
    }

    [Fact]
    public async Task HardCase5_notification_provider_down_payment_still_completes_and_is_marked_undelivered()
    {
        var db = TestDbContext.Create();
        db.Settings.Add(new Setting { SettingKey = "NotificationMaxRetries", SettingValue = "3" });
        await db.SaveChangesAsync();

        var failingGateway = new AlwaysFailingSmsGateway();
        var observer = new PayLink.Application.Notifications.SmsObserver(db, failingGateway);
        var payment = new Payment { Id = 1, CustomerId = 1, Total = 50, Status = "Completed" };

        await observer.NotifyAsync(payment, "Completed");

        var notification = await db.Notifications.FirstAsync();
        Assert.Equal("Undelivered", notification.Status);
        Assert.Equal(4, failingGateway.AttemptCount); // 1 try + 3 retries
    }

    [Fact]
    public async Task HardCase6_duplicate_callback_on_a_finished_payment_is_ignored()
    {
        var (db, service) = PaymentServiceTestHelper.Build();
        var (customer, _) = PaymentServiceTestHelper.SeedCustomerWithWallet(db, 1000);
        var serviceId = PaymentServiceTestHelper.GetServiceId(db);

        var payment = await service.PayAsync(customer.Id, serviceId, 50, null, "cb-key", "");
        Assert.Equal("Completed", payment.Status);

        var secondCallback = await service.HandleCallbackAsync(payment.Id, true, "SECOND-REF", null);

        Assert.Equal("Completed", secondCallback.Status);
        Assert.NotEqual("SECOND-REF", secondCallback.BillerReference); // not overwritten
        Assert.Equal(1, await db.AuditLogs.CountAsync(a => a.Action == "DuplicateCallbackIgnored"));
    }

    [Fact]
    public async Task HardCase7_settlement_file_disagrees_with_our_records_gets_flagged()
    {
        var (db, service) = PaymentServiceTestHelper.Build();
        var (customer, _) = PaymentServiceTestHelper.SeedCustomerWithWallet(db, 1000);
        var serviceId = PaymentServiceTestHelper.GetServiceId(db);

        // A payment we think failed, but the settlement file says it was paid.
        var payment = await service.PayAsync(customer.Id, serviceId, 50, null, "recon-key", "FAIL");
        payment.BillerReference = "ELC-GHOST";
        await db.SaveChangesAsync();

        var reconciliation = new PayLink.Application.Services.ReconciliationService(db);
        var items = await reconciliation.RunAsync(1, DateTime.UtcNow,
            new List<PayLink.Application.Services.SettlementFileLine> { new("ELC-GHOST", 52.50m) });

        Assert.True(items.Single().IsFlagged);
    }

    [Fact]
    public async Task HardCase8_adding_a_new_biller_needs_no_change_to_PaymentService()
    {
        var newAdapter = new GenericTestBillerAdapter();
        var (db, service) = PaymentServiceTestHelper.Build(newAdapter);
        var (customer, _) = PaymentServiceTestHelper.SeedCustomerWithWallet(db, 1000);

        var biller = new Biller { Name = "GenericTestBiller", IsActive = true };
        db.Billers.Add(biller);
        await db.SaveChangesAsync();
        var newService = new PayLink.Domain.Entities.Service { BillerId = biller.Id, MinAmount = 5, MaxAmount = 10000 };
        db.Services.Add(newService);
        await db.SaveChangesAsync();
        db.Fees.Add(new Fee { ServiceId = newService.Id, Type = "Fixed", Amount = 1m });
        await db.SaveChangesAsync();

        var payment = await service.PayAsync(customer.Id, newService.Id, 20, null, "new-biller-key", "");

        Assert.Equal("Completed", payment.Status);
    }
}
