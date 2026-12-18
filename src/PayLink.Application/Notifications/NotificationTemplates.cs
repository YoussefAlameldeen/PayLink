using PayLink.Domain.Entities;

namespace PayLink.Application.Notifications;

// Message templates (module 3.1 asks for these). One place to change the
// wording for every channel, instead of copy-pasting strings everywhere.
public static class NotificationTemplates
{
    public static string Build(Payment payment, string eventType)
    {
        return eventType == "Completed"
            ? $"PayLink: your payment of {payment.Total} EGP was successful. Reference: {payment.BillerReference}."
            : $"PayLink: your payment of {payment.Total} EGP could not be completed. The money has been returned to your wallet.";
    }
}
