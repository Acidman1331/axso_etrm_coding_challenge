namespace PowerPosition.Domain;

public sealed record PowerTradePosition
{
    public PowerTradePosition(
        string tradeId,
        DateOnly tradingDate,
        IReadOnlyCollection<PowerPeriodPosition> periods)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tradeId);
        ArgumentNullException.ThrowIfNull(periods);

        TradeId = tradeId;
        TradingDate = tradingDate;
        Periods = periods;
    }

    public string TradeId { get; }

    public DateOnly TradingDate { get; }

    public IReadOnlyCollection<PowerPeriodPosition> Periods { get; }
}
