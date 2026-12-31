using Microsoft.Extensions.Options;
using PowerPosition.Infrastructure;

namespace PowerPosition.Worker;

public sealed class PowerPositionOptionsValidator :
    IValidateOptions<PowerPositionOptions>
{
    public ValidateOptionsResult Validate(
        string? name,
        PowerPositionOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.TimeZoneId))
        {
            return ValidateOptionsResult.Fail(
                "PowerPosition:TimeZoneId is required.");
        }

        if (options.IntervalMinutes is < 1 or > 1440)
        {
            return ValidateOptionsResult.Fail(
                "PowerPosition:IntervalMinutes must be between 1 and 1440.");
        }

        if (string.IsNullOrWhiteSpace(options.OutputDirectory))
        {
            return ValidateOptionsResult.Fail(
                "PowerPosition:OutputDirectory is required.");
        }

        if (string.IsNullOrWhiteSpace(options.StateDatabasePath))
        {
            return ValidateOptionsResult.Fail(
                "PowerPosition:StateDatabasePath is required.");
        }

        if (options.MaxPendingOccurrences is < 1 or > 10000)
        {
            return ValidateOptionsResult.Fail(
                "PowerPosition:MaxPendingOccurrences must be between 1 and 10000.");
        }

        if (options.MaxRetryAttempts is < 1 or > 10)
        {
            return ValidateOptionsResult.Fail(
                "PowerPosition:MaxRetryAttempts must be between 1 and 10.");
        }

        if (options.RetryDelaySeconds is < 0 or > 300)
        {
            return ValidateOptionsResult.Fail(
                "PowerPosition:RetryDelaySeconds must be between 0 and 300.");
        }

        if (options.ShutdownGracePeriodSeconds is < 1 or > 300)
        {
            return ValidateOptionsResult.Fail(
                "PowerPosition:ShutdownGracePeriodSeconds must be between 1 and 300.");
        }

        var outputDirectory =
            Path.GetFullPath(options.OutputDirectory);
        var stateDirectory =
            Path.GetDirectoryName(
                Path.GetFullPath(options.StateDatabasePath));

        if (Directory.Exists(outputDirectory)
            && !string.IsNullOrWhiteSpace(stateDirectory)
            && outputDirectory.Equals(
                stateDirectory,
                StringComparison.OrdinalIgnoreCase))
        {
            return ValidateOptionsResult.Fail(
                "PowerPosition:OutputDirectory and state directory must be different.");
        }

        try
        {
            var converter = new RegionalTimeZoneConverter(
                options.TimeZoneId);

            return ValidateOptionsResult.Success;
        }
        catch (InvalidOperationException exception)
        {
            return ValidateOptionsResult.Fail(
                $"PowerPosition:TimeZoneId '{options.TimeZoneId}' is invalid: "
                + exception.Message);
        }
    }
}
