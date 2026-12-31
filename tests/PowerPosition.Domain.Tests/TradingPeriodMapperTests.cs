using PowerPosition.Domain;

namespace PowerPosition.Domain.Tests;

public sealed class TradingPeriodMapperTests
{
    private static readonly DateOnly TradingDate =
        new(2015, 4, 1);

    [Theory]
    [InlineData(1, 2015, 3, 31, 23)]
    [InlineData(2, 2015, 4, 1, 0)]
    [InlineData(24, 2015, 4, 1, 22)]
    [InlineData(25, 2015, 4, 1, 23)]
    public void Map_returns_expected_local_period(
        int period,
        int year,
        int month,
        int day,
        int hour)
    {
        var result = TradingPeriodMapper.Map(TradingDate, period);

        Assert.Equal(new DateOnly(year, month, day), result.LocalDate);
        Assert.Equal(new TimeOnly(hour, 0), result.LocalTime);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(26)]
    public void Map_rejects_period_outside_supported_range(int period)
    {
        Assert.Throws<DomainException>(
            () => TradingPeriodMapper.Map(TradingDate, period));
    }
}
