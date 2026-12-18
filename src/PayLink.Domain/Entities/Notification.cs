namespace PayLink.Domain.Entities;

public class Notification
{
    public long Id { get; set; }
    public int CustomerId { get; set; }
    public long? PaymentId { get; set; }
    public string Channel { get; set; } = ""; // "Sms", "Email", "Push"
    public string Message { get; set; } = "";
    public string Status { get; set; } = "Pending"; // Pending, Sent, Failed, Undelivered
    public int RetryCount { get; set; }
}
