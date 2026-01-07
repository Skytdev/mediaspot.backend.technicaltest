using Mediaspot.Application.Common;
using Mediaspot.Domain.Titles;
using MediatR;

namespace Mediaspot.Application.Titles.Commands.Create;

public sealed class CreateTitleHandler(ITitleRepository repo, IUnitOfWork uow)
    : IRequestHandler<CreateTitleCommand, Guid>
{
    public async Task<Guid> Handle(CreateTitleCommand request, CancellationToken ct)
    {
        var existing = await repo.GetByNameAsync(request.Name, ct);
        if (existing is not null)
            throw new InvalidOperationException($"Title with name '{request.Name}' already exists.");

        var title = new Title(request.Name, request.Description, request.ReleaseDate, request.Type);
        await repo.AddAsync(title, ct);
        await uow.SaveChangesAsync(ct);
        return title.Id;
    }
}
