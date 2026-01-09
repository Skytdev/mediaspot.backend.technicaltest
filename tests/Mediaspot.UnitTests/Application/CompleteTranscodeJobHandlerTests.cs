using Mediaspot.Application.Common;
using Mediaspot.Application.TranscodeJobs.Commands.Complete;
using Mediaspot.Domain.Transcoding;
using Moq;
using Shouldly;

namespace Mediaspot.UnitTests;

public class CompleteTranscodeJobHandlerTests
{
    [Fact]
    public async Task Handle_Should_Complete_Job_And_Save()
    {
        var mockRepo = new Mock<ITranscodeJobRepository>();
        var mockUow = new Mock<IUnitOfWork>();
        var handler = new CompleteTranscodeJobHandler(mockRepo.Object, mockUow.Object);
        var job = new TranscodeJob(Guid.NewGuid(), Guid.NewGuid(), "HD_720p");
        job.Start();
        var command = new CompleteTranscodeJobCommand(job.Id);

        mockRepo.Setup(r => r.GetByIdAsync(job.Id, It.IsAny<CancellationToken>()))
               .ReturnsAsync(job);

        await handler.Handle(command, CancellationToken.None);

        job.Status.ShouldBe(TranscodeStatus.Succeeded);
        mockRepo.Verify(r => r.UpdateAsync(job, It.IsAny<CancellationToken>()), Times.Once);
        mockUow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_Should_Throw_If_Job_Not_Found()
    {
        var mockRepo = new Mock<ITranscodeJobRepository>();
        var mockUow = new Mock<IUnitOfWork>();
        var handler = new CompleteTranscodeJobHandler(mockRepo.Object, mockUow.Object);
        var command = new CompleteTranscodeJobCommand(Guid.NewGuid());

        mockRepo.Setup(r => r.GetByIdAsync(command.JobId, It.IsAny<CancellationToken>()))
               .ReturnsAsync((TranscodeJob?)null);

        await Should.ThrowAsync<InvalidOperationException>(() => 
            handler.Handle(command, CancellationToken.None));
    }
}