namespace PayLink.Application.Billers;

// ElectroCo v2 change request: ElectroCo now wants amounts in piasters
// (amount * 100) instead of EGP, and a "signature" field on every call.
// Only this file changed - PaymentService, the IBillerAdapter contract and
// every other adapter are untouched. See docs/change-request-electroco-v2.md.
public class ElectroCoAdapter : IBillerAdapter
{
    public string BillerName => "ElectroCo";

    public Task<BillerResult> PayAsync(decimal amount, string billerInput)
    {
        if (string.Equals(billerInput, "FAIL", StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult(BillerResult.Fail("ElectroCo rejected the payment."));
        }

        var amountInPiasters = (long)(amount * 100);
        var signature = BuildSignature(amountInPiasters);
        // A real v2 call would POST { amountInPiasters, signature } here.

        var reference = "ELC2-" + Guid.NewGuid().ToString("N")[..8].ToUpper();
        return Task.FromResult(BillerResult.Ok(reference));
    }

    public Task<decimal> InquireAsync(string billerInput) => Task.FromResult(MockBillAmount.For(billerInput));

    private static string BuildSignature(long amountInPiasters) =>
        Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(
            System.Text.Encoding.UTF8.GetBytes($"electroco-v2:{amountInPiasters}")))[..16];
}
