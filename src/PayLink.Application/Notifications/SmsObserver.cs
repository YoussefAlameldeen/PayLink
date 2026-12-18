using PayLink.Application.Interfaces;
using PayLink.Domain.Entities;

namespace PayLink.Application.Notifications;

// FR-23: a failed send is retried up to NotificationMaxRetries times, then
// marked "Undelivered" instead of being retried forever.
public class SmsObserver : IPaymentObserver
{
    private readonly IPayLinkDbContext _context;
    private readonly ISmsGateway _gateway;

    public SmsObserver(IPayLinkDbContext context, ISmsGateway gateway)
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
            Channel = "Sms",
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
