namespace PowerPosition.Application;

public sealed class NextLondonCalendarDayProvider : IReportDateProvider
{
    private readonly TimeZoneInfo _londonTimeZone;

    public NextLondonCalendarDayProvider()
    {
        _londonTimeZone = ResolveLondon();
    }

    public DateOnly GetTradingDate(DateTimeOffset utcNow)
    {
        var londonNow = TimeZoneInfo.ConvertTime(
            utcNow,
            _londonTimeZone);

        return DateOnly.FromDateTime(londonNow.DateTime).AddDays(1);
    }

    private static TimeZoneInfo ResolveLondon()
    {
        foreach (var timezoneId in new[] { "Europe/London", "GMT Standard Time" })
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById(timezoneId);
            }
            catch (TimeZoneNotFoundException)
            {
            }
            catch (InvalidTimeZoneException)
            {
            }
        }

        throw new InvalidOperationException(
            "The Europe/London timezone is not available on this system.");
    }
}
