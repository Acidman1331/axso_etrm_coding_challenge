namespace PowerPosition.Application;

public sealed record ScheduleOccurrence(
    string Id,
    DateTimeOffset ScheduledAtUtc,
    ScheduleState State,
    int AttemptCount,
    string? OutputPath,
    string? ErrorCode);
