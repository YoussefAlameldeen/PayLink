namespace PayLink.Api.Dtos;

public class PaymentDetailResponse
{
    public long Id { get; set; }
    public string Status { get; set; } = "";
    public decimal AmountDue { get; set; }
    public decimal Fee { get; set; }
    public decimal Total { get; set; }
    public string? BillerReference { get; set; }
    public List<PaymentHistoryEntry> History { get; set; } = new();
}

public class PaymentHistoryEntry
{
    public string Status { get; set; } = "";
    public string? Reason { get; set; }
    public DateTime Date { get; set; }
}
