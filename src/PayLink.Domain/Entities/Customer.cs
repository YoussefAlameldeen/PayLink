namespace PayLink.Domain.Entities;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
    public string VerificationLevel { get; set; } = "Basic"; // "Basic" or "Verified"
    public bool IsBlocked { get; set; }
    public DateTime? BlockedUntil { get; set; }
}
