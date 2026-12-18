using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PayLink.Api.Dtos;
using PayLink.Application.Services;
using PayLink.Infrastructure.Data;

namespace PayLink.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly PayLinkDbContext _context;
    private readonly IPaymentService _paymentService;

    public PaymentsController(PayLinkDbContext context, IPaymentService paymentService)
    {
        _context = context;
        _paymentService = paymentService;
    }

    // POST api/payments
    // This is "pay a bill" from section 2.2 of the brief.
    [HttpPost]
    public async Task<ActionResult<PaymentResponse>> Pay(PayBillRequest request)
    {
        try
        {
            var payment = await _paymentService.PayAsync(
                request.CustomerId, request.ServiceId, request.AmountDue, request.AgentId,
                request.IdempotencyKey, request.BillerInput ?? "");

            return Ok(new PaymentResponse
            {
                Id = payment.Id,
                Status = payment.Status,
                AmountDue = payment.AmountDue,
                Fee = payment.Fee,
                Total = payment.Total,
                BillerReference = payment.BillerReference
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    // GET api/payments/5
    // Support can search a payment and see its full history (FR-20).
    [HttpGet("{id}")]
    public async Task<ActionResult<PaymentDetailResponse>> GetById(long id)
    {
        var payment = await _context.Payments.FindAsync(id);
        if (payment == null)
        {
            return NotFound();
        }

        var history = await _context.PaymentHistories
            .Where(h => h.PaymentId == id)
            .OrderBy(h => h.Date)
            .Select(h => new PaymentHistoryEntry { Status = h.Status, Reason = h.Reason, Date = h.Date })
            .ToListAsync();

        return Ok(new PaymentDetailResponse
        {
            Id = payment.Id,
            Status = payment.Status,
            AmountDue = payment.AmountDue,
            Fee = payment.Fee,
            Total = payment.Total,
            BillerReference = payment.BillerReference,
            History = history
        });
    }

    // POST api/payments/5/callback
    // For a biller that confirms later (TopUpNet). A duplicate callback on an
    // already-finished payment is ignored, not reprocessed (hard case 6).
    [HttpPost("{id}/callback")]
    public async Task<ActionResult<PaymentResponse>> Callback(long id, PaymentCallbackRequest request)
    {
        try
        {
            var payment = await _paymentService.HandleCallbackAsync(id, request.Success, request.Reference, request.Reason);
            return Ok(new PaymentResponse
            {
                Id = payment.Id,
                Status = payment.Status,
                AmountDue = payment.AmountDue,
                Fee = payment.Fee,
                Total = payment.Total,
                BillerReference = payment.BillerReference
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    // POST api/payments/5/refund
    // FR-27: support refunds a payment that already completed.
    [HttpPost("{id}/refund")]
    public async Task<ActionResult<PaymentResponse>> Refund(long id, RefundRequest request)
    {
        try
        {
            var payment = await _paymentService.RefundCompletedPaymentAsync(id, request.Reason);
            return Ok(new PaymentResponse
            {
                Id = payment.Id,
                Status = payment.Status,
                AmountDue = payment.AmountDue,
                Fee = payment.Fee,
                Total = payment.Total,
                BillerReference = payment.BillerReference
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
