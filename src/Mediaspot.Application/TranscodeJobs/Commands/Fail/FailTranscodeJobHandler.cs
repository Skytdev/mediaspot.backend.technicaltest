using Mediaspot.Application.Common;
using MediatR;

namespace Mediaspot.Application.TranscodeJobs.Commands.Fail;

public sealed class FailTranscodeJobHandler(ITranscodeJobRepository repo, IUnitOfWork uow)
    : IRequestHandler<FailTranscodeJobCommand>
{
    public async Task Handle(FailTranscodeJobCommand request, CancellationToken ct)
    {
        var job = await repo.GetByIdAsync(request.JobId, ct)
            ?? throw new InvalidOperationException($"TranscodeJob with Id '{request.JobId}' not found.");

        job.Fail(request.Reason);
        await repo.UpdateAsync(job, ct);
        await uow.SaveChangesAsync(ct);
    }
}
