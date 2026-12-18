using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PayLink.Api.Dtos;
using PayLink.Domain.Entities;
using PayLink.Infrastructure.Data;

namespace PayLink.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FeesController : ControllerBase
{
    private readonly PayLinkDbContext _context;

    public FeesController(PayLinkDbContext context)
    {
        _context = context;
    }

    // GET api/fees/by-service/3
    [HttpGet("by-service/{serviceId}")]
    public async Task<ActionResult<Fee>> GetByService(int serviceId)
    {
        var fee = await _context.Fees.FirstOrDefaultAsync(f => f.ServiceId == serviceId);
        return fee == null ? NotFound() : Ok(fee);
    }

    // PUT api/fees/3
    // FR-24: admin edits a fee rule's values without a redeploy.
    [HttpPut("{id}")]
    public async Task<ActionResult<Fee>> Update(int id, UpdateFeeRequest request)
    {
        var fee = await _context.Fees.FindAsync(id);
        if (fee == null)
        {
            return NotFound();
        }

        fee.Type = request.Type;
        fee.Amount = request.Amount;
        fee.Percentage = request.Percentage;
        fee.MinimumFee = request.MinimumFee;
        fee.TierThreshold = request.TierThreshold;
        fee.TierAmountAbove = request.TierAmountAbove;

        _context.AuditLogs.Add(new AuditLog
        {
            Entity = "Fee",
            EntityId = fee.Id.ToString(),
            Action = "Updated",
            PerformedBy = "Admin",
            Date = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();
        return Ok(fee);
    }
}
