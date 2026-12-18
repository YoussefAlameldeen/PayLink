using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PayLink.Api.Dtos;
using PayLink.Domain.Entities;
using PayLink.Infrastructure.Data;

namespace PayLink.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AgentsController : ControllerBase
{
    private readonly PayLinkDbContext _context;

    public AgentsController(PayLinkDbContext context)
    {
        _context = context;
    }

    // GET api/agents
    [HttpGet]
    public async Task<ActionResult<List<Agent>>> GetAll()
    {
        return Ok(await _context.Agents.ToListAsync());
    }

    // POST api/agents
    [HttpPost]
    public async Task<ActionResult<Agent>> Create(CreateAgentRequest request)
    {
        var agent = new Agent { Name = request.Name, Phone = request.Phone };
        _context.Agents.Add(agent);
        await _context.SaveChangesAsync();

        // Commission goes into the agent's own wallet, same as a customer's (FR-17).
        _context.Wallets.Add(new Wallet { AgentId = agent.Id });

        _context.AuditLogs.Add(new AuditLog
        {
            Entity = "Agent",
            EntityId = agent.Id.ToString(),
            Action = "Created",
            PerformedBy = "Admin",
            Date = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), new { id = agent.Id }, agent);
    }

    // GET api/agents/5/balance
    [HttpGet("{agentId}/balance")]
    public async Task<ActionResult<decimal>> GetBalance(int agentId)
    {
        var wallet = await _context.Wallets.FirstOrDefaultAsync(w => w.AgentId == agentId);
        if (wallet == null)
        {
            return NotFound();
        }

        var balance = await _context.Transactions
            .Where(t => t.WalletId == wallet.Id && t.Type == "Available")
            .SumAsync(t => (decimal?)t.Amount) ?? 0m;

        return Ok(balance);
    }
}
