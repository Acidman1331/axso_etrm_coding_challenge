namespace PowerPosition.Worker;

using PowerPosition.Application;

public sealed class Worker(
    ILogger<Worker> logger,
    ScheduleCoordinator coordinator) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation(
            "PowerPosition worker starting.");

        await coordinator.RunAsync(stoppingToken);
    }
}
