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
    // FR-28: admin sees how much moved through the system in a day.
    [HttpGet("daily-totals")]
    public async Task<ActionResult<DailyTotalsResponse>> DailyTotals([FromQuery] DateTime? date)
    {
        var day = (date ?? DateTime.UtcNow).Date;
        var nextDay = day.AddDays(1);

        var completed = await _context.Payments
            .Where(p => p.Status == "Completed" && p.Date >= day && p.Date < nextDay)
            .ToListAsync();

        return Ok(new DailyTotalsResponse
        {
            CompletedCount = completed.Count,
            TotalAmount = completed.Sum(p => p.Total),
            TotalFees = completed.Sum(p => p.Fee)
        });
    }
}
