using PowerPosition.Worker;
using Microsoft.Extensions.Options;
using PowerPosition.Infrastructure;

var builder = Host.CreateApplicationBuilder(args);

builder.Services
    .AddOptions<PowerPositionOptions>()
    .Bind(builder.Configuration.GetSection(PowerPositionOptions.SectionName))
    .ValidateOnStart();

builder.Services.AddSingleton<
    IValidateOptions<PowerPositionOptions>,
    PowerPositionOptionsValidator>();

builder.Services.AddSingleton<ITimeZoneConverter>(serviceProvider =>
{
    var options = serviceProvider
        .GetRequiredService<IOptions<PowerPositionOptions>>()
        .Value;

    return new RegionalTimeZoneConverter(options.TimeZoneId);
});

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
