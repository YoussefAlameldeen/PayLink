namespace PayLink.Api.Dtos;

public class PayBillRequest
{
    public int CustomerId { get; set; }
    public int ServiceId { get; set; }
    public decimal AmountDue { get; set; }
    public int? AgentId { get; set; }
    public string IdempotencyKey { get; set; } = "";
    public string? BillerInput { get; set; } // meter number / phone number; send "FAIL" to test a rejection
}
