using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PayLink.Api.Dtos;
using PayLink.Domain.Entities;
using PayLink.Infrastructure.Data;

namespace PayLink.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly PayLinkDbContext _context;

    public CustomersController(PayLinkDbContext context)
    {
        _context = context;
    }

    // GET api/customers
    [HttpGet]
    public async Task<ActionResult<List<Customer>>> GetAll()
    {
        var customers = await _context.Customers.ToListAsync();
        return Ok(customers);
    }

    // GET api/customers/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Customer>> GetById(int id)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer == null)
        {
            return NotFound();
        }

        return Ok(customer);
    }

    // POST api/customers
    [HttpPost]
    public async Task<ActionResult<Customer>> Create(CreateCustomerRequest request)
    {
        var customer = new Customer
        {
            Name = request.Name,
            Phone = request.Phone,
            VerificationLevel = "Basic"
        };

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        // Every customer gets exactly one wallet, created at the same time.
        var wallet = new Wallet { CustomerId = customer.Id };
        _context.Wallets.Add(wallet);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = customer.Id }, customer);
    }

    // GET api/customers/5/notifications
    // Shows every SMS/Push message the Observer pattern generated for this customer.
    [HttpGet("{customerId}/notifications")]
    public async Task<ActionResult<List<NotificationResponse>>> GetNotifications(int customerId)
    {
        var notifications = await _context.Notifications
            .Where(n => n.CustomerId == customerId)
            .OrderByDescending(n => n.Id)
            .Select(n => new NotificationResponse
            {
                Id = n.Id,
                PaymentId = n.PaymentId,
                Channel = n.Channel,
                Message = n.Message,
                Status = n.Status
            })
            .ToListAsync();

        return Ok(notifications);
    }

    // POST api/customers/5/verify
    // FR-2: raises the customer's daily limit from Basic to Verified.
    [HttpPost("{id}/verify")]
    public async Task<ActionResult<Customer>> Verify(int id)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer == null)
        {
            return NotFound();
        }

        customer.VerificationLevel = "Verified";
        _context.AuditLogs.Add(new AuditLog
        {
            Entity = "Customer",
            EntityId = customer.Id.ToString(),
            Action = "Verified",
            PerformedBy = "Support",
            Date = DateTime.UtcNow
        });
        await _context.SaveChangesAsync();

        return Ok(customer);
    }

    // POST api/customers/5/unblock
    // FR-21: support can manually lift a velocity block.
    [HttpPost("{id}/unblock")]
    public async Task<ActionResult<Customer>> Unblock(int id)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer == null)
        {
            return NotFound();
        }

        customer.IsBlocked = false;
        customer.BlockedUntil = null;
        _context.AuditLogs.Add(new AuditLog
        {
            Entity = "Customer",
            EntityId = customer.Id.ToString(),
            Action = "Unblocked",
            PerformedBy = "Support",
            Date = DateTime.UtcNow
        });
        await _context.SaveChangesAsync();

        return Ok(customer);
    }

    // POST api/customers/5/block
    // FR-21: support can also manually block an account (not just the
    // automatic velocity block in FraudCheckService).
    [HttpPost("{id}/block")]
    public async Task<ActionResult<Customer>> Block(int id)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer == null)
        {
            return NotFound();
        }

        customer.IsBlocked = true;
        customer.BlockedUntil = null; // manual block has no automatic expiry
        _context.AuditLogs.Add(new AuditLog
        {
            Entity = "Customer",
            EntityId = customer.Id.ToString(),
            Action = "ManuallyBlocked",
            PerformedBy = "Support",
            Date = DateTime.UtcNow
        });
        await _context.SaveChangesAsync();

        return Ok(customer);
    }
}
