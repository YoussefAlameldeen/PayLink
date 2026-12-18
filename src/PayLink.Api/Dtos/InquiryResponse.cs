namespace PayLink.Api.Dtos;

public class InquiryResponse
{
    public string RequiredField { get; set; } = "";
    public decimal AmountDue { get; set; }
    public decimal Fee { get; set; }
    public decimal Total { get; set; }
}
