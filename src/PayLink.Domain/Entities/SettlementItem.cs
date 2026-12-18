namespace PayLink.Domain.Entities;

public class SettlementItem
{
    public long Id { get; set; }
    public long SettlementId { get; set; }
    public string BillerReference { get; set; } = "";
    public decimal Amount { get; set; }
    public long? MatchedPaymentId { get; set; }
    public bool IsFlagged { get; set; }
}
