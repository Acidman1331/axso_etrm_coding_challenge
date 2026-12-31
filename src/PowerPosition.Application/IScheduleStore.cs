namespace PowerPosition.Application;

public interface IScheduleStore
{
    Task InitializeAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<ScheduleOccurrence>> GetPendingAsync(
        CancellationToken cancellationToken);

    Task<DateTimeOffset?> GetLastScheduledAtUtcAsync(
        CancellationToken cancellationToken);

    Task AddPendingAsync(
        ScheduleOccurrence occurrence,
        CancellationToken cancellationToken);

    Task MarkStartedAsync(
        string occurrenceId,
        CancellationToken cancellationToken);

    Task MarkCompletedAsync(
        string occurrenceId,
        string outputPath,
        CancellationToken cancellationToken);

    Task MarkFailedAsync(
        string occurrenceId,
        string errorCode,
        CancellationToken cancellationToken);
}
