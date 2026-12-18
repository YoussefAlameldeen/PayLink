namespace PayLink.Application.Services;

public interface IFeeService
{
    Task<decimal> CalculateFeeAsync(int serviceId, decimal amount);
}
