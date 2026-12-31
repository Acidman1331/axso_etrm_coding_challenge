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
