using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PayLink.Api.Dtos;
using PayLink.Application.Services;
using PayLink.Infrastructure.Data;

namespace PayLink.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WalletsController : ControllerBase
{
    private readonly PayLinkDbContext _context;
    private readonly IWalletService _walletService;

    public WalletsController(PayLinkDbContext context, IWalletService walletService)
    {
        _context = context;
        _walletService = walletService;
    }

    // POST api/wallets/5/topup
    // This is the first endpoint that uses the Application (business logic) layer
    // instead of talking to the database directly.
    [HttpPost("{customerId}/topup")]
    public async Task<ActionResult<WalletBalanceResponse>> TopUp(int customerId, TopUpRequest request)
    {
        try
        {
            var newAvailable = await _walletService.TopUpAsync(customerId, request.Amount);
            return Ok(new WalletBalanceResponse
            {
                Available = newAvailable
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    // GET api/wallets/5/balance
    // The balance is never stored - it is always the sum of the Transactions table.
    [HttpGet("{customerId}/balance")]
    public async Task<ActionResult<WalletBalanceResponse>> GetBalance(int customerId)
    {
        var wallet = await _context.Wallets.FirstOrDefaultAsync(w => w.CustomerId == customerId);
        if (wallet == null)
        {
            return NotFound();
        }

        var available = await _context.Transactions
            .Where(t => t.WalletId == wallet.Id && t.Type == "Available")
            .SumAsync(t => t.Amount);

        var held = await _context.Transactions
            .Where(t => t.WalletId == wallet.Id && t.Type == "Held")
            .SumAsync(t => t.Amount);

        return Ok(new WalletBalanceResponse
        {
            WalletId = wallet.Id,
            Available = available,
            Held = held
        });
    }

    // GET api/wallets/5/transactions
    // FR-3: full transaction history for the customer's wallet.
    [HttpGet("{customerId}/transactions")]
    public async Task<ActionResult<List<TransactionResponse>>> GetTransactions(int customerId)
    {
        var wallet = await _context.Wallets.FirstOrDefaultAsync(w => w.CustomerId == customerId);
        if (wallet == null)
        {
            return NotFound();
        }

        var transactions = await _context.Transactions
            .Where(t => t.WalletId == wallet.Id)
            .OrderByDescending(t => t.Id)
            .Select(t => new TransactionResponse { Id = t.Id, Type = t.Type, Amount = t.Amount, PaymentId = t.PaymentId, Date = t.Date })
            .ToListAsync();

        return Ok(transactions);
    }
}
