namespace PayLink.Domain.Entities;

public class Fee
{
    public int Id { get; set; }
    public int ServiceId { get; set; }
    public string Type { get; set; } = ""; // "Fixed", "Percentage", "Tiered"
    public decimal? Amount { get; set; }          // used when Type = "Fixed"; also the tier amount below TierThreshold when Type = "Tiered"
    public decimal? Percentage { get; set; }      // used when Type = "Percentage"
    public decimal? MinimumFee { get; set; }      // used when Type = "Percentage", e.g. "at least 1 EGP"
    public decimal? TierThreshold { get; set; }   // used when Type = "Tiered"
    public decimal? TierAmountAbove { get; set; } // used when Type = "Tiered", the fee above TierThreshold
    public DateTime? PromoStart { get; set; }     // fee is 0 between PromoStart and PromoEnd
    public DateTime? PromoEnd { get; set; }
}
