using Axpo;
using PowerPosition.Application;
using PowerPosition.Domain;

namespace PowerPosition.Infrastructure;

public sealed class PowerServiceTradeSource : IPowerTradeSource
{
    private readonly IPowerService _powerService;

    public PowerServiceTradeSource()
        : this(new PowerService())
    {
    }

    public PowerServiceTradeSource(IPowerService powerService)
    {
        _powerService = powerService
            ?? throw new ArgumentNullException(nameof(powerService));
    }

    public async Task<IReadOnlyCollection<PowerTradePosition>> GetTradesAsync(
        DateOnly tradingDate,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var vendorDate = new DateTime(
            tradingDate.Year,
            tradingDate.Month,
            tradingDate.Day,
            0,
            0,
            0,
            DateTimeKind.Unspecified);

        try
        {
            var trades = await _powerService.GetTradesAsync(vendorDate);
            cancellationToken.ThrowIfCancellationRequested();

            var result = new List<PowerTradePosition>();

            foreach (var trade in trades)
            {
                if (trade.Periods is null)
                {
                    throw new InvalidDataException(
                        $"Power trade '{trade.TradeId}' returned a null period collection.");
                }

                var periods = trade.Periods
                    .Select(period => new PowerPeriodPosition(
                        period.Period,
                        period.Volume))
                    .ToArray();

                var tradeDate = DateOnly.FromDateTime(trade.Date);

                result.Add(new PowerTradePosition(
                    trade.TradeId,
                    tradeDate,
                    periods));
            }

            return result;
        }
        catch (PowerServiceException exception)
        {
            throw new PowerTradeRetrievalException(
                "PowerService could not retrieve the requested power trades.",
                exception);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception) when (
            exception is not InvalidDataException
            and not DomainException)
        {
            throw new PowerTradeRetrievalException(
                "PowerService returned an unexpected data or service error.",
                exception);
        }
    }
}
