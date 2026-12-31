namespace PowerPosition.Domain;

public static class TradingPeriodMapper
{
    public static TradingPeriodLabel Map(DateOnly tradingDate, int period)
    {
        if (period is < 1 or > 25)
        {
            throw new DomainException(
                "Power period must be between 1 and 25.");
        }

        var wallClockDateTime = tradingDate
            .ToDateTime(TimeOnly.MinValue)
            .AddHours(period - 2);

        var localDate = DateOnly.FromDateTime(wallClockDateTime);
        var localTime = TimeOnly.FromDateTime(wallClockDateTime);

        var sequence = localTime.Hour == 23
            ? 0
            : localTime.Hour + 1;

        return new TradingPeriodLabel(localDate, localTime, sequence);
    }
}
