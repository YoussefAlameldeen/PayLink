namespace PayLink.Domain.Entities;

public class PaymentHistory
{
    public long Id { get; set; }
    public long PaymentId { get; set; }
    public string Status { get; set; } = "";
    public string? Reason { get; set; }
    public DateTime Date { get; set; }
}
