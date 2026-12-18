using PayLink.Domain.Entities;

namespace PayLink.Application.Services.FeeStrategies;

// Strategy pattern: one class per way of calculating a fee.
// FeeService picks the right one by matching Type to a Fee row.
public interface IFeeStrategy
{
    string Type { get; }
    decimal Calculate(decimal amount, Fee feeRule);
}
