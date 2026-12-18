using PayLink.Domain.Entities;

namespace PayLink.Application.Services.FeeStrategies;

// e.g. mobile top-up: 1.5% of the amount, but never less than 1 EGP.
public class PercentageFeeStrategy : IFeeStrategy
{
    public string Type => "Percentage";

    public decimal Calculate(decimal amount, Fee feeRule)
    {
        var percentageFee = amount * (feeRule.Percentage ?? 0m) / 100m;
        var minimumFee = feeRule.MinimumFee ?? 0m;

        return Math.Max(percentageFee, minimumFee);
    }
}
