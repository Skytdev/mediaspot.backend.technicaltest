using Mediaspot.Api.DTOs;
using Mediaspot.Application.Assets.Commands.Archive;
using Mediaspot.Application.Assets.Commands.Create;
using Mediaspot.Application.Assets.Commands.RegisterMediaFile;
using Mediaspot.Application.Assets.Commands.RequestTranscode;
using Mediaspot.Application.Assets.Commands.UpdateMetadata;
using Mediaspot.Application.Assets.Queries.GetById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Mediaspot.Api.Controllers;

[ApiController]
[Route("assets")]
public sealed class AssetsController(ISender sender) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var asset = await sender.Send(new GetAssetByIdQuery(id), ct);
        return Ok(asset);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateAssetCommand cmd, CancellationToken ct)
    {
        var id = await sender.Send(cmd, ct);
        return Created("/assets", new { id });
    }

    [HttpPost("{id:guid}/files")]
    public async Task<IActionResult> RegisterMediaFile(Guid id, RegisterMediaFileDto dto, CancellationToken ct)
    {
        var mediaFileId = await sender.Send(new RegisterMediaFileCommand(id, dto.Path, dto.DurationSeconds), ct);
        return Ok(new { mediaFileId });
    }

    [HttpPut("{id:guid}/metadata")]
    public async Task<IActionResult> UpdateMetadata(Guid id, UpdateMetadataDto dto, CancellationToken ct)
    {
        await sender.Send(new UpdateMetadataCommand(id, dto.Title, dto.Description, dto.Language), ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/archive")]
    public async Task<IActionResult> Archive(Guid id, CancellationToken ct)
    {
        await sender.Send(new ArchiveAssetCommand(id), ct);
        return NoContent();
    }

    [HttpPost("{assetId:guid}/files/{mediaFileId:guid}/transcode")]
    public async Task<IActionResult> RequestTranscode(Guid assetId, Guid mediaFileId, [FromQuery] string preset, CancellationToken ct)
    {
        await sender.Send(new RequestTranscodeCommand(assetId, mediaFileId, preset), ct);
        return Accepted();
    }
}
