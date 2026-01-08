using Mediaspot.Application.Common;
using Mediaspot.Domain.Transcoding;
using Microsoft.EntityFrameworkCore;

namespace Mediaspot.Infrastructure.Persistence.Repositories;

public sealed class TranscodeJobRepository(MediaspotDbContext db) : ITranscodeJobRepository
{
    public async Task<TranscodeJob?> GetByIdAsync(Guid id, CancellationToken ct)
        => await db.TranscodeJobs.FindAsync([id], ct);

    public async Task<IEnumerable<TranscodeJob>> GetPendingJobsAsync(CancellationToken ct)
        => await db.TranscodeJobs.Where(j => j.Status == TranscodeStatus.Pending).ToListAsync(ct);

    public async Task AddAsync(TranscodeJob job, CancellationToken ct)
        => await db.TranscodeJobs.AddAsync(job, ct);

    public Task UpdateAsync(TranscodeJob job, CancellationToken ct)
    {
        db.TranscodeJobs.Update(job);
        return Task.CompletedTask;
    }

    public Task<bool> HasActiveJobsAsync(Guid assetId, CancellationToken ct)
        => db.TranscodeJobs.AnyAsync(j => j.AssetId == assetId && (j.Status == TranscodeStatus.Pending || j.Status == TranscodeStatus.Running), ct);
}
