using PowerPosition.Application;
using PowerPosition.Infrastructure;

namespace PowerPosition.Infrastructure.Tests;

public sealed class JsonScheduleStoreTests
{
    [Fact]
    public async Task Initialize_and_transitions_persist_recoverable_state()
    {
        var directory = Path.Combine(
            Path.GetTempPath(),
            $"PowerPosition.Store.{Guid.NewGuid():N}");
        var statePath = Path.Combine(
            directory,
            "schedule.json");

        try
        {
            var store = new JsonScheduleStore(statePath);
            await store.InitializeAsync(CancellationToken.None);

            var scheduledAt = new DateTimeOffset(
                2025,
                12,
                30,
                18,
                37,
                0,
                TimeSpan.Zero);
            var occurrence = new ScheduleOccurrence(
                "occurrence-1",
                scheduledAt,
                ScheduleState.Pending,
                0,
                null,
                null);

            await store.AddPendingAsync(
                occurrence,
                CancellationToken.None);
            await store.MarkStartedAsync(
                occurrence.Id,
                CancellationToken.None);

            var pending = await store.GetPendingAsync(
                CancellationToken.None);
            var recovered = Assert.Single(pending);

            Assert.Equal(
                ScheduleState.Started,
                recovered.State);
            Assert.Equal(1, recovered.AttemptCount);
            Assert.Equal(
                scheduledAt,
                await store.GetLastScheduledAtUtcAsync(
                    CancellationToken.None));

            await store.MarkCompletedAsync(
                occurrence.Id,
                "/reports/report.csv",
                CancellationToken.None);

            Assert.Empty(
                await store.GetPendingAsync(
                    CancellationToken.None));

            var reloaded = new JsonScheduleStore(
                statePath);
            await reloaded.InitializeAsync(
                CancellationToken.None);

            Assert.Empty(
                await reloaded.GetPendingAsync(
                    CancellationToken.None));
        }
        finally
        {
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, recursive: true);
            }
        }
    }

    [Fact]
    public async Task MarkFailed_keeps_failure_visible()
    {
        var directory = Path.Combine(
            Path.GetTempPath(),
            $"PowerPosition.Store.{Guid.NewGuid():N}");
        var statePath = Path.Combine(
            directory,
            "schedule.json");

        try
        {
            var store = new JsonScheduleStore(statePath);
            await store.InitializeAsync(CancellationToken.None);

            var occurrence = new ScheduleOccurrence(
                "occurrence-1",
                new DateTimeOffset(
                    2025,
                    12,
                    30,
                    18,
                    37,
                    0,
                    TimeSpan.Zero),
                ScheduleState.Pending,
                0,
                null,
                null);

            await store.AddPendingAsync(
                occurrence,
                CancellationToken.None);
            await store.MarkStartedAsync(
                occurrence.Id,
                CancellationToken.None);
            await store.MarkFailedAsync(
                occurrence.Id,
                "PowerTradeRetrievalException",
                CancellationToken.None);

            Assert.Empty(
                await store.GetPendingAsync(
                    CancellationToken.None));
        }
        finally
        {
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, recursive: true);
            }
        }
    }
}
