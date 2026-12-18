using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PayLink.Api.Dtos;
using PayLink.Domain.Entities;
using PayLink.Infrastructure.Data;

namespace PayLink.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SettingsController : ControllerBase
{
    private readonly PayLinkDbContext _context;

    public SettingsController(PayLinkDbContext context)
    {
        _context = context;
    }

    // GET api/settings
    [HttpGet]
    public async Task<ActionResult<List<Setting>>> GetAll()
    {
        return Ok(await _context.Settings.ToListAsync());
    }

    // PUT api/settings/BasicDailyLimit
    // FR-24: admin changes a limit or fee setting without a redeploy.
    [HttpPut("{key}")]
    public async Task<ActionResult<Setting>> Update(string key, UpdateSettingRequest request)
    {
        var setting = await _context.Settings.FindAsync(key);
        if (setting == null)
        {
            return NotFound();
        }

        setting.SettingValue = request.Value;

        _context.AuditLogs.Add(new AuditLog
        {
            Entity = "Setting",
            EntityId = setting.SettingKey,
            Action = "Updated",
            PerformedBy = "Admin",
            Date = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();

        return Ok(setting);
    }
}
