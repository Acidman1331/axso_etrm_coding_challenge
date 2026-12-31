using System.Globalization;
using Axpo;

if (args.Length > 2)
{
    Console.Error.WriteLine(
        "Too many arguments. Use: <yyyy-MM-dd> [hh:mm].");
    Environment.Exit(2);
}

var date = args.Length == 0
    ? ReadDate()
    : ParseDate(args[0]);

var time = args.Length >= 2
    ? ParseTime(args[1])
    : args.Length == 0
        ? ReadTime()
        : new TimeSpan(0, 0, 0);

var requestedDateTime = date.Add(time);

Console.WriteLine($"Calling PowerService.GetTradesAsync({requestedDateTime:yyyy-MM-dd HH:mm})");

try
{
    var powerService = new PowerService();
    var trades = await powerService.GetTradesAsync(requestedDateTime);
    var tradeList = trades?.ToList() ?? [];

    Console.WriteLine($"Trades returned: {tradeList.Count}");

    if (tradeList.Count == 0)
    {
        Console.WriteLine("The service returned no trades for this date.");
        return;
    }

    var totalPeriods = 0;

    foreach (var trade in tradeList)
    {
        Console.WriteLine();
        Console.WriteLine($"TradeId: {trade.TradeId}");
        Console.WriteLine($"Date: {trade.Date:yyyy-MM-dd}");

        var periods = trade.Periods ?? [];
        Console.WriteLine($"Periods: {periods.Length}");
        totalPeriods += periods.Length;

        foreach (var period in periods)
        {
            Console.WriteLine(
                $"- Period {period.Period}: {period.Volume.ToString(CultureInfo.InvariantCulture)}");
        }
    }

    Console.WriteLine();
    Console.WriteLine($"Total period values: {totalPeriods}");
}
catch (PowerServiceException exception)
{
    Console.Error.WriteLine($"PowerServiceException: {exception.Message}");
    return;
}
catch (Exception exception)
{
    Console.Error.WriteLine($"{exception.GetType().FullName}: {exception.Message}");
    Environment.ExitCode = 1;
}

static DateTime ParseDate(string value)
{
    if (!DateTime.TryParseExact(
            value,
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var date))
    {
        Console.Error.WriteLine(
            $"Invalid date '{value}'. Use yyyy-MM-dd, for example 2015-04-02.");
        Environment.Exit(2);
    }

    return date;
}

static DateTime ReadDate()
{
    Console.Write("Enter date in yyyy-MM-dd format (for example 2015-04-02): ");
    var input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input))
    {
        Console.Error.WriteLine(
            "A date is required. Write it in yyyy-MM-dd format, for example 2015-04-02.");
        Environment.Exit(2);
    }

    return ParseDate(input);
}

static TimeSpan ParseTime(string value)
{
    if (!TimeSpan.TryParseExact(
            value,
            "hh\\:mm",
            CultureInfo.InvariantCulture,
            TimeSpanStyles.None,
            out var time))
    {
        Console.Error.WriteLine(
            $"Invalid time '{value}'. Use 24-hour hh:mm format, for example 13:30.");
        Environment.Exit(2);
    }

    return time;
}

static TimeSpan ReadTime()
{
    Console.Write("Enter time in 24-hour hh:mm format, or press Enter for 00:00: ");
    var input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input))
    {
        return TimeSpan.Zero;
    }

    return ParseTime(input);
}
