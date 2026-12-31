using PowerPosition.Application;
using PowerPosition.Domain;

namespace PowerPosition.Application.Tests;

public sealed class GeneratePowerPositionReportTests
{
    [Fact]
    public async Task ExecuteAsync_generates_report_for_provider_trading_date()
    {
        var clock = new FixedClock(
            new DateTimeOffset(2025, 12, 30, 18, 37, 0, TimeSpan.Zero));
        var provider = new FixedReportDateProvider(
            new DateOnly(2025, 12, 31));
        var trade = CreateTrade(
            new DateOnly(2025, 12, 31),
            (1, 100d),
            (12, -20d),
            (24, 100d));
        var source = new FakeTradeSource(
            _ => Task.FromResult<IReadOnlyCollection<PowerTradePosition>>(
                new[] { trade }));
        var writer = new FakeReportWriter(
            "/reports/PowerPosition_20251230_1837.csv");
        var useCase = CreateUseCase(
            clock,
            provider,
            source,
            writer);

        var result = await useCase.ExecuteAsync(
            CancellationToken.None);

        Assert.Equal(new DateOnly(2025, 12, 31), result.TradingDate);
        Assert.Equal(clock.UtcNow, result.ExtractedAtUtc);
        Assert.Equal("/reports/PowerPosition_20251230_1837.csv", result.OutputPath);
        Assert.Equal(1, result.TradeCount);
        Assert.Equal(3, result.PeriodCount);
        Assert.Equal(new DateOnly(2025, 12, 31), source.LastRequestedDate);
        Assert.Equal(1, writer.WriteCount);
    }

    [Fact]
    public async Task ExecuteAsync_retries_transient_trade_retrieval()
    {
        var attempts = 0;
        var source = new FakeTradeSource(
            _ =>
            {
                attempts++;

                if (attempts < 3)
                {
                    throw new PowerTradeRetrievalException(
                        "Transient failure.",
                        new IOException("Temporary service failure."));
                }

                var trade = CreateTrade(
                    new DateOnly(2025, 12, 31),
                    (1, 100d));

                return Task.FromResult<IReadOnlyCollection<PowerTradePosition>>(
                    new[] { trade });
            });
        var useCase = CreateUseCase(
            new FixedClock(
                new DateTimeOffset(2025, 12, 30, 18, 37, 0, TimeSpan.Zero)),
            new FixedReportDateProvider(
                new DateOnly(2025, 12, 31)),
            source,
            new FakeReportWriter("report.csv"),
            maxRetrievalAttempts: 3,
            retryDelay: TimeSpan.Zero);

        var result = await useCase.ExecuteAsync(
            CancellationToken.None);

        Assert.Equal(3, attempts);
        Assert.Equal(1, result.TradeCount);
    }

    [Fact]
    public async Task ExecuteAsync_exhausted_transient_retrieval_throws()
    {
        var attempts = 0;
        var source = new FakeTradeSource(
            _ =>
            {
                attempts++;
                throw new PowerTradeRetrievalException(
                    "Transient failure.",
                    new IOException("Temporary service failure."));
            });
        var useCase = CreateUseCase(
            new FixedClock(
                new DateTimeOffset(2025, 12, 30, 18, 37, 0, TimeSpan.Zero)),
            new FixedReportDateProvider(
                new DateOnly(2025, 12, 31)),
            source,
            new FakeReportWriter("report.csv"),
            maxRetrievalAttempts: 3,
            retryDelay: TimeSpan.Zero);

        await Assert.ThrowsAsync<PowerTradeRetrievalException>(
            () => useCase.ExecuteAsync(CancellationToken.None));

        Assert.Equal(3, attempts);
    }

