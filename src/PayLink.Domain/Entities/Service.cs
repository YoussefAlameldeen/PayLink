namespace PayLink.Domain.Entities;

public class Service
{
    public int Id { get; set; }
    public int BillerId { get; set; }
    public string Name { get; set; } = "";
    public string RequiredField { get; set; } = ""; // "MeterNumber" or "PhoneNumber"
    public decimal MinAmount { get; set; }
    public decimal MaxAmount { get; set; }
}
