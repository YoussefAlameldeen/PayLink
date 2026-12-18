namespace PayLink.Domain.Entities;

public class Biller
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public bool IsActive { get; set; } = true;
}
