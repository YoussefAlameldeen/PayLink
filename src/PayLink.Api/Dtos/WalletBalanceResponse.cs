namespace PayLink.Api.Dtos;

public class WalletBalanceResponse
{
    public int WalletId { get; set; }
    public decimal Available { get; set; }
    public decimal Held { get; set; }
}
