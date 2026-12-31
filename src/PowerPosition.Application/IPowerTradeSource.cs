using PowerPosition.Domain;

namespace PowerPosition.Application;

public interface IPowerTradeSource
{
    Task<IReadOnlyCollection<PowerTradePosition>> GetTradesAsync(
        DateOnly tradingDate,
        CancellationToken cancellationToken);
}
