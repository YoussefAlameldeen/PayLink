namespace PayLink.Api.Dtos;

public class PaymentCallbackRequest
{
    public bool Success { get; set; }
    public string? Reference { get; set; }
    public string? Reason { get; set; }
}
