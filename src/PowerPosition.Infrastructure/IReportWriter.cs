using PowerPosition.Domain;

namespace PowerPosition.Infrastructure;

public interface IReportWriter
{
    Task<string> WriteAsync(
        IReadOnlyList<HourlyPosition> positions,
        DateTimeOffset extractedAtUtc,
        CancellationToken cancellationToken);
}
