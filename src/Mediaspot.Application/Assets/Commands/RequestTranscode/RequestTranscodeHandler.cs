using Mediaspot.Application.Common;
using Mediaspot.Domain.Transcoding;
using MediatR;

namespace Mediaspot.Application.Assets.Commands.RequestTranscode;

public sealed class RequestTranscodeHandler(IAssetRepository assetRepo, ITranscodeJobRepository jobRepo, IUnitOfWork uow)
    : IRequestHandler<RequestTranscodeCommand, Unit>
{
    public async Task<Unit> Handle(RequestTranscodeCommand request, CancellationToken ct)
    {
        var asset = await assetRepo.GetAsync(request.AssetId, ct)
            ?? throw new InvalidOperationException($"Asset with Id '{request.AssetId}' not found.");

        var job = new TranscodeJob(request.AssetId, request.MediaFileId, request.TargetPreset);
        await jobRepo.AddAsync(job, ct);
        await uow.SaveChangesAsync(ct);
        
        return Unit.Value;
    }
}
