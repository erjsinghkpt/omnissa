# Practical Projects 101

## Page 1: Project Method

Each project should have a user problem, constraints, design note, implementation, tests, measurements, runbook, and retrospective.

## Page 2: Command Service

Build a .NET API that stores device commands in PostgreSQL, publishes work, processes it with a worker, and records acknowledgement.

## Page 3: Idempotency

Add command IDs and deduplication. Prove that duplicate delivery does not duplicate the side effect.

## Page 4: Retry and Dead Letter

Add bounded retries, backoff, jitter, dead letters, and operator replay. Test transient and permanent failures separately.

## Page 5: State Reconciliation

Model desired policy, reported state, versions, check-ins, offline devices, and reconciliation jobs.

## Page 6: Search Projection

Publish state changes into OpenSearch. Rebuild the projection from durable events and measure rebuild time.

## Page 7: Security

Add authentication concepts, tenant isolation, authorization, audit records, secret handling, and privacy classification.

## Page 8: Operations

Add logs, metrics, traces, dashboards, SLOs, alerts, load tests, failure injection, and a recovery runbook.

## Page 9: Scale Design

Write a design for one thousand, one hundred thousand, and one million devices. State bottlenecks, partitions, costs, and recovery.

## Page 10: Presentation

Present the system as a Staff Engineer: customer outcome, architecture, tradeoffs, failure modes, evidence, rollout, and next steps.

**Ready when:** the project is explainable, testable, measurable, deployable, and recoverable.
