using PayLink.Application.Billers;
using PayLink.Application.Notifications;
using PayLink.Application.PaymentStates;
using PayLink.Application.Services;
using PayLink.Application.Services.FeeStrategies;
using PayLink.Domain.Entities;

namespace PayLink.Tests;

// A fast, fully wired PaymentService for tests: in-memory DB, real
// strategies/adapters/state machine/fraud chain, mock notification gateways.
public static class PaymentServiceTestHelper
{
    public static (TestDbContext db, PaymentService service) Build(IBillerAdapter? extraAdapter = null, bool slowBiller = false)
    {
        var db = TestDbContext.Create();

        foreach (var (key, value) in new[]
        {
            ("BasicDailyLimit", "5000"), ("VerifiedDailyLimit", "30000"),
            ("MinPaymentAmount", "5"), ("MaxPaymentAmount", "10000"),
            ("VelocityMaxPayments", "5"), ("VelocityWindowSeconds", "60"), ("VelocityBlockMinutes", "10"),
            ("BillerTimeoutSeconds", slowBiller ? "0" : "10"), ("NotificationMaxRetries", "3")
        })
        {
            db.Settings.Add(new Setting { SettingKey = key, SettingValue = value });
        }

        var biller = new Biller { Name = "ElectroCo", IsActive = true };
        db.Billers.Add(biller);
        db.SaveChanges();
        var service = new Service { BillerId = biller.Id, MinAmount = 5, MaxAmount = 10000 };
        db.Services.Add(service);
        db.SaveChanges();
        db.Fees.Add(new Fee { ServiceId = service.Id, Type = "Fixed", Amount = 2.50m });
        db.SaveChanges();

        IFeeStrategy[] feeStrategies = { new FixedFeeStrategy(), new PercentageFeeStrategy(), new TieredFeeStrategy() };
        var feeService = new FeeService(db, feeStrategies);

        var adapters = new List<IBillerAdapter> { new ElectroCoAdapter() };
        if (extraAdapter != null) adapters.Add(extraAdapter);
        var billerResolver = new BillerAdapterResolver(adapters);

        var stateMachine = new PaymentStateMachine();
        var fraudCheckService = new FraudCheckService(db);
        var notifier = new PaymentNotifier(new IPaymentObserver[]
        {
            new SmsObserver(db, new MockSmsGateway()),
            new PushObserver(db, new MockPushGateway())
        });

        var eventPublisher = new InProcessEventPublisher(db, notifier);
        var paymentService = new PaymentService(db, feeService, billerResolver, stateMachine, fraudCheckService, eventPublisher);
        return (db, paymentService);
    }

    public static (Customer customer, Wallet wallet) SeedCustomerWithWallet(TestDbContext db, decimal topUpAmount)
    {
        var customer = new Customer { Name = "Test Customer", Phone = "0100000000", VerificationLevel = "Basic" };
        db.Customers.Add(customer);
        db.SaveChanges();

        var wallet = new Wallet { CustomerId = customer.Id };
        db.Wallets.Add(wallet);
        db.SaveChanges();

        db.Transactions.Add(new Transaction { WalletId = wallet.Id, Type = "Available", Amount = topUpAmount, Date = DateTime.UtcNow });
        db.SaveChanges();

        return (customer, wallet);
    }

    public static int GetServiceId(TestDbContext db) => db.Services.First().Id;
}
