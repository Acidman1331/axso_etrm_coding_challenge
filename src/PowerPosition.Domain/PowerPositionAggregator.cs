namespace PowerPosition.Domain;

public sealed class PowerPositionAggregator
{
    public IReadOnlyList<HourlyPosition> Aggregate(
        DateOnly tradingDate,
        IReadOnlyCollection<PowerTradePosition> trades)
    {
        ArgumentNullException.ThrowIfNull(trades);

        var volumesByTime = new Dictionary<TimeOnly, double>();

        foreach (var trade in trades)
        {
            ArgumentNullException.ThrowIfNull(trade);

            if (trade.TradingDate != tradingDate)
            {
                throw new DomainException(
                    $"Trade '{trade.TradeId}' belongs to {trade.TradingDate:yyyy-MM-dd}, "
                    + $"but the requested trading date is {tradingDate:yyyy-MM-dd}.");
            }

            foreach (var period in trade.Periods)
            {
                var label = TradingPeriodMapper.Map(tradingDate, period.Period);

                volumesByTime.TryGetValue(label.LocalTime, out var existingVolume);
                volumesByTime[label.LocalTime] = existingVolume + period.Volume;
            }
        }

        return volumesByTime
            .Select(entry => new HourlyPosition(entry.Key, entry.Value))
            .OrderBy(position => position.LocalTime.Hour == 23
                ? 0
                : position.LocalTime.Hour + 1)
            .ToArray();
    }
}
