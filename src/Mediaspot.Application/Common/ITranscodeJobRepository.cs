using Mediaspot.Domain.Transcoding;

namespace Mediaspot.Application.Common;

public interface ITranscodeJobRepository
{
    Task<TranscodeJob?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<IEnumerable<TranscodeJob>> GetPendingJobsAsync(CancellationToken ct);
    Task AddAsync(TranscodeJob job, CancellationToken ct);
    Task UpdateAsync(TranscodeJob job, CancellationToken ct);
    Task<bool> HasActiveJobsAsync(Guid assetId, CancellationToken ct);
}
