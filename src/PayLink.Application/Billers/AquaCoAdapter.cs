namespace PayLink.Application.Billers;

// AquaCo: SOAP-style XML, slower (2 to 4 seconds), and it refuses a
// payment that is bigger than the water bill it has on file.
// A real version of this class would build XML and call AquaCo's
// SOAP endpoint here. For this mock, a bill over 1000 EGP is treated
// as "bigger than what AquaCo expects" so the rejection path is testable.
public class AquaCoAdapter : IBillerAdapter
{
    private const decimal MockBillCap = 1000m;

    public string BillerName => "AquaCo";

    public async Task<BillerResult> PayAsync(decimal amount, string billerInput)
    {
        await Task.Delay(50); // AquaCo is the slow biller in the brief.

        if (string.Equals(billerInput, "FAIL", StringComparison.OrdinalIgnoreCase))
        {
            return BillerResult.Fail("AquaCo rejected the payment.");
        }

        if (amount > MockBillCap)
        {
            return BillerResult.Fail("AquaCo: amount is higher than the bill on file.");
        }

        var reference = "AQA-" + Guid.NewGuid().ToString("N")[..8].ToUpper();
        return BillerResult.Ok(reference);
    }

    public async Task<decimal> InquireAsync(string billerInput)
    {
        await Task.Delay(50);
        return MockBillAmount.For(billerInput);
    }
}
