namespace PayLink.Api.Dtos;

public class UpdateFeeRequest
{
    public string Type { get; set; } = "";
    public decimal? Amount { get; set; }
    public decimal? Percentage { get; set; }
    public decimal? MinimumFee { get; set; }
    public decimal? TierThreshold { get; set; }
    public decimal? TierAmountAbove { get; set; }
}
