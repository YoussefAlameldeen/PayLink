using PayLink.Application.Notifications;

namespace PayLink.Tests;

public class AlwaysFailingSmsGateway : ISmsGateway
{
    public int AttemptCount { get; private set; }

    public Task<bool> SendAsync(string message)
    {
        AttemptCount++;
        return Task.FromResult(false);
    }
}
