using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PayLink.Api.Dtos;
using PayLink.Infrastructure.Data;

namespace PayLink.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AdminController : ControllerBase
{
    private readonly PayLinkDbContext _context;

    public AdminController(PayLinkDbContext context)
    {
        _context = context;
    }

    // GET api/admin/daily-totals?date=2026-12-18
    // FR-28: admin sees payments, fees, commissions and failures per biller for a day.
    [HttpGet("daily-totals")]
    public async Task<ActionResult<DailyTotalsResponse>> DailyTotals([FromQuery] DateTime? date)
    {
        var day = (date ?? DateTime.UtcNow).Date;
        var nextDay = day.AddDays(1);

        var payments = await _context.Payments
            .Where(p => p.Date >= day && p.Date < nextDay)
            .ToListAsync();

        var services = await _context.Services.ToDictionaryAsync(s => s.Id, s => s.BillerId);
        var billers = await _context.Billers.ToDictionaryAsync(b => b.Id, b => b.Name);
        var commissionsByPayment = await _context.Commissions
            .Where(c => payments.Select(p => p.Id).Contains(c.PaymentId))
            .ToListAsync();

        var response = new DailyTotalsResponse();
        foreach (var group in payments.GroupBy(p => billers.GetValueOrDefault(services.GetValueOrDefault(p.ServiceId), "Unknown")))
        {
            var completed = group.Where(p => p.Status == "Completed").ToList();
            var paymentIds = group.Select(p => p.Id).ToHashSet();

            response.ByBiller.Add(new BillerDailyTotals
            {
                BillerName = group.Key,
                CompletedCount = completed.Count,
                TotalAmount = completed.Sum(p => p.Total),
                TotalFees = completed.Sum(p => p.Fee),
                CommissionsPaid = commissionsByPayment.Where(c => paymentIds.Contains(c.PaymentId)).Sum(c => c.Amount),
                FailedCount = group.Count(p => p.Status is "Failed" or "Rejected")
            });
        }

        return Ok(response);
    }
}
