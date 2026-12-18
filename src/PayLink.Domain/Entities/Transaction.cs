namespace PayLink.Domain.Entities;

// One row per money movement. The wallet balance is SUM(Amount) of these rows.
public class Transaction
{
    public long Id { get; set; }
    public int WalletId { get; set; }
    public string Type { get; set; } = ""; // "Available" or "Held"
    public decimal Amount { get; set; }    // positive = in, negative = out
    public long? PaymentId { get; set; }
    public DateTime Date { get; set; }
}
