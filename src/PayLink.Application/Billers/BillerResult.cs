namespace PayLink.Application.Billers;

// What a biller adapter hands back, whichever real protocol it talked underneath.
public class BillerResult
{
    public bool Success { get; set; }
    public string? Reference { get; set; }
    public string? ErrorMessage { get; set; }

    public static BillerResult Ok(string reference) => new() { Success = true, Reference = reference };
    public static BillerResult Fail(string errorMessage) => new() { Success = false, ErrorMessage = errorMessage };
}
