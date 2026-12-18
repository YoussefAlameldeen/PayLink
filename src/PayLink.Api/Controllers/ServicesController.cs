using Microsoft.AspNetCore.Mvc;
using PayLink.Api.Dtos;
using PayLink.Application.Services;

namespace PayLink.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServicesController : ControllerBase
{
    private readonly IFeeService _feeService;

    public ServicesController(IFeeService feeService)
    {
        _feeService = feeService;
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
