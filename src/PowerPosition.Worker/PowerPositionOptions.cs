namespace PowerPosition.Worker;

public sealed class PowerPositionOptions
{
    public const string SectionName = "PowerPosition";

    public string TimeZoneId { get; init; } = "Europe/London";
}
