# Distributed Systems

## 80/20 Skills

- Partial failure, latency, throughput, consistency, availability, and durability.
- Timeouts, bounded retries, exponential backoff, jitter, circuit breakers, and load shedding.
- At-least-once delivery, idempotency keys, deduplication, and safe replay.
- Eventual consistency, stale reads, ordering, partitioning, and reconciliation.
- Backpressure, rate limiting, tenant fairness, and resource isolation.
- Sagas, compensating actions, leases, locks, and workflow state machines.

## Reliable Command Pattern

Persist a unique command ID, publish work, tolerate duplicates, record acknowledgement or failure, retry within bounds, and reconcile actual state with desired state.

## Interview Questions

What if the database commit succeeds but publishing fails? What if a consumer crashes after processing but before acknowledgement? How do you prevent a retry storm?

## Role Outcome

You should reason about failure as a normal operating condition and design systems that recover without corrupting state.
