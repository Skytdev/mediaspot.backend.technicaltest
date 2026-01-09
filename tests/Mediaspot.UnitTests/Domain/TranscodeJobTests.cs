using Mediaspot.Domain.Transcoding;
using Mediaspot.Domain.Transcoding.Events;
using Shouldly;

namespace Mediaspot.UnitTests;

public class TranscodeJobTests
{
    [Fact]
    public void Constructor_Should_Set_Properties_And_Raise_TranscodeJobCreated()
    {
        var assetId = Guid.NewGuid();
        var mediaFileId = Guid.NewGuid();
        var preset = "HD_720p";

        var job = new TranscodeJob(assetId, mediaFileId, preset);

        job.AssetId.ShouldBe(assetId);
        job.MediaFileId.ShouldBe(mediaFileId);
        job.Preset.ShouldBe(preset);
        job.Status.ShouldBe(TranscodeStatus.Pending);
        job.CreatedAt.ShouldBeInRange(DateTime.UtcNow.AddSeconds(-1), DateTime.UtcNow.AddSeconds(1));
        job.UpdatedAt.ShouldBeNull();
        job.DomainEvents.OfType<TranscodeJobCreated>()
            .Any(e => e.JobId == job.Id && e.AssetId == assetId && e.MediaFileId == mediaFileId && e.Preset == preset)
            .ShouldBeTrue();
    }

    [Fact]
    public void Start_Should_Change_Status_To_Running_And_Raise_Event()
    {
        var job = new TranscodeJob(Guid.NewGuid(), Guid.NewGuid(), "HD_720p");

        job.Start();

        job.Status.ShouldBe(TranscodeStatus.Running);
        job.UpdatedAt.ShouldNotBeNull();
        job.DomainEvents.OfType<TranscodeJobStarted>().Any(e => e.JobId == job.Id).ShouldBeTrue();
    }

    [Fact]
    public void Start_Should_Throw_If_Not_Pending()
    {
        var job = new TranscodeJob(Guid.NewGuid(), Guid.NewGuid(), "HD_720p");
        job.Start();

        Should.Throw<InvalidOperationException>(() => job.Start());
    }

    [Fact]
    public void Complete_Should_Change_Status_To_Succeeded_And_Raise_Event()
    {
        var job = new TranscodeJob(Guid.NewGuid(), Guid.NewGuid(), "HD_720p");
        job.Start();

        job.Complete();

        job.Status.ShouldBe(TranscodeStatus.Succeeded);
        job.UpdatedAt.ShouldNotBeNull();
        job.DomainEvents.OfType<TranscodeJobCompleted>().Any(e => e.JobId == job.Id).ShouldBeTrue();
    }

    [Fact]
    public void Complete_Should_Throw_If_Not_Running()
    {
        var job = new TranscodeJob(Guid.NewGuid(), Guid.NewGuid(), "HD_720p");

        Should.Throw<InvalidOperationException>(() => job.Complete());
    }

    [Fact]
    public void Fail_Should_Change_Status_To_Failed_And_Raise_Event()
    {
        var job = new TranscodeJob(Guid.NewGuid(), Guid.NewGuid(), "HD_720p");
        var reason = "Processing error";

        job.Fail(reason);

        job.Status.ShouldBe(TranscodeStatus.Failed);
        job.UpdatedAt.ShouldNotBeNull();
        job.DomainEvents.OfType<TranscodeJobFailed>()
            .Any(e => e.JobId == job.Id && e.Reason == reason)
            .ShouldBeTrue();
    }

    [Fact]
    public void Fail_Should_Throw_If_Already_Succeeded()
    {
        var job = new TranscodeJob(Guid.NewGuid(), Guid.NewGuid(), "HD_720p");
        job.Start();
        job.Complete();

        Should.Throw<InvalidOperationException>(() => job.Fail("error"));
    }
}