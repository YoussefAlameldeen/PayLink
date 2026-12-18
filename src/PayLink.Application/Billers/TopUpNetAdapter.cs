namespace PayLink.Application.Billers;

// TopUpNet: REST, JSON, asynchronous - in real life it replies "accepted"
// straight away and only confirms success or failure minutes later
// through a callback. We are not doing real callbacks yet (that needs
// the Unknown/retry handling, which is a later step), so for now this
// mock just answers straight away like the others.
public class TopUpNetAdapter : IBillerAdapter
{
    public string BillerName => "TopUpNet";

    public Task<BillerResult> PayAsync(decimal amount, string billerInput)
    {
        if (string.Equals(billerInput, "FAIL", StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult(BillerResult.Fail("TopUpNet rejected the payment."));
        }

        var reference = "TUN-" + Guid.NewGuid().ToString("N")[..8].ToUpper();
        return Task.FromResult(BillerResult.Ok(reference));
    }

    public Task<decimal> InquireAsync(string billerInput) => Task.FromResult(MockBillAmount.For(billerInput));
}
