using Mediaspot.Application.Common;
using MediatR;

namespace Mediaspot.Application.TranscodeJobs.Commands.Complete;

public sealed class CompleteTranscodeJobHandler(ITranscodeJobRepository repo, IUnitOfWork uow)
    : IRequestHandler<CompleteTranscodeJobCommand>
{
    public async Task Handle(CompleteTranscodeJobCommand request, CancellationToken ct)
    {
        var job = await repo.GetByIdAsync(request.JobId, ct)
            ?? throw new InvalidOperationException($"TranscodeJob with Id '{request.JobId}' not found.");

        job.Complete();
        await repo.UpdateAsync(job, ct);
        await uow.SaveChangesAsync(ct);
    }
}
