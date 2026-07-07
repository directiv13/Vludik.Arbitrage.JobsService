using JobsService.API.Contracts;
using JobsService.Core.Commands.CreateJob;
using JobsService.Core.Commands.DeleteJob;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace JobsService.API.Controllers;

[ApiController]
[Route("api/jobs")]
public class JobsController : ControllerBase
{
    private readonly IMediator _mediator;

    public JobsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateJobRequest request, CancellationToken ct)
    {
        var command = new CreateJobCommand(
            request.Symbol,
            new ExchangeSelection(request.BuyExchange.Name, request.BuyExchange.ContractType),
            new ExchangeSelection(request.SellExchange.Name, request.SellExchange.ContractType),
            request.Type,
            request.SpreadPerc,
            request.Size,
            request.ChunkSize,
            request.MarginType,
            request.Leverage);

        var result = await _mediator.Send(command, ct);

        return Ok(new CreateJobResponse(result.JobId, result.State));
    }

    [HttpDelete("{jobId:guid}")]
    public async Task<IActionResult> Delete(Guid jobId, CancellationToken ct)
    {
        await _mediator.Send(new DeleteJobCommand(jobId), ct);
        return NoContent();
    }
}
