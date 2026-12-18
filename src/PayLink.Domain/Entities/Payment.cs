namespace PayLink.Domain.Entities;

public class Payment
{
    public long Id { get; set; }
    public string IdempotencyKey { get; set; } = "";
    public int CustomerId { get; set; }
    public int WalletId { get; set; }
    public int? AgentId { get; set; }
    public int ServiceId { get; set; }
    public decimal AmountDue { get; set; }
    public decimal Fee { get; set; }
    public decimal Total { get; set; }
    public string Status { get; set; } = "Initiated";
    public string? BillerReference { get; set; }
    public DateTime Date { get; set; }
    public int RetryCount { get; set; }
}
