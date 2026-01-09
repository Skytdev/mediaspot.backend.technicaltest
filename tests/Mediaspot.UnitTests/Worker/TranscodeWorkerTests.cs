using Mediaspot.Application.TranscodeJobs.Queries.GetPending;
using Mediaspot.Domain.Transcoding;
using Mediaspot.Worker;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using Shouldly;

namespace Mediaspot.UnitTests;

public class TranscodeWorkerTests
{
    [Fact]
    public void TranscodeWorker_Should_Be_Constructible()
    {
        var mockScopeFactory = new Mock<IServiceScopeFactory>();
        var mockLogger = new Mock<ILogger<TranscodeWorker>>();

        var worker = new TranscodeWorker(mockScopeFactory.Object, mockLogger.Object);

        worker.ShouldNotBeNull();
    }
}