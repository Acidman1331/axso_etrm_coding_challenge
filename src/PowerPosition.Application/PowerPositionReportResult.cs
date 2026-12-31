namespace PowerPosition.Application;

public sealed record PowerPositionReportResult(
    DateOnly TradingDate,
    DateTimeOffset ExtractedAtUtc,
    string OutputPath,
    int TradeCount,
    int PeriodCount);
