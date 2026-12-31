using Microsoft.Extensions.Options;
using PowerPosition.Worker;

namespace PowerPosition.Worker.Tests;

public sealed class PowerPositionOptionsValidatorTests
{
    [Fact]
    public void Valid_timezone_passes_validation()
    {
        var result = new PowerPositionOptionsValidator().Validate(
            Options.DefaultName,
            new PowerPositionOptions
            {
                TimeZoneId = "Europe/Paris"
            });

        Assert.True(result.Succeeded);
    }

    [Fact]
    public void Empty_timezone_fails_validation()
    {
        var result = new PowerPositionOptionsValidator().Validate(
            Options.DefaultName,
            new PowerPositionOptions
            {
                TimeZoneId = " "
            });

        Assert.True(result.Failed);
        Assert.Contains("TimeZoneId", result.FailureMessage);
    }

    [Fact]
    public void Unknown_timezone_fails_validation()
    {
        var result = new PowerPositionOptionsValidator().Validate(
            Options.DefaultName,
            new PowerPositionOptions
            {
                TimeZoneId = "Region/That_Does_Not_Exist"
            });

        Assert.True(result.Failed);
        Assert.Contains("not available", result.FailureMessage);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(1441)]
    public void Invalid_interval_fails_validation(int intervalMinutes)
    {
        var result = new PowerPositionOptionsValidator().Validate(
            Options.DefaultName,
            new PowerPositionOptions
            {
                TimeZoneId = "Europe/London",
                IntervalMinutes = intervalMinutes
            });

        Assert.True(result.Failed);
        Assert.Contains("IntervalMinutes", result.FailureMessage);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(10001)]
    public void Invalid_backlog_limit_fails_validation(int limit)
    {
        var result = new PowerPositionOptionsValidator().Validate(
            Options.DefaultName,
            new PowerPositionOptions
            {
                TimeZoneId = "Europe/London",
                MaxPendingOccurrences = limit
            });

        Assert.True(result.Failed);
        Assert.Contains(
            "MaxPendingOccurrences",
            result.FailureMessage);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(11)]
    public void Invalid_retry_attempts_fail_validation(int attempts)
    {
        var result = new PowerPositionOptionsValidator().Validate(
            Options.DefaultName,
            new PowerPositionOptions
            {
                TimeZoneId = "Europe/London",
                MaxRetryAttempts = attempts
            });

        Assert.True(result.Failed);
        Assert.Contains(
            "MaxRetryAttempts",
            result.FailureMessage);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(301)]
    public void Invalid_retry_delay_fails_validation(int seconds)
    {
        var result = new PowerPositionOptionsValidator().Validate(
            Options.DefaultName,
            new PowerPositionOptions
            {
                TimeZoneId = "Europe/London",
                RetryDelaySeconds = seconds
            });

        Assert.True(result.Failed);
        Assert.Contains(
            "RetryDelaySeconds",
            result.FailureMessage);
    }
}
