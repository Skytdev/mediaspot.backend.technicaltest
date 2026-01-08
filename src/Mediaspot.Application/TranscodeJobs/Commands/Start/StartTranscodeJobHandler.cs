using Mediaspot.Application.Common;
using MediatR;

namespace Mediaspot.Application.TranscodeJobs.Commands.Start;

public sealed class StartTranscodeJobHandler(ITranscodeJobRepository repo, IUnitOfWork uow)
    : IRequestHandler<StartTranscodeJobCommand>
{
    public async Task Handle(StartTranscodeJobCommand request, CancellationToken ct)
    {
        var job = await repo.GetByIdAsync(request.JobId, ct)
            ?? throw new InvalidOperationException($"TranscodeJob with Id '{request.JobId}' not found.");

        job.Start();
        await repo.UpdateAsync(job, ct);
        await uow.SaveChangesAsync(ct);
    }
}
