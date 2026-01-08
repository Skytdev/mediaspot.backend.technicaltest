using MediatR;

namespace Mediaspot.Application.TranscodeJobs.Commands.Fail;

public sealed record FailTranscodeJobCommand(Guid JobId, string Reason) : IRequest;
