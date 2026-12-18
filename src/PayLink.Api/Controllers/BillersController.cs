using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PayLink.Api.Dtos;
using PayLink.Domain.Entities;
using PayLink.Infrastructure.Data;

namespace PayLink.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BillersController : ControllerBase
{
    private readonly PayLinkDbContext _context;

    public BillersController(PayLinkDbContext context)
    {
        _context = context;
    }

    // GET api/billers
    [HttpGet]
    public async Task<ActionResult<List<Biller>>> GetAll()
    {
        var billers = await _context.Billers.ToListAsync();
        return Ok(billers);
    }

    // POST api/billers
    // Admin: add a new biller (FR-6). Pairing it with a new IBillerAdapter
    // class is the only code change this needs - see the ElectroCo v2
    // change request doc for why.
    [HttpPost]
    public async Task<ActionResult<Biller>> Create(CreateBillerRequest request)
    {
        var biller = new Biller { Name = request.Name, IsActive = true };
        _context.Billers.Add(biller);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), new { id = biller.Id }, biller);
    }

    // PUT api/billers/5
    // Admin: edit a biller, or disable it without deleting it (FR-6).
    [HttpPut("{id}")]
    public async Task<ActionResult<Biller>> Update(int id, UpdateBillerRequest request)
    {
        var biller = await _context.Billers.FindAsync(id);
        if (biller == null)
        {
            return NotFound();
        }

        biller.Name = request.Name;
        biller.IsActive = request.IsActive;

        _context.AuditLogs.Add(new AuditLog
        {
            Entity = "Biller",
            EntityId = biller.Id.ToString(),
            Action = "Updated",
            PerformedBy = "Admin",
            Date = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();

        return Ok(biller);
    }
}
