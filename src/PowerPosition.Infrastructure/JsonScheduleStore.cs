using System.Text.Json;
using PowerPosition.Application;

namespace PowerPosition.Infrastructure;

public sealed class JsonScheduleStore : IScheduleStore
{
    private readonly string _statePath;
    private readonly SemaphoreSlim _gate = new(1, 1);

    public JsonScheduleStore(string stateDatabasePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(
            stateDatabasePath);

        _statePath = Path.GetFullPath(
            stateDatabasePath);
    }

    public async Task InitializeAsync(
        CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken);

        try
        {
            var directory =
                Path.GetDirectoryName(_statePath);

            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            if (!File.Exists(_statePath))
            {
                await WriteAsync(
                    Array.Empty<ScheduleOccurrence>(),
                    cancellationToken);
            }
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<IReadOnlyList<ScheduleOccurrence>> GetPendingAsync(
        CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken);

        try
        {
            var occurrences = await ReadAsync(
                cancellationToken);

            return occurrences
                .Where(occurrence =>
                    occurrence.State is ScheduleState.Pending
                        or ScheduleState.Started)
                .OrderBy(occurrence => occurrence.ScheduledAtUtc)
                .ToArray();
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<DateTimeOffset?> GetLastScheduledAtUtcAsync(
        CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken);

        try
        {
            var occurrences = await ReadAsync(
                cancellationToken);

            return occurrences.Count == 0
                ? null
                : occurrences.Max(
                    occurrence => occurrence.ScheduledAtUtc);
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task AddPendingAsync(
        ScheduleOccurrence occurrence,
        CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken);

        try
        {
            var occurrences = await ReadAsync(
                cancellationToken);
            var updated = occurrences
                .Where(existing =>
                    existing.Id != occurrence.Id)
                .Append(occurrence)
                .ToArray();

            await WriteAsync(
                updated,
                cancellationToken);
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task MarkStartedAsync(
        string occurrenceId,
        CancellationToken cancellationToken)
    {
        await UpdateAsync(
            occurrenceId,
            occurrence => occurrence with
            {
                State = ScheduleState.Started,
                AttemptCount = occurrence.AttemptCount + 1,
                ErrorCode = null
            },
            cancellationToken);
    }

    public async Task MarkCompletedAsync(
        string occurrenceId,
        string outputPath,
        CancellationToken cancellationToken)
    {
        await UpdateAsync(
            occurrenceId,
            occurrence => occurrence with
            {
                State = ScheduleState.Completed,
                OutputPath = outputPath,
                ErrorCode = null
            },
            cancellationToken);
    }

    public async Task MarkFailedAsync(
        string occurrenceId,
        string errorCode,
        CancellationToken cancellationToken)
    {
        await UpdateAsync(
            occurrenceId,
            occurrence => occurrence with
            {
                State = ScheduleState.Failed,
                ErrorCode = errorCode
            },
            cancellationToken);
    }

    private async Task UpdateAsync(
        string occurrenceId,
        Func<ScheduleOccurrence, ScheduleOccurrence> update,
        CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken);

        try
        {
            var occurrences = await ReadAsync(
                cancellationToken);
            var found = false;
            var updated = occurrences
                .Select(occurrence =>
                {
                    if (occurrence.Id != occurrenceId)
                    {
                        return occurrence;
                    }

                    found = true;
                    return update(occurrence);
                })
                .ToArray();

            if (!found)
            {
                throw new InvalidOperationException(
                    $"Schedule occurrence '{occurrenceId}' was not found.");
            }

            await WriteAsync(
                updated,
                cancellationToken);
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task<IReadOnlyList<ScheduleOccurrence>> ReadAsync(
        CancellationToken cancellationToken)
    {
        if (!File.Exists(_statePath))
        {
            return Array.Empty<ScheduleOccurrence>();
        }

        await using var stream = new FileStream(
            _statePath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            4096,
            FileOptions.Asynchronous | FileOptions.SequentialScan);

        var occurrences = await JsonSerializer.DeserializeAsync<
            ScheduleOccurrence[]>(
            stream,
            cancellationToken: cancellationToken);

        return occurrences ?? Array.Empty<ScheduleOccurrence>();
    }

    private async Task WriteAsync(
        IReadOnlyList<ScheduleOccurrence> occurrences,
        CancellationToken cancellationToken)
    {
        var directory =
            Path.GetDirectoryName(_statePath)
            ?? Directory.GetCurrentDirectory();
        var temporaryPath = Path.Combine(
            directory,
            $".{Path.GetFileName(_statePath)}.{Guid.NewGuid():N}.tmp");

        try
        {
            await using (var stream = new FileStream(
                temporaryPath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                4096,
                FileOptions.Asynchronous | FileOptions.SequentialScan))
            {
                await JsonSerializer.SerializeAsync(
                    stream,
                    occurrences,
                    cancellationToken: cancellationToken);
            }

            File.Move(
                temporaryPath,
                _statePath,
                overwrite: true);
        }
        finally
        {
            if (File.Exists(temporaryPath))
            {
                File.Delete(temporaryPath);
            }
        }
    }
}
