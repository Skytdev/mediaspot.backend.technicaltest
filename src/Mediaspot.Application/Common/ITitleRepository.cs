using Mediaspot.Domain.Titles;

namespace Mediaspot.Application.Common;

public interface ITitleRepository
{
    Task<Title?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<Title?> GetByNameAsync(string name, CancellationToken ct);
    Task<IEnumerable<Title>> GetAllAsync(CancellationToken ct);
    Task AddAsync(Title title, CancellationToken ct);
    Task UpdateAsync(Title title, CancellationToken ct);
}
