namespace PayLink.Domain.Entities;

public class AuditLog
{
    public long Id { get; set; }
    public string Entity { get; set; } = "";
    public string EntityId { get; set; } = "";
    public string Action { get; set; } = "";
    public string PerformedBy { get; set; } = "";
    public DateTime Date { get; set; }
}
