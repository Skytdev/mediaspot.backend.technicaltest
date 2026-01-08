using Mediaspot.Application.TranscodeJobs.Commands.Complete;
using Mediaspot.Application.TranscodeJobs.Commands.Fail;
using Mediaspot.Application.TranscodeJobs.Commands.Start;
using Mediaspot.Application.TranscodeJobs.Queries.GetPending;
using MediatR;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;

namespace Mediaspot.Worker;

public sealed class TranscodeWorker(IServiceScopeFactory scopeFactory, ILogger<TranscodeWorker> logger) : BackgroundService
{
    // Background service to simulate transcoding work
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        logger.LogInformation("TranscodeWorker started");

        while (!ct.IsCancellationRequested)
        {
            try
            {
                using var scope = scopeFactory.CreateScope();
                var sender = scope.ServiceProvider.GetRequiredService<ISender>();

                logger.LogInformation("Checking for pending jobs...");
                var pendingJobs = await sender.Send(new GetPendingTranscodeJobsQuery(), ct);
                logger.LogInformation("Found {Count} pending jobs", pendingJobs.Count());

                foreach (var job in pendingJobs)
                {
                    try
                    {
                        logger.LogInformation("Starting transcode job {JobId}", job.Id);
                        await sender.Send(new StartTranscodeJobCommand(job.Id), ct);

                        // Simulate transcoding work
                        await Task.Delay(TimeSpan.FromSeconds(5), ct);

                        logger.LogInformation("Completing transcode job {JobId}", job.Id);
                        await sender.Send(new CompleteTranscodeJobCommand(job.Id), ct);
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "Failed to process transcode job {JobId}", job.Id);
                        await sender.Send(new FailTranscodeJobCommand(job.Id, ex.Message), ct);
                    }
                }

                await Task.Delay(TimeSpan.FromSeconds(3), ct);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error in TranscodeWorker");
                await Task.Delay(TimeSpan.FromSeconds(30), ct);
            }
        }

        logger.LogInformation("TranscodeWorker stopped");
    }
}
