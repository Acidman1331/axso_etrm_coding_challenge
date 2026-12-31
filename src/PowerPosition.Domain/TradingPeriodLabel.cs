namespace PowerPosition.Domain;

public sealed record TradingPeriodLabel(
    DateOnly LocalDate,
    TimeOnly LocalTime,
    int Sequence);
