using Mediaspot.Application.Common;
using Mediaspot.Domain.Titles;
using Microsoft.EntityFrameworkCore;

namespace Mediaspot.Infrastructure.Persistence.Repositories;

public sealed class TitleRepository(MediaspotDbContext db) : ITitleRepository
{
    public async Task<Title?> GetByIdAsync(Guid id, CancellationToken ct)
        => await db.Titles.FindAsync([id], ct);

    public async Task<Title?> GetByNameAsync(string name, CancellationToken ct)
        => await db.Titles.FirstOrDefaultAsync(t => t.Name == name, ct);

    public async Task<IEnumerable<Title>> GetAllAsync(CancellationToken ct)
        => await db.Titles.ToListAsync(ct);

    public async Task AddAsync(Title title, CancellationToken ct)
        => await db.Titles.AddAsync(title, ct);

    public Task UpdateAsync(Title title, CancellationToken ct)
    {
        db.Titles.Update(title);
        return Task.CompletedTask;
    }
}
