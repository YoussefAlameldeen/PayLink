namespace PayLink.Application.Notifications;

// Isolates the real SMS provider from SmsObserver, so tests can simulate
// "the SMS provider is down" (hard case 5) without a real provider.
public interface ISmsGateway
{
    Task<bool> SendAsync(string message);
}

public class MockSmsGateway : ISmsGateway
{
    public Task<bool> SendAsync(string message) => Task.FromResult(true);
}
