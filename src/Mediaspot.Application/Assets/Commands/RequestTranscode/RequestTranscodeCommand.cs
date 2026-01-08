using MediatR;

namespace Mediaspot.Application.Assets.Commands.RequestTranscode;

public sealed record RequestTranscodeCommand(Guid AssetId, Guid MediaFileId, string TargetPreset) : IRequest<Unit>;
