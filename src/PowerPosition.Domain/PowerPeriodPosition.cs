namespace PowerPosition.Domain;

public sealed record PowerPeriodPosition
{
    public PowerPeriodPosition(int period, double volume)
    {
        if (period is < 1 or > 25)
        {
            throw new DomainException(
                "Power period must be between 1 and 25.");
        }

        if (!double.IsFinite(volume))
        {
            throw new DomainException(
                "Power volume must be a finite number.");
        }

        Period = period;
        Volume = volume;
    }

    public int Period { get; }

    public double Volume { get; }
}
