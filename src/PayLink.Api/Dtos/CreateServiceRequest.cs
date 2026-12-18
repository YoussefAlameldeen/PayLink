namespace PayLink.Api.Dtos;

public class CreateServiceRequest
{
    public int BillerId { get; set; }
    public string Name { get; set; } = "";
    public string RequiredField { get; set; } = "";
    public decimal MinAmount { get; set; }
    public decimal MaxAmount { get; set; }
    public string FeeType { get; set; } = "Fixed";
    public decimal FeeAmount { get; set; }
}
