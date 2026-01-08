using Mediaspot.Application.Common;
using Mediaspot.Domain.Transcoding;
using MediatR;

namespace Mediaspot.Application.TranscodeJobs.Queries.GetPending;

public sealed class GetPendingTranscodeJobsHandler(ITranscodeJobRepository repo)
    : IRequestHandler<GetPendingTranscodeJobsQuery, IEnumerable<TranscodeJob>>
{
    public async Task<IEnumerable<TranscodeJob>> Handle(GetPendingTranscodeJobsQuery request, CancellationToken ct)
    {
        return await repo.GetPendingJobsAsync(ct);
    }
}
