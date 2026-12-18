namespace PayLink.Api.Dtos;

public class TransactionResponse
{
    public long Id { get; set; }
    public string Type { get; set; } = "";
    public decimal Amount { get; set; }
    public long? PaymentId { get; set; }
    public DateTime Date { get; set; }
}
