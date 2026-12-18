using PayLink.Application.Billers;

namespace PayLink.Tests;

// Test double for hard case 2: a biller that never answers in time.
public class SlowBillerAdapter : IBillerAdapter
{
    public string BillerName => "SlowCo";

    public async Task<BillerResult> PayAsync(decimal amount, string billerInput)
    {
        await Task.Delay(300);
        return BillerResult.Ok("SLOW-OK");
    }

    public Task<decimal> InquireAsync(string billerInput) => Task.FromResult(100m);
}
