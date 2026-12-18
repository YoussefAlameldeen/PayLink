namespace PayLink.Application.Notifications;

public interface IPushGateway
{
    Task<bool> SendAsync(string message);
}

public class MockPushGateway : IPushGateway
{
    public Task<bool> SendAsync(string message) => Task.FromResult(true);
}
