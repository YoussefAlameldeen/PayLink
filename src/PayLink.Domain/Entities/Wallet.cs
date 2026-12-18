namespace PayLink.Domain.Entities;

public class Wallet
{
    public int Id { get; set; }
    public int? CustomerId { get; set; } // set for a customer's wallet
    public int? AgentId { get; set; }    // set for an agent's commission wallet (FR-17)
}
