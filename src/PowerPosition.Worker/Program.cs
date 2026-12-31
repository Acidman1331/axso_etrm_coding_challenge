using PowerPosition.Worker;
using Microsoft.Extensions.Options;
using PowerPosition.Infrastructure;
using PowerPosition.Application;

var builder = Host.CreateApplicationBuilder(args);

builder.Services
    .AddOptions<PowerPositionOptions>()
    .Bind(builder.Configuration.GetSection(PowerPositionOptions.SectionName))
    .ValidateOnStart();

var shutdownGracePeriodSeconds =
    builder.Configuration.GetValue(
        "PowerPosition:ShutdownGracePeriodSeconds",
        30);

builder.Services.Configure<HostOptions>(options =>
{
    options.ShutdownTimeout =
        TimeSpan.FromSeconds(shutdownGracePeriodSeconds);
});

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

builder.Services.AddSingleton<IClock, SystemClock>();
builder.Services.AddSingleton<IReportDateProvider, NextLondonCalendarDayProvider>();
builder.Services.AddSingleton<IPowerTradeSource, PowerServiceTradeSource>();
builder.Services.AddSingleton<IReportWriter>(serviceProvider =>
{
    var options = serviceProvider
        .GetRequiredService<IOptions<PowerPositionOptions>>()
        .Value;
    var timeZoneConverter = serviceProvider
        .GetRequiredService<ITimeZoneConverter>();

    return new CsvPowerPositionWriter(
        options.OutputDirectory,
        timeZoneConverter);
});
builder.Services.AddSingleton<GeneratePowerPositionReport>(serviceProvider =>
{
    var options = serviceProvider
        .GetRequiredService<IOptions<PowerPositionOptions>>()
        .Value;

    return new GeneratePowerPositionReport(
        serviceProvider.GetRequiredService<IClock>(),
        serviceProvider.GetRequiredService<IReportDateProvider>(),
        serviceProvider.GetRequiredService<IPowerTradeSource>(),
        serviceProvider.GetRequiredService<IReportWriter>(),
        maxRetrievalAttempts: options.MaxRetryAttempts,
        retryDelay: TimeSpan.FromSeconds(options.RetryDelaySeconds));
});
builder.Services.AddSingleton<IScheduleStore>(serviceProvider =>
{
    var options = serviceProvider
        .GetRequiredService<IOptions<PowerPositionOptions>>()
        .Value;

    return new JsonScheduleStore(
        options.StateDatabasePath);
});
builder.Services.AddSingleton<ScheduleCoordinator>(serviceProvider =>
{
    var options = serviceProvider
        .GetRequiredService<IOptions<PowerPositionOptions>>()
        .Value;

    return new ScheduleCoordinator(
        serviceProvider.GetRequiredService<IClock>(),
        serviceProvider.GetRequiredService<GeneratePowerPositionReport>(),
        serviceProvider.GetRequiredService<IScheduleStore>(),
        TimeSpan.FromMinutes(options.IntervalMinutes),
        options.MaxPendingOccurrences);
});

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
