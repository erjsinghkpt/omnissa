# Testing and Reliability

## Test Layers

- Unit tests for fast rules and transformations
- Integration tests for real database, broker, cache, and serialization boundaries
- Contract tests for producer and consumer compatibility
- End-to-end tests for critical customer workflows
- Load tests for throughput, latency, and resource behavior
- Failure tests for timeouts, duplicates, unavailable dependencies, restart, and replay

## Reliability Behaviors To Prove

- Duplicate commands do not duplicate side effects.
- Timeouts release resources and report useful state.
- Older clients work with newer services.
- Dependency failure does not create unbounded retries.
- Tenant boundaries cannot be crossed.
- Restart resumes work safely.
- Migrations can roll forward and recover safely.

## Practice

Build a test matrix for enrollment or remediation, including normal, duplicate, delayed, rejected, cancelled, retried, and failed outcomes.

## Role Outcome

You should test observable behavior and failure recovery, not only whether mocks were called.
