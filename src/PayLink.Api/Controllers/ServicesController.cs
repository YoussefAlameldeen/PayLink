using Microsoft.AspNetCore.Mvc;
using PayLink.Api.Dtos;
using PayLink.Application.Billers;
using PayLink.Application.Services;
using PayLink.Domain.Entities;
using PayLink.Infrastructure.Data;

namespace PayLink.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServicesController : ControllerBase
{
    private readonly IFeeService _feeService;
    private readonly IBillerAdapterResolver _billerAdapterResolver;
    private readonly PayLinkDbContext _context;

    public ServicesController(IFeeService feeService, IBillerAdapterResolver billerAdapterResolver, PayLinkDbContext context)
    {
        _feeService = feeService;
        _billerAdapterResolver = billerAdapterResolver;
        _context = context;
    }

    // GET api/services/3/inquiry?input=12345
    // FR-7 + FR-8: shows which field is required (meter/phone number), asks
    // the biller what is owed, then the fee and total - before paying anything.
    [HttpGet("{serviceId}/inquiry")]
    public async Task<ActionResult<InquiryResponse>> Inquire(int serviceId, [FromQuery] string input)
    {
        var service = await _context.Services.FindAsync(serviceId);
        if (service == null)
        {
            return NotFound();
        }

        var biller = await _context.Billers.FindAsync(service.BillerId);
        if (biller == null)
        {
            return NotFound("Biller not found.");
        }

        var adapter = _billerAdapterResolver.Resolve(biller.Name);
        var amountDue = await adapter.InquireAsync(input);
        var fee = await _feeService.CalculateFeeAsync(serviceId, amountDue);

        return Ok(new InquiryResponse
        {
            RequiredField = service.RequiredField,
            AmountDue = amountDue,
            Fee = fee,
            Total = amountDue + fee
        });
    }

    // POST api/services
    // Admin: add a service (with its fee rule) to an existing biller.
    [HttpPost]
    public async Task<ActionResult<Service>> Create(CreateServiceRequest request)
    {
        var service = new Service
        {
            BillerId = request.BillerId,
            Name = request.Name,
            RequiredField = request.RequiredField,
            MinAmount = request.MinAmount,
            MaxAmount = request.MaxAmount
        };
        _context.Services.Add(service);
        await _context.SaveChangesAsync();

        _context.Fees.Add(new Fee { ServiceId = service.Id, Type = request.FeeType, Amount = request.FeeAmount });
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetFee), new { serviceId = service.Id }, service);
    }

    // GET api/services/3/fee?amount=350
    // Shows the customer the fee and total before they pay - this is the
    // "bill inquiry: amount, fee and total" step from the brief (FR-8).
    [HttpGet("{serviceId}/fee")]
    public async Task<ActionResult<FeeResponse>> GetFee(int serviceId, [FromQuery] decimal amount)
    {
        try
        {
            var fee = await _feeService.CalculateFeeAsync(serviceId, amount);
            return Ok(new FeeResponse
            {
                AmountDue = amount,
                Fee = fee,
                Total = amount + fee
            });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }
}
