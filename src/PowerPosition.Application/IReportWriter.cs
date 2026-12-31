using PowerPosition.Domain;

namespace PowerPosition.Application;

public interface IReportWriter
{
    Task<string> WriteAsync(
        IReadOnlyList<HourlyPosition> positions,
        DateTimeOffset extractedAtUtc,
        CancellationToken cancellationToken);
}
