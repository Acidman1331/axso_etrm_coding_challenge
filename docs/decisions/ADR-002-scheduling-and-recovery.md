# ADR-002: Scheduling and Recovery

## Status

Accepted for the local worker implementation.

## Context

The challenge requires an extract at startup and recurring extracts.
Completing a report before scheduling the next run would introduce drift.

The process must also avoid silently losing scheduled work when it is
stopped or restarted.

## Decision

- The worker executes one report immediately at startup.
- Subsequent occurrences use fixed cadence from the UTC startup anchor.
- Schedule occurrences are stored in a local JSON ledger with an atomic
  temporary-file replacement.
- Pending and started occurrences are recovered on startup.
- Elapsed recurring occurrences are recreated from the last persisted
  schedule timestamp.
- A configured backlog limit stops recovery instead of creating an
  unbounded number of reports.
- Processing remains sequential.
- Scheduling guarantees at-least-once behavior, not exactly-once behavior.

## Consequences

- Processing time does not change the fixed cadence.
- A failure remains visible in the ledger and later occurrences continue.
- The JSON ledger is suitable for a strictly single-process deployment.
- Multiple active worker replicas would require a shared coordination
  mechanism and are not guaranteed by this implementation.
