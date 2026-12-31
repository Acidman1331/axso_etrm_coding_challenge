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

        try
        {
            await coordinator.RunAsync(stoppingToken);
        }
        catch (OperationCanceledException)
            when (stoppingToken.IsCancellationRequested)
        {
            logger.LogInformation(
                "PowerPosition worker shutdown requested.");
        }
        catch (Exception exception)
        {
            logger.LogCritical(
                exception,
                "PowerPosition worker stopped because scheduling could not continue.");
            throw;
        }
        finally
        {
            logger.LogInformation(
                "PowerPosition worker stopped.");
        }
    }
}
