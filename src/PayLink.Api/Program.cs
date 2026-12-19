using Microsoft.EntityFrameworkCore;
using PayLink.Application.Billers;
using PayLink.Application.Interfaces;
using PayLink.Application.Notifications;
using PayLink.Application.PaymentStates;
using PayLink.Application.Services;
using PayLink.Application.Services.FeeStrategies;
using PayLink.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<PayLinkDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("PayLinkDb")));

// The Application layer asks for IPayLinkDbContext - give it the real PayLinkDbContext.
builder.Services.AddScoped<IPayLinkDbContext>(provider => provider.GetRequiredService<PayLinkDbContext>());

builder.Services.AddScoped<IWalletService, WalletService>();

// The three fee strategies - FeeService picks the right one at runtime.
builder.Services.AddScoped<IFeeStrategy, FixedFeeStrategy>();
builder.Services.AddScoped<IFeeStrategy, PercentageFeeStrategy>();
builder.Services.AddScoped<IFeeStrategy, TieredFeeStrategy>();
builder.Services.AddScoped<IFeeService, FeeService>();

// One adapter per biller - PaymentService resolves the right one by name.
builder.Services.AddScoped<IBillerAdapter, ElectroCoAdapter>();
builder.Services.AddScoped<IBillerAdapter, AquaCoAdapter>();
builder.Services.AddScoped<IBillerAdapter, TopUpNetAdapter>();
builder.Services.AddScoped<IBillerAdapterResolver, BillerAdapterResolver>();

// State pattern: one object per box in the payment life cycle diagram.
builder.Services.AddSingleton<IPaymentStateMachine, PaymentStateMachine>();

// Chain of Responsibility: blocked account -> velocity -> daily limit.
builder.Services.AddScoped<IFraudCheckService, FraudCheckService>();

// Observer pattern: PaymentService raises one event, both channels react.
builder.Services.AddScoped<ISmsGateway, MockSmsGateway>();
builder.Services.AddScoped<IPushGateway, MockPushGateway>();
builder.Services.AddScoped<IPaymentObserver, SmsObserver>();
builder.Services.AddScoped<IPaymentObserver, PushObserver>();
builder.Services.AddScoped<IPaymentNotifier, PaymentNotifier>();

// Notifications are event-driven: PaymentService only publishes, this
// consumer is what actually sends the SMS/push (section 3.4 architecture evolution).
var rabbitMqHost = builder.Configuration["RabbitMq:HostName"] ?? "localhost";
builder.Services.AddSingleton<PayLink.Application.Events.IEventPublisher>(
    _ => new PayLink.Infrastructure.Messaging.RabbitMqEventPublisher(rabbitMqHost));
builder.Services.AddHostedService(provider => new PayLink.Api.RabbitMqNotificationConsumer(provider, rabbitMqHost));

builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddHostedService<PayLink.Api.UnknownPaymentRetryJob>();

builder.Services.AddScoped<IReconciliationService, ReconciliationService>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Apply any pending migrations on startup, so a fresh Docker container
// (or a fresh CI database) does not need a manual `dotnet ef database update`.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PayLinkDbContext>();
    if (db.Database.IsRelational())
    {
        db.Database.Migrate(); // the integration-test factory swaps in an InMemory provider, which skips this
    }

    // The business-rule settings from section 2.6 of the brief. Inserted once,
    // the first time the Settings table is empty (fresh Docker container, fresh CI database).
    if (!db.Settings.Any())
    {
        db.Settings.AddRange(
            new PayLink.Domain.Entities.Setting { SettingKey = "BasicDailyLimit", SettingValue = "5000" },
            new PayLink.Domain.Entities.Setting { SettingKey = "VerifiedDailyLimit", SettingValue = "30000" },
            new PayLink.Domain.Entities.Setting { SettingKey = "MinPaymentAmount", SettingValue = "5" },
            new PayLink.Domain.Entities.Setting { SettingKey = "MaxPaymentAmount", SettingValue = "10000" },
            new PayLink.Domain.Entities.Setting { SettingKey = "VelocityMaxPayments", SettingValue = "5" },
            new PayLink.Domain.Entities.Setting { SettingKey = "VelocityWindowSeconds", SettingValue = "60" },
            new PayLink.Domain.Entities.Setting { SettingKey = "VelocityBlockMinutes", SettingValue = "10" },
            new PayLink.Domain.Entities.Setting { SettingKey = "BillerTimeoutSeconds", SettingValue = "10" },
            new PayLink.Domain.Entities.Setting { SettingKey = "NotificationMaxRetries", SettingValue = "3" }
        );
        db.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();
app.MapGet("/health", () => Results.Ok("Healthy")); // used by CI's post-deploy check

app.Run();

// Exposed so WebApplicationFactory<Program> can host this app in integration tests.
public partial class Program { }
