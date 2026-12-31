namespace PowerPosition.Infrastructure;

public sealed class RegionalTimeZoneConverter : ITimeZoneConverter
{
    private readonly TimeZoneInfo _timeZone;

    public RegionalTimeZoneConverter(
        string timezoneId = "Europe/London")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(timezoneId);

        _timeZone = Resolve(timezoneId);
        Id = _timeZone.Id;
    }

    public string Id { get; }

    public DateTimeOffset ConvertFromUtc(
        DateTimeOffset utcTimestamp)
    {
        return TimeZoneInfo.ConvertTime(
            utcTimestamp,
            _timeZone);
    }

    private static TimeZoneInfo Resolve(string timezoneId)
    {
        foreach (var candidateId in GetCandidateIds(timezoneId))
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById(candidateId);
            }
            catch (TimeZoneNotFoundException)
            {
            }
            catch (InvalidTimeZoneException)
            {
            }
        }

        throw new InvalidOperationException(
            $"The configured timezone '{timezoneId}' is not available on this system.");
    }

    private static IReadOnlyList<string> GetCandidateIds(string timezoneId)
    {
        var candidates = new List<string> { timezoneId };

        if (timezoneId.Equals(
                "GMT Standard Time",
                StringComparison.OrdinalIgnoreCase))
        {
            candidates.Add("Europe/London");
        }
        else if (timezoneId.Equals(
                "Europe/London",
                StringComparison.OrdinalIgnoreCase))
        {
            candidates.Add("GMT Standard Time");
        }

        return candidates;
    }
}
