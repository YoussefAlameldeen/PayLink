using Microsoft.EntityFrameworkCore;
using PayLink.Application.Interfaces;
using PayLink.Domain.Entities;

namespace PayLink.Application.Services;

public class ReconciliationService : IReconciliationService
{
    private readonly IPayLinkDbContext _context;

    public ReconciliationService(IPayLinkDbContext context)
    {
        _context = context;
    }

    public async Task<List<SettlementItem>> RunAsync(int billerId, DateTime date, List<SettlementFileLine> fileLines)
    {
        var settlement = new Settlement { BillerId = billerId, Date = date };
        _context.Settlements.Add(settlement);
        await _context.SaveChangesAsync();

        var items = new List<SettlementItem>();

        foreach (var line in fileLines)
        {
            var payment = await _context.Payments
                .FirstOrDefaultAsync(p => p.BillerReference == line.BillerReference);

            // Flagged when: no matching payment, amount does not match, or
            // the file says it was paid but our own status disagrees.
            var isFlagged = payment == null
                || payment.Total != line.Amount
                || payment.Status != "Completed";

            var item = new SettlementItem
            {
                SettlementId = settlement.Id,
                BillerReference = line.BillerReference,
                Amount = line.Amount,
                MatchedPaymentId = payment?.Id,
                IsFlagged = isFlagged
            };
            _context.SettlementItems.Add(item);
            items.Add(item);
        }

        await _context.SaveChangesAsync();
        return items;
    }
}
