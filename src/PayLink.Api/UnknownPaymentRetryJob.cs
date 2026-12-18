using Microsoft.EntityFrameworkCore;
using PayLink.Application.Services;
using PayLink.Infrastructure.Data;

namespace PayLink.Api;

// FR-13: re-query a payment stuck as Unknown 1, 5 and 15 minutes after it
// happened, then give up (RetryUnknownPaymentAsync fails/refunds at 3 tries).
public class UnknownPaymentRetryJob : BackgroundService
{
    private static readonly int[] RetryDelayMinutes = { 1, 5, 15 };
    private readonly IServiceProvider _services;

    public UnknownPaymentRetryJob(IServiceProvider services)
    {
        _services = services;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using (var scope = _services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<PayLinkDbContext>();
                var paymentService = scope.ServiceProvider.GetRequiredService<IPaymentService>();

                var unknownPayments = await context.Payments
                    .Where(p => p.Status == "Unknown")
                    .ToListAsync(stoppingToken);

                foreach (var payment in unknownPayments)
                {
                    if (payment.RetryCount >= RetryDelayMinutes.Length)
                    {
                        continue;
                    }

                    var dueAt = payment.Date.AddMinutes(RetryDelayMinutes[payment.RetryCount]);
                    if (DateTime.UtcNow >= dueAt)
                    {
                        await paymentService.RetryUnknownPaymentAsync(payment.Id);
                    }
                }
            }

            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken).ContinueWith(_ => { });
        }
    }
}
