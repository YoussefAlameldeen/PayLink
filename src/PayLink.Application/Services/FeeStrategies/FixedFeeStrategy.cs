using PayLink.Domain.Entities;

namespace PayLink.Application.Services.FeeStrategies;

// e.g. electricity and water: always 2.50 EGP, no matter the amount.
public class FixedFeeStrategy : IFeeStrategy
{
    public string Type => "Fixed";

    public decimal Calculate(decimal amount, Fee feeRule)
    {
        return feeRule.Amount ?? 0m;
    }
}
