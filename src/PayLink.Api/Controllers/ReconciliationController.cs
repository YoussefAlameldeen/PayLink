using Microsoft.AspNetCore.Mvc;
using PayLink.Api.Dtos;
using PayLink.Application.Services;
using PayLink.Domain.Entities;

namespace PayLink.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReconciliationController : ControllerBase
{
    private readonly IReconciliationService _reconciliationService;

    public ReconciliationController(IReconciliationService reconciliationService)
    {
        _reconciliationService = reconciliationService;
    }

    // POST api/reconciliation/run
    // Hard case 7: upload a biller's settlement file and see which lines
    // disagree with our own Payments table.
    [HttpPost("run")]
    public async Task<ActionResult<List<SettlementItem>>> Run(ReconciliationRequest request)
    {
        var lines = request.Lines.Select(l => new SettlementFileLine(l.BillerReference, l.Amount)).ToList();
        var items = await _reconciliationService.RunAsync(request.BillerId, request.Date, lines);
        return Ok(items);
    }
}
