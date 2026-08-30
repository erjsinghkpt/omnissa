# Testing and Reliability 101

## Page 1: Testing Purpose

Tests protect behavior, compatibility, and recovery. A test is valuable when it catches a realistic defect at the correct boundary.

## Page 2: Unit Tests

Test pure rules, transformations, validation, authorization decisions, and state transitions quickly and deterministically.

## Page 3: Integration Tests

Use real database, broker, cache, serialization, and hosting boundaries when mocks would hide integration defects.

## Page 4: Contract Tests

Verify producers and consumers agree on schemas, required fields, versions, status values, and compatibility rules.

## Page 5: End-to-End Tests

Cover critical enrollment, inventory, compliance, remediation, and acknowledgement workflows. Keep the set focused on customer value.

## Page 6: Load Tests

Measure throughput, latency percentiles, queue lag, CPU, memory, database connections, and broker behavior at realistic volume and burst patterns.

## Page 7: Failure Tests

Test timeout, cancellation, duplicate, delayed, out-of-order, unavailable dependency, restart, poison message, and partial-commit scenarios.

## Page 8: Reliability Patterns

Use health checks, graceful shutdown, bounded retries, circuit breakers, idempotency, dead letters, reconciliation, and safe rollback.

## Page 9: Test Quality

Avoid tests that only verify mock calls. Prefer observable outcomes. Remove flaky timing assumptions and ensure failures provide diagnostic context.

## Page 10: Capstone

Create a test matrix for a device command service and demonstrate safe behavior through duplicate delivery, broker outage, restart, migration, and rollback.

**Ready when:** you can prove both the happy path and the system's behavior when dependencies fail.
