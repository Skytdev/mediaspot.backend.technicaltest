using Mediaspot.Application.TranscodeJobs.Commands.Complete;
using Mediaspot.Application.TranscodeJobs.Commands.Fail;
using Mediaspot.Application.TranscodeJobs.Commands.Start;
using Mediaspot.Application.TranscodeJobs.Queries.GetPending;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Mediaspot.Api.Controllers;

[ApiController]
[Route("transcode-jobs")]
public sealed class TranscodeJobsController(ISender sender) : ControllerBase
{
    [HttpGet("pending")]
    public async Task<IActionResult> GetPending(CancellationToken ct)
    {
        var jobs = await sender.Send(new GetPendingTranscodeJobsQuery(), ct);
        return Ok(jobs);
    }

    [HttpPost("{id:guid}/start")]
    public async Task<IActionResult> Start(Guid id, CancellationToken ct)
    {
        await sender.Send(new StartTranscodeJobCommand(id), ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/complete")]
    public async Task<IActionResult> Complete(Guid id, CancellationToken ct)
    {
        await sender.Send(new CompleteTranscodeJobCommand(id), ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/fail")]
    public async Task<IActionResult> Fail(Guid id, [FromQuery] string reason, CancellationToken ct)
    {
        await sender.Send(new FailTranscodeJobCommand(id, reason), ct);
        return NoContent();
    }
}
