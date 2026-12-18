namespace PayLink.Domain.Entities;

public class Commission
{
    public long Id { get; set; }
    public long PaymentId { get; set; }
    public int AgentId { get; set; }
    public decimal Amount { get; set; }
}
