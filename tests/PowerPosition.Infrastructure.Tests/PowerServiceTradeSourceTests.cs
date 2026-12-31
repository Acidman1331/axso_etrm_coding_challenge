using PowerPosition.Infrastructure;

namespace PowerPosition.Infrastructure.Tests;

public sealed class PowerServiceTradeSourceTests
{
    [Fact]
    public async Task Real_power_service_returns_application_trade_positions()
    {
        var source = new PowerServiceTradeSource();

        var trades = await source.GetTradesAsync(
            new DateOnly(2015, 4, 2),
            CancellationToken.None);

        Assert.NotEmpty(trades);

        foreach (var trade in trades)
        {
            Assert.Equal(new DateOnly(2015, 4, 2), trade.TradingDate);
            Assert.NotEmpty(trade.Periods);

            foreach (var period in trade.Periods)
            {
                Assert.InRange(period.Period, 1, 25);
                Assert.True(double.IsFinite(period.Volume));
            }
        }
    }
}
