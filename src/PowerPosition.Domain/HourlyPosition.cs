namespace PowerPosition.Domain;

public sealed record HourlyPosition
{
    public HourlyPosition(TimeOnly localTime, double volume)
    {
        if (!double.IsFinite(volume))
        {
            throw new DomainException(
                "Power volume must be a finite number.");
        }

        LocalTime = localTime;
        Volume = volume;
    }

    public TimeOnly LocalTime { get; }

    public double Volume { get; }
}
