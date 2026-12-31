# ADR-001: Trading Date and Extract Timestamp

## Status

Accepted for the initial implementation.

## Context

The challenge requires retrieving power trades for a trading date, while
the CSV filename uses the timestamp of the extract. These are distinct
concepts.

The challenge does not explicitly confirm how the trading date is chosen.

## Decision

The application uses `NextLondonCalendarDayProvider`:

```text
TradingDate = London calendar date at extract UTC time + 1 calendar day
```

The provider uses `Europe/London` or `GMT Standard Time` to convert UTC
to London local time. It then adds one calendar day.

## Consequences

- The report date is always the next London calendar day in the initial
  implementation.
- The extract timestamp remains separate and is used for the CSV filename.
- An operator or future replay implementation can replace
  `IReportDateProvider` without changing the aggregator or CSV writer.
- This assumption must be confirmed by the business owner before production
  deployment.
