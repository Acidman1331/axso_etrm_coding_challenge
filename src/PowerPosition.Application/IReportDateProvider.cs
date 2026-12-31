namespace PowerPosition.Application;

public interface IReportDateProvider
{
    DateOnly GetTradingDate(DateTimeOffset utcNow);
}
