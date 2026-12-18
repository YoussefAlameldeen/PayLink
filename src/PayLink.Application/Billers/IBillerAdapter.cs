namespace PayLink.Application.Billers;

// Adapter pattern: every biller speaks a different protocol underneath
// (REST, SOAP-style XML, async callbacks...) but PaymentService only
// ever sees this one shape. Adding a new biller means adding one new
// class here - nothing else in the system changes.
public interface IBillerAdapter
{
    // Must match the Name column in the Billers table.
    string BillerName { get; }

    // billerInput is the meter number / phone number the customer typed.
    // Sending "FAIL" as the input is how these mock adapters are told to
    // fail on purpose, as the brief asks for.
    Task<BillerResult> PayAsync(decimal amount, string billerInput);

    // FR-8: ask the biller what the customer owes, before paying.
    // Mocked deterministically from billerInput, since there is no real biller here.
    Task<decimal> InquireAsync(string billerInput);
}
