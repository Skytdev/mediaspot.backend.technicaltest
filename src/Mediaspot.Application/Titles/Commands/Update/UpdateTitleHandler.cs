using Mediaspot.Application.Common;
using MediatR;

namespace Mediaspot.Application.Titles.Commands.Update;

public sealed class UpdateTitleHandler(ITitleRepository repo, IUnitOfWork uow)
    : IRequestHandler<UpdateTitleCommand>
{
    public async Task Handle(UpdateTitleCommand request, CancellationToken ct)
    {
        var title = await repo.GetByIdAsync(request.Id, ct)
            ?? throw new InvalidOperationException($"Title with Id '{request.Id}' not found.");

        var existing = await repo.GetByNameAsync(request.Name, ct);
        if (existing is not null && existing.Id != request.Id)
            throw new InvalidOperationException($"Title with name '{request.Name}' already exists.");

        title.UpdateDetails(request.Name, request.Description, request.ReleaseDate);
        await repo.UpdateAsync(title, ct);
        await uow.SaveChangesAsync(ct);
    }
}
