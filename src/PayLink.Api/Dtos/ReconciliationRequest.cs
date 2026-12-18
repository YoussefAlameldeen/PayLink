namespace PayLink.Api.Dtos;

public class ReconciliationRequest
{
    public int BillerId { get; set; }
    public DateTime Date { get; set; }
    public List<ReconciliationLine> Lines { get; set; } = new();
}

public class ReconciliationLine
{
    public string BillerReference { get; set; } = "";
    public decimal Amount { get; set; }
}
