namespace PayLink.Api.Dtos;

public class NotificationResponse
{
    public long Id { get; set; }
    public long? PaymentId { get; set; }
    public string Channel { get; set; } = "";
    public string Message { get; set; } = "";
    public string Status { get; set; } = "";
}
