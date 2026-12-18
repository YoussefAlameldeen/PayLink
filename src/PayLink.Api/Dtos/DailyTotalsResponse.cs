namespace PayLink.Api.Dtos;

public class DailyTotalsResponse
{
    public List<BillerDailyTotals> ByBiller { get; set; } = new();
}

public class BillerDailyTotals
{
    public string BillerName { get; set; } = "";
    public int CompletedCount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal TotalFees { get; set; }
    public decimal CommissionsPaid { get; set; }
    public int FailedCount { get; set; }
}
