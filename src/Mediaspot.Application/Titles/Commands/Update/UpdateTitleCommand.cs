using Mediaspot.Domain.Titles;
using MediatR;

namespace Mediaspot.Application.Titles.Commands.Update;

public sealed record UpdateTitleCommand(Guid Id, string Name, string Description, DateTime ReleaseDate) : IRequest;
