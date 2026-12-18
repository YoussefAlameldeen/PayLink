using Microsoft.EntityFrameworkCore;
using PayLink.Application.Interfaces;
using PayLink.Application.Services.FeeStrategies;

namespace PayLink.Application.Services;

public class FeeService : IFeeService
{
    private readonly IPayLinkDbContext _context;
    private readonly Dictionary<string, IFeeStrategy> _strategiesByType;

    public FeeService(IPayLinkDbContext context, IEnumerable<IFeeStrategy> strategies)
    {
        _context = context;
        _strategiesByType = strategies.ToDictionary(s => s.Type);
    }

    public async Task<decimal> CalculateFeeAsync(int serviceId, decimal amount)
    {
        var feeRule = await _context.Fees.FirstOrDefaultAsync(f => f.ServiceId == serviceId);
        if (feeRule == null)
        {
            throw new InvalidOperationException("This service has no fee rule set up.");
        }

        // During a promotion, the fee is 0 - no strategy needed.
        var now = DateTime.UtcNow;
        var inPromotion = feeRule.PromoStart.HasValue && feeRule.PromoEnd.HasValue
            && now >= feeRule.PromoStart && now <= feeRule.PromoEnd;

        if (inPromotion)
        {
            return 0m;
        }

        if (!_strategiesByType.TryGetValue(feeRule.Type, out var strategy))
        {
            throw new InvalidOperationException($"No fee strategy found for type '{feeRule.Type}'.");
        }

        return strategy.Calculate(amount, feeRule);
    }
}
