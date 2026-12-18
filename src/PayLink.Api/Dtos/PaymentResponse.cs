namespace PayLink.Api.Dtos;

public class PaymentResponse
{
    public long Id { get; set; }
    public string Status { get; set; } = "";
    public decimal AmountDue { get; set; }
    public decimal Fee { get; set; }
    public decimal Total { get; set; }
    public string? BillerReference { get; set; }
}
