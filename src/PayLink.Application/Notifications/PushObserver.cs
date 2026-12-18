using PayLink.Application.Interfaces;
using PayLink.Domain.Entities;

namespace PayLink.Application.Notifications;

public class PushObserver : IPaymentObserver
{
    private readonly IPayLinkDbContext _context;
    private readonly IPushGateway _gateway;

    public PushObserver(IPayLinkDbContext context, IPushGateway gateway)
    {
        _context = context;
        _gateway = gateway;
    }

    public async Task NotifyAsync(Payment payment, string eventType)
    {
        var message = NotificationTemplates.Build(payment, eventType);
        var maxRetries = await GetMaxRetriesAsync();

        var attempts = 0;
        var sent = false;
        while (attempts <= maxRetries && !sent)
        {
            sent = await _gateway.SendAsync(message);
            attempts++;
        }

        _context.Notifications.Add(new Notification
        {
            CustomerId = payment.CustomerId,
            PaymentId = payment.Id,
            Channel = "Push",
            Message = message,
            Status = sent ? "Sent" : "Undelivered",
            RetryCount = attempts - 1
        });

        await _context.SaveChangesAsync();
    }

    private async Task<int> GetMaxRetriesAsync()
    {
        var setting = await _context.Settings.FindAsync("NotificationMaxRetries");
        return setting == null ? 3 : int.Parse(setting.SettingValue);
    }
}
