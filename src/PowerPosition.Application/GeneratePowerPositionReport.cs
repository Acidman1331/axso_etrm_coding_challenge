using PowerPosition.Domain;

namespace PowerPosition.Application;

public sealed class GeneratePowerPositionReport
{
    private readonly IClock _clock;
    private readonly IReportDateProvider _reportDateProvider;
    private readonly IPowerTradeSource _tradeSource;
    private readonly IReportWriter _reportWriter;
    private readonly PowerPositionAggregator _aggregator;
    private readonly int _maxRetrievalAttempts;
    private readonly TimeSpan _retryDelay;

    public GeneratePowerPositionReport(
        IClock clock,
        IReportDateProvider reportDateProvider,
        IPowerTradeSource tradeSource,
        IReportWriter reportWriter,
        PowerPositionAggregator? aggregator = null,
        int maxRetrievalAttempts = 3,
        TimeSpan? retryDelay = null)
    {
        _clock = clock
            ?? throw new ArgumentNullException(nameof(clock));
        _reportDateProvider = reportDateProvider
            ?? throw new ArgumentNullException(nameof(reportDateProvider));
        _tradeSource = tradeSource
            ?? throw new ArgumentNullException(nameof(tradeSource));
        _reportWriter = reportWriter
            ?? throw new ArgumentNullException(nameof(reportWriter));
        _aggregator = aggregator ?? new PowerPositionAggregator();

        if (maxRetrievalAttempts is < 1 or > 10)
        {
            throw new ArgumentOutOfRangeException(
                nameof(maxRetrievalAttempts),
                "Retrieval attempts must be between 1 and 10.");
        }

        _maxRetrievalAttempts = maxRetrievalAttempts;
        _retryDelay = retryDelay ?? TimeSpan.FromSeconds(1);

        if (_retryDelay < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(
                nameof(retryDelay),
                "Retry delay cannot be negative.");
        }
    }

    public async Task<PowerPositionReportResult> ExecuteAsync(
        CancellationToken cancellationToken)
    {
        var extractedAtUtc = _clock.UtcNow;
        var tradingDate =
            _reportDateProvider.GetTradingDate(extractedAtUtc);

        IReadOnlyCollection<PowerTradePosition> trades;

        var attempt = 1;
        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                trades = await _tradeSource.GetTradesAsync(
                    tradingDate,
                    cancellationToken);
                break;
            }
            catch (PowerTradeRetrievalException) when (
                attempt < _maxRetrievalAttempts)
            {
                attempt++;

                if (_retryDelay > TimeSpan.Zero)
                {
                    await Task.Delay(
                        _retryDelay,
                        cancellationToken);
                }
            }
        }

        var positions = _aggregator.Aggregate(
            tradingDate,
            trades);

        var outputPath = await _reportWriter.WriteAsync(
            positions,
            extractedAtUtc,
            cancellationToken);

        var periodCount = trades.Sum(
            trade => trade.Periods.Count);

        return new PowerPositionReportResult(
            tradingDate,
            extractedAtUtc,
            outputPath,
            trades.Count,
            periodCount);
    }
}
