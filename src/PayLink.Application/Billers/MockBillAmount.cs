namespace PayLink.Application.Billers;

// Shared by every mock adapter's InquireAsync: turns the customer's input
// (meter number, phone number...) into a deterministic, repeatable "bill
// amount", since there is no real biller behind these adapters to ask.
public static class MockBillAmount
{
    public static decimal For(string billerInput)
    {
        var bucket = Math.Abs(billerInput.GetHashCode()) % 95000;
        return 5m + bucket / 100m; // 5.00 .. 954.99
    }
}
