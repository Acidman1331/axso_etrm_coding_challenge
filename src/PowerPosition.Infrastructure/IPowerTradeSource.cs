using PowerPosition.Domain;

namespace PowerPosition.Infrastructure;

public interface IPowerTradeSource
{
    Task<IReadOnlyCollection<PowerTradePosition>> GetTradesAsync(
        DateOnly tradingDate,
        CancellationToken cancellationToken);
}
