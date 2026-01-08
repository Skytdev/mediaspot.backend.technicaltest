using Mediaspot.Domain.Transcoding;
using MediatR;

namespace Mediaspot.Application.TranscodeJobs.Queries.GetPending;

public sealed record GetPendingTranscodeJobsQuery : IRequest<IEnumerable<TranscodeJob>>;
