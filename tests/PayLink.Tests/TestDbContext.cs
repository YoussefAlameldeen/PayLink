using Microsoft.EntityFrameworkCore;
using PayLink.Application.Interfaces;
using PayLink.Domain.Entities;

namespace PayLink.Tests;

// In-memory stand-in for PayLinkDbContext, so tests do not need SQL Server.
public class TestDbContext : DbContext, IPayLinkDbContext
{
    public TestDbContext(DbContextOptions<TestDbContext> options) : base(options) { }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Agent> Agents => Set<Agent>();
    public DbSet<Wallet> Wallets => Set<Wallet>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<PaymentHistory> PaymentHistories => Set<PaymentHistory>();
    public DbSet<Fee> Fees => Set<Fee>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<Biller> Billers => Set<Biller>();
    public DbSet<Setting> Settings => Set<Setting>();
    public DbSet<Commission> Commissions => Set<Commission>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<Settlement> Settlements => Set<Settlement>();
    public DbSet<SettlementItem> SettlementItems => Set<SettlementItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Setting>().HasKey(s => s.SettingKey);
    }

    public static TestDbContext Create()
    {
        var options = new DbContextOptionsBuilder<TestDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new TestDbContext(options);
    }
}
