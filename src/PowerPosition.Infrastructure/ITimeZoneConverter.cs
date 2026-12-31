namespace PowerPosition.Infrastructure;

public interface ITimeZoneConverter
{
    string Id { get; }

    DateTimeOffset ConvertFromUtc(DateTimeOffset utcTimestamp);
}
