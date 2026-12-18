using Microsoft.EntityFrameworkCore;
using PayLink.Domain.Entities;

namespace PayLink.Application.Interfaces;

// The Application layer talks to the database only through this interface.
// It does not know EF Core's PayLinkDbContext exists - that class lives in
// Infrastructure, and it implements this interface.
public interface IPayLinkDbContext
{
    DbSet<Customer> Customers { get; }
    DbSet<Agent> Agents { get; }
    DbSet<Wallet> Wallets { get; }
    DbSet<Transaction> Transactions { get; }
    DbSet<Payment> Payments { get; }
    DbSet<PaymentHistory> PaymentHistories { get; }
    DbSet<Fee> Fees { get; }
    DbSet<Service> Services { get; }
    DbSet<Biller> Billers { get; }
    DbSet<Setting> Settings { get; }
    DbSet<Commission> Commissions { get; }
    DbSet<AuditLog> AuditLogs { get; }
    DbSet<Notification> Notifications { get; }
    DbSet<Settlement> Settlements { get; }
    DbSet<SettlementItem> SettlementItems { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
