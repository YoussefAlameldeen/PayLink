namespace PayLink.Application.FraudChecks;

public class FraudCheckResult
{
    public bool Passed { get; private set; }
    public string? Reason { get; private set; }
    public bool ShouldBlockAccount { get; private set; }

    public static FraudCheckResult Pass() => new() { Passed = true };

    public static FraudCheckResult Reject(string reason, bool shouldBlockAccount = false) =>
        new() { Passed = false, Reason = reason, ShouldBlockAccount = shouldBlockAccount };
}
