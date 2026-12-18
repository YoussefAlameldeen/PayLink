namespace PayLink.Api.Dtos;

public class DailyTotalsResponse
{
    public int CompletedCount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal TotalFees { get; set; }
}
