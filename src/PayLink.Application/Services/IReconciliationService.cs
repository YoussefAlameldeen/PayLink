using PayLink.Domain.Entities;

namespace PayLink.Application.Services;

public record SettlementFileLine(string BillerReference, decimal Amount);

public interface IReconciliationService
{
    // Compares the biller's settlement file against our own Payments table.
    // Hard case 7: if the file says a payment succeeded but we have it as
    // Failed/Refunded (or we have no record of it at all), the line is
    // flagged instead of silently trusted.
    Task<List<SettlementItem>> RunAsync(int billerId, DateTime date, List<SettlementFileLine> fileLines);
}
