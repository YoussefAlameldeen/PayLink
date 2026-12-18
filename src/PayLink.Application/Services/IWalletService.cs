namespace PayLink.Application.Services;

public interface IWalletService
{
    // Adds money to a customer's wallet and returns the new available balance.
    Task<decimal> TopUpAsync(int customerId, decimal amount);
}
