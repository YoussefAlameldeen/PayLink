namespace PayLink.Domain.Entities;

public class Settlement
{
    public long Id { get; set; }
    public int BillerId { get; set; }
    public DateTime Date { get; set; }
}
