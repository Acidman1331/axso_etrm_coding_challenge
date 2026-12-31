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
}
