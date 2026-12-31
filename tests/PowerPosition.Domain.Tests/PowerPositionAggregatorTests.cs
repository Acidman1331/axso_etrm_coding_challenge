using PowerPosition.Domain;

namespace PowerPosition.Domain.Tests;

public sealed class PowerPositionAggregatorTests
{
    private static readonly DateOnly TradingDate =
        new(2015, 4, 1);

    [Fact]
    public void Aggregate_sums_multiple_trades_and_negative_volumes()
    {
        var trades = new[]
        {
            CreateTrade(
                "trade-1",
                (1, 100d),
                (12, 100d),
                (24, 100d)),
            CreateTrade(
                "trade-2",
                (1, 50d),
                (12, -20d),
                (24, -20d))
        };

        var result = new PowerPositionAggregator()
            .Aggregate(TradingDate, trades);

        Assert.Equal(150d, FindVolume(result, 23));
        Assert.Equal(80d, FindVolume(result, 10));
        Assert.Equal(80d, FindVolume(result, 22));
    }

    [Fact]
    public void Aggregate_returns_positions_in_trading_sequence()
    {
        var trades = new[]
        {
            CreateTrade(
                "trade-1",
                (1, 1d),
                (2, 2d),
                (3, 3d),
                (24, 24d))
        };

        var result = new PowerPositionAggregator()
            .Aggregate(TradingDate, trades);

        var hours = result.Select(position => position.LocalTime.Hour).ToArray();

        Assert.Equal(
            new[] { 23, 0, 1, 22 },
            hours);
    }

    [Fact]
    public void Aggregate_sums_duplicate_wall_clock_labels()
    {
        var trades = new[]
        {
            CreateTrade(
                "trade-1",
                (1, 10d),
                (25, 30d))
        };

        var result = new PowerPositionAggregator()
            .Aggregate(TradingDate, trades);

        Assert.Single(result);
        Assert.Equal(23, result[0].LocalTime.Hour);
        Assert.Equal(40d, result[0].Volume);
    }

    [Fact]
    public void Aggregate_empty_trades_returns_empty_report()
    {
        var result = new PowerPositionAggregator()
            .Aggregate(TradingDate, Array.Empty<PowerTradePosition>());

        Assert.Empty(result);
    }

    [Fact]
    public void Aggregate_rejects_trade_from_another_trading_date()
    {
        var trade = new PowerTradePosition(
            "trade-1",
            TradingDate.AddDays(1),
            new[]
            {
                new PowerPeriodPosition(1, 100d)
            });

        Assert.Throws<DomainException>(
            () => new PowerPositionAggregator()
                .Aggregate(
                    TradingDate,
                    new[] { trade }));
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void Period_rejects_non_finite_volume(double volume)
    {
        Assert.Throws<DomainException>(
            () => new PowerPeriodPosition(1, volume));
    }

    private static PowerTradePosition CreateTrade(
        string tradeId,
        params (int Period, double Volume)[] periodVolumes)
    {
        var periods = periodVolumes
            .Select(value => new PowerPeriodPosition(
                value.Period,
                value.Volume))
            .ToArray();

        return new PowerTradePosition(
            tradeId,
            TradingDate,
            periods);
    }

    private static double FindVolume(
        IReadOnlyList<HourlyPosition> positions,
        int hour)
    {
        return positions
            .Single(position => position.LocalTime.Hour == hour)
            .Volume;
    }
}
