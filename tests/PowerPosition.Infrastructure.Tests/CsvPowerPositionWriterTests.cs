using System.Globalization;
using PowerPosition.Domain;
using PowerPosition.Infrastructure;

namespace PowerPosition.Infrastructure.Tests;

public sealed class CsvPowerPositionWriterTests
{
    [Fact]
    public async Task WriteAsync_creates_exact_csv_with_london_filename()
    {
        var directory = CreateTemporaryDirectory();

        try
        {
            var writer = new CsvPowerPositionWriter(
                directory,
                new RegionalTimeZoneConverter("Europe/London"));
            var positions = new[]
            {
                new HourlyPosition(new TimeOnly(23, 0), 150d),
                new HourlyPosition(new TimeOnly(0, 0), 80d)
            };
            var extractedAt = new DateTimeOffset(
                2015,
                12,
                20,
                18,
                37,
                0,
                TimeSpan.Zero);

            var path = await writer.WriteAsync(
                positions,
                extractedAt,
                CancellationToken.None);

            Assert.Equal(
                "PowerPosition_20151220_1837.csv",
                Path.GetFileName(path));
            Assert.Equal(
                $"Local Time,Volume\n23:00,150\n00:00,80\n",
                await File.ReadAllTextAsync(path));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public async Task WriteAsync_uses_invariant_decimal_format_under_es_es()
    {
        var directory = CreateTemporaryDirectory();
        var previousCulture = CultureInfo.CurrentCulture;

        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("es-ES");
            var writer = new CsvPowerPositionWriter(
                directory,
                new RegionalTimeZoneConverter("Europe/London"));
            var positions = new[]
            {
                new HourlyPosition(new TimeOnly(23, 0), 12.5d)
            };

            var path = await writer.WriteAsync(
                positions,
                new DateTimeOffset(2015, 12, 20, 18, 37, 0, TimeSpan.Zero),
                CancellationToken.None);

            Assert.Contains("23:00,12.5\n", await File.ReadAllTextAsync(path));
        }
        finally
        {
            CultureInfo.CurrentCulture = previousCulture;
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public async Task WriteAsync_uses_configured_region_for_filename()
    {
        var directory = CreateTemporaryDirectory();

        try
        {
            var writer = new CsvPowerPositionWriter(
                directory,
                new RegionalTimeZoneConverter("Europe/Paris"));

            var path = await writer.WriteAsync(
                Array.Empty<HourlyPosition>(),
                new DateTimeOffset(2015, 12, 20, 18, 37, 0, TimeSpan.Zero),
                CancellationToken.None);

            Assert.Equal(
                "PowerPosition_20151220_1937.csv",
                Path.GetFileName(path));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public async Task WriteAsync_does_not_overwrite_existing_filename()
    {
        var directory = CreateTemporaryDirectory();

        try
        {
            var writer = new CsvPowerPositionWriter(
                directory,
                new RegionalTimeZoneConverter("Europe/London"));
            var extractedAt = new DateTimeOffset(
                2015,
                12,
                20,
                18,
                37,
                0,
                TimeSpan.Zero);
            var positions = Array.Empty<HourlyPosition>();

            await writer.WriteAsync(
                positions,
                extractedAt,
                CancellationToken.None);

            await Assert.ThrowsAsync<IOException>(
                () => writer.WriteAsync(
                    positions,
                    extractedAt,
                    CancellationToken.None));

            Assert.Single(
                Directory.GetFiles(directory, "PowerPosition_*.csv"));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public async Task WriteAsync_header_only_for_empty_positions()
    {
        var directory = CreateTemporaryDirectory();

        try
        {
            var writer = new CsvPowerPositionWriter(
                directory,
                new RegionalTimeZoneConverter("Europe/London"));
            var path = await writer.WriteAsync(
                Array.Empty<HourlyPosition>(),
                new DateTimeOffset(2015, 12, 20, 18, 37, 0, TimeSpan.Zero),
                CancellationToken.None);

            Assert.Equal(
                "Local Time,Volume\n",
                await File.ReadAllTextAsync(path));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    private static string CreateTemporaryDirectory()
    {
        var path = Path.Combine(
            Path.GetTempPath(),
            $"PowerPosition.Tests.{Guid.NewGuid():N}");

        Directory.CreateDirectory(path);
        return path;
    }
}
