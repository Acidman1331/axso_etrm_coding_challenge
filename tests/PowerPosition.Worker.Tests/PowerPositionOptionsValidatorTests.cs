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
}
