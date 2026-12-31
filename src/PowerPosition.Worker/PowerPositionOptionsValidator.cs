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
