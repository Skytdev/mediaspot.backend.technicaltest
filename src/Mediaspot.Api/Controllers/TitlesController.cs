using Mediaspot.Application.Titles.Commands.Create;
using Mediaspot.Application.Titles.Commands.Update;
using Mediaspot.Application.Titles.Queries.GetAll;
using Mediaspot.Application.Titles.Queries.GetById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Mediaspot.Api.Controllers;

[ApiController]
[Route("titles")]
public sealed class TitlesController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var titles = await sender.Send(new GetAllTitlesQuery(), ct);
        return Ok(titles);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var title = await sender.Send(new GetTitleByIdQuery(id), ct);
        return Ok(title);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateTitleCommand cmd, CancellationToken ct)
    {
        var id = await sender.Send(cmd, ct);
        return Created($"/titles/{id}", new { id });
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateTitleCommand cmd, CancellationToken ct)
    {
        if (id != cmd.Id)
            return BadRequest("Id mismatch");

        await sender.Send(cmd, ct);
        return NoContent();
    }
}
