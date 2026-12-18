using PayLink.Domain.Entities;

namespace PayLink.Application.Services.FeeStrategies;

// e.g. internet: 2 EGP for bills up to 200 EGP, 4 EGP above that.
public class TieredFeeStrategy : IFeeStrategy
{
    public string Type => "Tiered";

    public decimal Calculate(decimal amount, Fee feeRule)
    {
        var threshold = feeRule.TierThreshold ?? 0m;

        return amount <= threshold
            ? feeRule.Amount ?? 0m
            : feeRule.TierAmountAbove ?? 0m;
    }
}
