using PayLink.Application.Billers;

namespace PayLink.Tests;

// Hard case 8: a brand new biller with its own adapter - nothing else changes.
public class GenericTestBillerAdapter : IBillerAdapter
{
    public string BillerName => "GenericTestBiller";

    public Task<BillerResult> PayAsync(decimal amount, string billerInput) =>
        Task.FromResult(BillerResult.Ok("GEN-" + Guid.NewGuid().ToString("N")[..8]));

    public Task<decimal> InquireAsync(string billerInput) => Task.FromResult(20m);
}
