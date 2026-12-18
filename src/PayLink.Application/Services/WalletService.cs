using Microsoft.EntityFrameworkCore;
using PayLink.Application.Interfaces;
using PayLink.Domain.Entities;

namespace PayLink.Application.Services;

public class WalletService : IWalletService
{
    private readonly IPayLinkDbContext _context;

    public WalletService(IPayLinkDbContext context)
    {
        _context = context;
    }

    public async Task<decimal> TopUpAsync(int customerId, decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Top-up amount must be greater than zero.");
        }

        var wallet = await _context.Wallets.FirstOrDefaultAsync(w => w.CustomerId == customerId);
        if (wallet == null)
        {
            throw new InvalidOperationException("This customer has no wallet.");
        }

        // The top-up is not a separate number we edit - it is a new row in
        // the ledger. The balance will include it the next time it is summed.
        _context.Transactions.Add(new Transaction
        {
            WalletId = wallet.Id,
            Type = "Available",
            Amount = amount,
            Date = DateTime.UtcNow
        });

        // FR-25: every money movement gets an audit record.
        _context.AuditLogs.Add(new AuditLog
        {
            Entity = "Wallet",
            EntityId = wallet.Id.ToString(),
            Action = "ToppedUp",
            PerformedBy = "Customer",
            Date = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();

        var newBalance = await _context.Transactions
            .Where(t => t.WalletId == wallet.Id && t.Type == "Available")
            .SumAsync(t => t.Amount);

        return newBalance;
    }
}
