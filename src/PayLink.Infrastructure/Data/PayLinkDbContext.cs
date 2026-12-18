using Microsoft.EntityFrameworkCore;
using PayLink.Application.Interfaces;
using PayLink.Domain.Entities;

namespace PayLink.Infrastructure.Data;

// This class is the link between our C# classes and the database.
// One DbSet per table from database/schema.sql.
// It implements IPayLinkDbContext so the Application layer can use it
// without knowing it is EF Core underneath.
public class PayLinkDbContext : DbContext, IPayLinkDbContext
{
    public PayLinkDbContext(DbContextOptions<PayLinkDbContext> options) : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Agent> Agents => Set<Agent>();
    public DbSet<Wallet> Wallets => Set<Wallet>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<Biller> Billers => Set<Biller>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<Fee> Fees => Set<Fee>();
    public DbSet<Setting> Settings => Set<Setting>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<PaymentHistory> PaymentHistories => Set<PaymentHistory>();
    public DbSet<Commission> Commissions => Set<Commission>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<Settlement> Settlements => Set<Settlement>();
    public DbSet<SettlementItem> SettlementItems => Set<SettlementItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Setting has no Id column - its primary key is SettingKey.
        modelBuilder.Entity<Setting>().HasKey(s => s.SettingKey);

        // Every money column is DECIMAL(18,2), matching database/schema.sql.
        modelBuilder.Entity<Transaction>().Property(t => t.Amount).HasPrecision(18, 2);
        modelBuilder.Entity<Service>().Property(s => s.MinAmount).HasPrecision(18, 2);
        modelBuilder.Entity<Service>().Property(s => s.MaxAmount).HasPrecision(18, 2);
        modelBuilder.Entity<Fee>().Property(f => f.Amount).HasPrecision(18, 2);
        modelBuilder.Entity<Fee>().Property(f => f.Percentage).HasPrecision(5, 2);
        modelBuilder.Entity<Fee>().Property(f => f.MinimumFee).HasPrecision(18, 2);
        modelBuilder.Entity<Fee>().Property(f => f.TierThreshold).HasPrecision(18, 2);
        modelBuilder.Entity<Fee>().Property(f => f.TierAmountAbove).HasPrecision(18, 2);
        modelBuilder.Entity<Payment>().Property(p => p.AmountDue).HasPrecision(18, 2);
        modelBuilder.Entity<Payment>().Property(p => p.Fee).HasPrecision(18, 2);
        modelBuilder.Entity<Payment>().Property(p => p.Total).HasPrecision(18, 2);
        modelBuilder.Entity<Commission>().Property(c => c.Amount).HasPrecision(18, 2);
        modelBuilder.Entity<SettlementItem>().Property(si => si.Amount).HasPrecision(18, 2);
    }
}