    [Fact]
    public async Task ExecuteAsync_does_not_retry_domain_validation_failure()
    {
        var attempts = 0;
        var source = new FakeTradeSource(
            _ =>
            {
                attempts++;
                throw new DomainException(
                    "Invalid period data.");
            });
        var useCase = CreateUseCase(
            new FixedClock(
                new DateTimeOffset(2025, 12, 30, 18, 37, 0, TimeSpan.Zero)),
            new FixedReportDateProvider(
                new DateOnly(2025, 12, 31)),
            source,
            new FakeReportWriter("report.csv"));

        await Assert.ThrowsAsync<DomainException>(
            () => useCase.ExecuteAsync(CancellationToken.None));

        Assert.Equal(1, attempts);
    }

    [Fact]
    public async Task ExecuteAsync_passes_cancellation_to_trade_source()
    {
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        var source = new FakeTradeSource(
            _ => Task.FromResult<IReadOnlyCollection<PowerTradePosition>>(
                Array.Empty<PowerTradePosition>()));
        var useCase = CreateUseCase(
            new FixedClock(
                new DateTimeOffset(2025, 12, 30, 18, 37, 0, TimeSpan.Zero)),
            new FixedReportDateProvider(
                new DateOnly(2025, 12, 31)),
            source,
            new FakeReportWriter("report.csv"));

        await Assert.ThrowsAsync<OperationCanceledException>(
            () => useCase.ExecuteAsync(cancellation.Token));
    }

    [Fact]
    public void NextLondonCalendarDayProvider_returns_next_london_calendar_day()
    {
        var provider = new NextLondonCalendarDayProvider();

        var winterTradingDate = provider.GetTradingDate(
            new DateTimeOffset(2025, 12, 30, 18, 37, 0, TimeSpan.Zero));

        Assert.Equal(new DateOnly(2025, 12, 31), winterTradingDate);
    }

    private static GeneratePowerPositionReport CreateUseCase(
        IClock clock,
        IReportDateProvider provider,
        IPowerTradeSource source,
        IReportWriter writer,
        int maxRetrievalAttempts = 3,
        TimeSpan? retryDelay = null)
    {
        return new GeneratePowerPositionReport(
            clock,
            provider,
            source,
            writer,
            maxRetrievalAttempts: maxRetrievalAttempts,
            retryDelay: retryDelay);
    }

    private static PowerTradePosition CreateTrade(
        DateOnly date,
        params (int Period, double Volume)[] periods)
    {
        return new PowerTradePosition(
            "trade-1",
            date,
            periods
                .Select(period => new PowerPeriodPosition(
                    period.Period,
                    period.Volume))
                .ToArray());
    }

    private sealed class FixedClock : IClock
    {
        public FixedClock(DateTimeOffset utcNow)
        {
            UtcNow = utcNow;
        }

        public DateTimeOffset UtcNow { get; }
    }

    private sealed class FixedReportDateProvider : IReportDateProvider
    {
        private readonly DateOnly _tradingDate;

        public FixedReportDateProvider(DateOnly tradingDate)
        {
            _tradingDate = tradingDate;
        }

        public DateOnly GetTradingDate(DateTimeOffset utcNow)
        {
            return _tradingDate;
        }
    }

    private sealed class FakeTradeSource : IPowerTradeSource
    {
        private readonly Func<
            DateOnly,
            Task<IReadOnlyCollection<PowerTradePosition>>> _handler;

        public FakeTradeSource(
            Func<DateOnly, Task<IReadOnlyCollection<PowerTradePosition>>> handler)
        {
            _handler = handler;
        }

        public DateOnly? LastRequestedDate { get; private set; }

        public async Task<IReadOnlyCollection<PowerTradePosition>> GetTradesAsync(
            DateOnly tradingDate,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            LastRequestedDate = tradingDate;
            return await _handler(tradingDate);
        }
    }

    private sealed class FakeReportWriter : IReportWriter
    {
        private readonly string _outputPath;

        public FakeReportWriter(string outputPath)
        {
            _outputPath = outputPath;
        }

        public int WriteCount { get; private set; }

        public Task<string> WriteAsync(
            IReadOnlyList<HourlyPosition> positions,
            DateTimeOffset extractedAtUtc,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            WriteCount++;
            return Task.FromResult(_outputPath);
        }
    }
}
