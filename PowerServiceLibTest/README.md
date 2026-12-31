# PowerService Library POC

This is a small .NET 10 console application used to verify the supplied
`PowerService.dll` and inspect its real API and data.

It does not implement scheduling, aggregation, CSV output, or persistence.

## Build

Run from the repository root:

```powershell
dotnet build .\PowerServiceLibTest\PowerServiceLibTest.csproj
```

## Run

Run without arguments and enter both values interactively:

```powershell
dotnet run --project .\PowerServiceLibTest\PowerServiceLibTest.csproj
```

The application prompts for the date and time. Pressing Enter for the time
uses `00:00`.

Run with a custom date and the default time (`00:00`):

```powershell
dotnet run --project .\PowerServiceLibTest\PowerServiceLibTest.csproj -- 2015-04-02
```

Run with a custom date and time:

```powershell
dotnet run --project .\PowerServiceLibTest\PowerServiceLibTest.csproj -- 2015-04-02 13:30
```

The date must use `yyyy-MM-dd`. The time must use 24-hour `hh:mm` format.
Invalid values terminate the application with an explanatory error.
