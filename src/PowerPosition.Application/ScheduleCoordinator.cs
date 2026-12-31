using System.Security.Cryptography;
using System.Text;

namespace PowerPosition.Application;

public sealed class ScheduleCoordinator
{
    private readonly IClock _clock;
    private readonly GeneratePowerPositionReport _generateReport;
    private readonly IScheduleStore _store;
    private readonly TimeSpan _interval;
    private readonly int _maxPendingOccurrences;

    public ScheduleCoordinator(
        IClock clock,
        GeneratePowerPositionReport generateReport,
        IScheduleStore store,
        TimeSpan interval,
        int maxPendingOccurrences = 100)
    {
        _clock = clock
            ?? throw new ArgumentNullException(nameof(clock));
        _generateReport = generateReport
            ?? throw new ArgumentNullException(nameof(generateReport));
        _store = store
            ?? throw new ArgumentNullException(nameof(store));

        if (interval <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(
                nameof(interval),
                "Schedule interval must be positive.");
        }

        _interval = interval;
        _maxPendingOccurrences = maxPendingOccurrences;

        if (maxPendingOccurrences is < 1 or > 10000)
        {
            throw new ArgumentOutOfRangeException(
                nameof(maxPendingOccurrences),
                "Maximum pending occurrences must be between 1 and 10000.");
        }
    }

    public async Task RunAsync(
        CancellationToken cancellationToken)
    {
        await _store.InitializeAsync(cancellationToken);

        await RecoverPendingAsync(cancellationToken);

        var startupAtUtc = _clock.UtcNow;

        await RecoverElapsedRecurringAsync(
            startupAtUtc,
            cancellationToken);

        await CreateAndExecuteAsync(
            "startup",
            startupAtUtc,
            cancellationToken);

        var nextDueUtc = startupAtUtc.Add(_interval);

        while (!cancellationToken.IsCancellationRequested)
        {
            var nowUtc = _clock.UtcNow;
            var waitDuration = nextDueUtc - nowUtc;

            if (waitDuration > TimeSpan.Zero)
            {
                await Task.Delay(
                    waitDuration,
                    cancellationToken);
            }

            nowUtc = _clock.UtcNow;

            while (nextDueUtc <= nowUtc)
            {
                await CreateAndExecuteAsync(
                    "recurring",
                    nextDueUtc,
                    cancellationToken);

                nextDueUtc = nextDueUtc.Add(_interval);
            }
        }
    }

    private async Task RecoverPendingAsync(
        CancellationToken cancellationToken)
    {
        var pending = await _store.GetPendingAsync(
            cancellationToken);

        foreach (var occurrence in pending)
        {
            await ExecuteAsync(
                occurrence,
                cancellationToken);
        }
    }

    private async Task RecoverElapsedRecurringAsync(
        DateTimeOffset startupAtUtc,
        CancellationToken cancellationToken)
    {
        var lastScheduledAtUtc =
            await _store.GetLastScheduledAtUtcAsync(
                cancellationToken);

        if (lastScheduledAtUtc is null)
        {
            return;
        }

        var missedCount = 0;
        var nextMissedUtc =
            lastScheduledAtUtc.Value.Add(_interval);

        while (nextMissedUtc <= startupAtUtc)
        {
            missedCount++;
            nextMissedUtc =
                nextMissedUtc.Add(_interval);
        }

        var pendingCount = (
            await _store.GetPendingAsync(
                cancellationToken)).Count;

        if (pendingCount + missedCount >
            _maxPendingOccurrences)
        {
            throw new InvalidOperationException(
                $"Schedule backlog exceeds the configured maximum "
                + $"of {_maxPendingOccurrences} occurrences.");
        }

        nextMissedUtc =
            lastScheduledAtUtc.Value.Add(_interval);

        while (nextMissedUtc <= startupAtUtc)
        {
            await CreateAndExecuteAsync(
                "recurring",
                nextMissedUtc,
                cancellationToken);

            nextMissedUtc =
                nextMissedUtc.Add(_interval);
        }
    }

    private async Task CreateAndExecuteAsync(
        string kind,
        DateTimeOffset scheduledAtUtc,
        CancellationToken cancellationToken)
    {
        var id = CreateOccurrenceId(
            kind,
            scheduledAtUtc);
        var occurrence = new ScheduleOccurrence(
            id,
            scheduledAtUtc,
            ScheduleState.Pending,
            0,
            null,
            null);

        await _store.AddPendingAsync(
            occurrence,
            cancellationToken);

        await ExecuteAsync(
            occurrence,
            cancellationToken);
    }

    private async Task ExecuteAsync(
        ScheduleOccurrence occurrence,
        CancellationToken cancellationToken)
    {
        await _store.MarkStartedAsync(
            occurrence.Id,
            cancellationToken);

        try
        {
            var result = await _generateReport.ExecuteAsync(
                cancellationToken);

            await _store.MarkCompletedAsync(
                occurrence.Id,
                result.OutputPath,
                cancellationToken);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception)
        {
            var errorCode = exception.GetType().Name;

            await _store.MarkFailedAsync(
                occurrence.Id,
                errorCode,
                cancellationToken);
        }
    }

    private static string CreateOccurrenceId(
        string kind,
        DateTimeOffset scheduledAtUtc)
    {
        var key =
            $"{kind}|{scheduledAtUtc.ToUniversalTime():O}";
        var hash = SHA256.HashData(
            Encoding.UTF8.GetBytes(key));

        return new Guid(hash[..16]).ToString("N");
    }
}
