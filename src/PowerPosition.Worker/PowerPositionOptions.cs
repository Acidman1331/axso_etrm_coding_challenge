namespace PowerPosition.Worker;

public sealed class PowerPositionOptions
{
    public const string SectionName = "PowerPosition";

    public string TimeZoneId { get; init; } = "Europe/London";

    public string OutputDirectory { get; init; } = "./reports";

    public int IntervalMinutes { get; init; } = 5;

    public string StateDatabasePath { get; init; } =
        "./state/power-position.db";

    public int MaxPendingOccurrences { get; init; } = 100;

    public int MaxRetryAttempts { get; init; } = 3;

    public int RetryDelaySeconds { get; init; } = 1;

    public int ShutdownGracePeriodSeconds { get; init; } = 30;
}
