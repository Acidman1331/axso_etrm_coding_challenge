using System.Globalization;
using System.Text;
using PowerPosition.Application;
using PowerPosition.Domain;

namespace PowerPosition.Infrastructure;

public sealed class CsvPowerPositionWriter : IReportWriter
{
    private readonly ITimeZoneConverter _timeZoneConverter;
    private readonly string _outputDirectory;

    public CsvPowerPositionWriter(
        string outputDirectory,
        ITimeZoneConverter timeZoneConverter)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(outputDirectory);
        ArgumentNullException.ThrowIfNull(timeZoneConverter);

        _outputDirectory = Path.GetFullPath(outputDirectory);
        _timeZoneConverter = timeZoneConverter;
    }

    public async Task<string> WriteAsync(
        IReadOnlyList<HourlyPosition> positions,
        DateTimeOffset extractedAtUtc,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(positions);
        cancellationToken.ThrowIfCancellationRequested();

        Directory.CreateDirectory(_outputDirectory);

        var localTimestamp =
            _timeZoneConverter.ConvertFromUtc(extractedAtUtc);
        var fileName =
            $"PowerPosition_{localTimestamp:yyyyMMdd_HHmm}.csv";
        var finalPath = Path.Combine(_outputDirectory, fileName);

        if (File.Exists(finalPath))
        {
            throw new IOException(
                $"A report already exists for this extract timestamp: '{finalPath}'.");
        }

        var temporaryPath = Path.Combine(
            _outputDirectory,
            $".{fileName}.{Guid.NewGuid():N}.tmp");

        try
        {
            await using (var stream = new FileStream(
                temporaryPath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                4096,
                FileOptions.Asynchronous | FileOptions.SequentialScan))
            await using (var writer = new StreamWriter(
                stream,
                new UTF8Encoding(encoderShouldEmitUTF8Identifier: false)))
            {
                writer.NewLine = "\n";

                await writer.WriteLineAsync(
                    "Local Time,Volume".AsMemory(),
                    cancellationToken);

                foreach (var position in positions)
                {
                    var line =
                        $"{position.LocalTime:HH\\:mm},{position.Volume.ToString("R", CultureInfo.InvariantCulture)}";

                    await writer.WriteLineAsync(
                        line.AsMemory(),
                        cancellationToken);
                }

                await writer.FlushAsync(cancellationToken);
            }

            if (File.Exists(finalPath))
            {
                throw new IOException(
                    $"A report already exists for this extract timestamp: '{finalPath}'.");
            }

            File.Move(temporaryPath, finalPath, overwrite: false);
            return finalPath;
        }
        finally
        {
            if (File.Exists(temporaryPath))
            {
                try
                {
                    File.Delete(temporaryPath);
                }
                catch (IOException)
                {
                }
                catch (UnauthorizedAccessException)
                {
                }
            }
        }
    }
}
