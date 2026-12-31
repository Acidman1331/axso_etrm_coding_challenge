using PowerPosition.Infrastructure;

namespace PowerPosition.Infrastructure.Tests;

public sealed class RegionalTimeZoneConverterTests
{
    [Fact]
    public void ConvertFromUtc_resolves_london_with_dst()
    {
        var london = new RegionalTimeZoneConverter("Europe/London");

        var winter = london.ConvertFromUtc(
            new DateTimeOffset(2015, 1, 1, 12, 0, 0, TimeSpan.Zero));
        var summer = london.ConvertFromUtc(
            new DateTimeOffset(2015, 7, 1, 12, 0, 0, TimeSpan.Zero));

        Assert.Equal(TimeSpan.Zero, winter.Offset);
        Assert.Equal(TimeSpan.FromHours(1), summer.Offset);
    }

    [Fact]
    public void ConvertFromUtc_supports_another_configured_region()
    {
        var paris = new RegionalTimeZoneConverter("Europe/Paris");

        var winter = paris.ConvertFromUtc(
            new DateTimeOffset(2015, 1, 1, 12, 0, 0, TimeSpan.Zero));
        var summer = paris.ConvertFromUtc(
            new DateTimeOffset(2015, 7, 1, 12, 0, 0, TimeSpan.Zero));

        Assert.Equal(TimeSpan.FromHours(1), winter.Offset);
        Assert.Equal(TimeSpan.FromHours(2), summer.Offset);
    }

    [Fact]
    public void Constructor_rejects_unknown_timezone()
    {
        Assert.Throws<InvalidOperationException>(
            () => new RegionalTimeZoneConverter(
                "Region/That_Does_Not_Exist"));
    }
}
