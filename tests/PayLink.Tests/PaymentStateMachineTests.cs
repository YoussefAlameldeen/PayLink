using PayLink.Application.PaymentStates;
using Xunit;

namespace PayLink.Tests;

public class PaymentStateMachineTests
{
    private readonly PaymentStateMachine _machine = new();

    [Theory]
    [InlineData("Initiated", "FundsHeld")]
    [InlineData("Initiated", "Rejected")]
    [InlineData("FundsHeld", "SentToBiller")]
    [InlineData("SentToBiller", "Completed")]
    [InlineData("SentToBiller", "Failed")]
    [InlineData("SentToBiller", "Unknown")]
    [InlineData("Unknown", "Completed")]
    [InlineData("Unknown", "Failed")]
    [InlineData("Failed", "Refunded")]
    public void Allows_every_arrow_in_the_brief_diagram(string from, string to)
    {
        _machine.EnsureTransitionAllowed(from, to); // throws on failure
    }

    [Theory]
    [InlineData("Completed", "FundsHeld")]
    [InlineData("Rejected", "Completed")]
    [InlineData("FundsHeld", "Completed")]
    [InlineData("Initiated", "Completed")]
    public void Blocks_every_illegal_jump(string from, string to)
    {
        Assert.Throws<InvalidOperationException>(() => _machine.EnsureTransitionAllowed(from, to));
    }
}
