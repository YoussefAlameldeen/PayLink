using PayLink.Application.Services;
using PayLink.Application.Services.FeeStrategies;
using PayLink.Domain.Entities;
using Xunit;

namespace PayLink.Tests;

public class FeeServiceTests
{
    private static FeeService Build(TestDbContext db)
    {
        IFeeStrategy[] strategies = { new FixedFeeStrategy(), new PercentageFeeStrategy(), new TieredFeeStrategy() };
        return new FeeService(db, strategies);
    }

    [Fact]
    public async Task Fixed_fee_ignores_amount()
    {
        var db = TestDbContext.Create();
        db.Fees.Add(new Fee { ServiceId = 1, Type = "Fixed", Amount = 2.50m });
        await db.SaveChangesAsync();

        var fee = await Build(db).CalculateFeeAsync(1, 500);

        Assert.Equal(2.50m, fee);
    }

    [Fact]
    public async Task Percentage_fee_uses_minimum_when_percentage_is_lower()
    {
        var db = TestDbContext.Create();
        db.Fees.Add(new Fee { ServiceId = 2, Type = "Percentage", Percentage = 1.5m, MinimumFee = 1m });
        await db.SaveChangesAsync();

        var fee = await Build(db).CalculateFeeAsync(2, 50); // 1.5% of 50 = 0.75, below the 1 EGP minimum

        Assert.Equal(1m, fee);
    }

    [Fact]
    public async Task Tiered_fee_switches_at_threshold()
    {
        var db = TestDbContext.Create();
        db.Fees.Add(new Fee { ServiceId = 3, Type = "Tiered", Amount = 2m, TierThreshold = 200m, TierAmountAbove = 4m });
        await db.SaveChangesAsync();

        Assert.Equal(2m, await Build(db).CalculateFeeAsync(3, 200));
        Assert.Equal(4m, await Build(db).CalculateFeeAsync(3, 201));
    }

    [Fact]
    public async Task Promotion_window_makes_the_fee_zero()
    {
        var db = TestDbContext.Create();
        db.Fees.Add(new Fee
        {
            ServiceId = 4,
            Type = "Fixed",
            Amount = 2.50m,
            PromoStart = DateTime.UtcNow.AddDays(-1),
            PromoEnd = DateTime.UtcNow.AddDays(1)
        });
        await db.SaveChangesAsync();

        var fee = await Build(db).CalculateFeeAsync(4, 100);

        Assert.Equal(0m, fee);
    }
}
