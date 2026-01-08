using MediatR;

namespace Mediaspot.Application.TranscodeJobs.Commands.Complete;

public sealed record CompleteTranscodeJobCommand(Guid JobId) : IRequest;
