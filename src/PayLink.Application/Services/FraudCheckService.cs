using Microsoft.EntityFrameworkCore;
using PayLink.Application.FraudChecks;
using PayLink.Application.Interfaces;
using PayLink.Domain.Entities;

namespace PayLink.Application.Services;

public class FraudCheckService : IFraudCheckService
{
    private readonly IPayLinkDbContext _context;
    private readonly IFraudCheck _chainHead;

    public FraudCheckService(IPayLinkDbContext context)
    {
        _context = context;

        // The chain: blocked account -> velocity -> daily limit.
        // Change this order, or add a new check, without touching
        // PaymentService at all - that is the point of this pattern.
        var blockedAccountCheck = new BlockedAccountCheck();
        var velocityCheck = new VelocityCheck();
        var dailyLimitCheck = new DailyLimitCheck();

        blockedAccountCheck.SetNext(velocityCheck);
        velocityCheck.SetNext(dailyLimitCheck);

        _chainHead = blockedAccountCheck;
    }

    public async Task<FraudCheckResult> RunChecksAsync(Customer customer, decimal paymentTotal)
    {
        var velocityWindowSeconds = await GetSettingAsIntAsync("VelocityWindowSeconds");
        var velocityMaxPayments = await GetSettingAsIntAsync("VelocityMaxPayments");

        var context = new FraudCheckContext
        {
            Customer = customer,
            PaymentTotal = paymentTotal,
            AlreadyPaidToday = await GetAmountPaidTodayAsync(customer.Id),
            DailyLimit = await GetDailyLimitAsync(customer.VerificationLevel),
            RecentPaymentCount = await GetRecentPaymentCountAsync(customer.Id, velocityWindowSeconds),
            VelocityMaxPayments = velocityMaxPayments
        };

        var result = _chainHead.Check(context);

        if (result.ShouldBlockAccount)
        {
            var blockMinutes = await GetSettingAsIntAsync("VelocityBlockMinutes");
            customer.IsBlocked = true;
            customer.BlockedUntil = DateTime.UtcNow.AddMinutes(blockMinutes);
            await _context.SaveChangesAsync();
        }

        return result;
    }

    private async Task<decimal> GetDailyLimitAsync(string verificationLevel)
    {
        var key = verificationLevel == "Verified" ? "VerifiedDailyLimit" : "BasicDailyLimit";
        var setting = await _context.Settings.FindAsync(key)
            ?? throw new InvalidOperationException($"Setting '{key}' is missing.");
        return decimal.Parse(setting.SettingValue);
    }

    private async Task<decimal> GetAmountPaidTodayAsync(int customerId)
    {
        var startOfToday = DateTime.UtcNow.Date;
        return await _context.Payments
            .Where(p => p.CustomerId == customerId && p.Date >= startOfToday
                && p.Status != "Rejected" && p.Status != "Failed")
            .SumAsync(p => (decimal?)p.Total) ?? 0m;
    }

    private async Task<int> GetRecentPaymentCountAsync(int customerId, int windowSeconds)
    {
        var windowStart = DateTime.UtcNow.AddSeconds(-windowSeconds);
        return await _context.Payments
            .Where(p => p.CustomerId == customerId && p.Date >= windowStart)
            .CountAsync();
    }

    private async Task<int> GetSettingAsIntAsync(string key)
    {
        var setting = await _context.Settings.FindAsync(key)
            ?? throw new InvalidOperationException($"Setting '{key}' is missing.");
        return int.Parse(setting.SettingValue);
    }
}
