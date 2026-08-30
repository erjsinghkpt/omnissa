# Distributed Systems 101

## Page 1: Why Distribution Is Hard

Processes fail independently, networks delay or drop messages, clocks differ, and state can be stale. A successful local action does not prove that every downstream component succeeded.

## Page 2: Requirements

Start with entities, operations, scale, latency, durability, consistency, availability, and recovery requirements. Distinguish hard correctness requirements from acceptable eventual behavior.

## Page 3: Timeouts

Every remote call needs a deadline. Without one, resources remain occupied during an outage. Propagate a request deadline and leave budget for response handling and retries.

## Page 4: Retries

Retry only transient failures and only bounded times. Use exponential backoff and jitter. Retrying a non-idempotent operation can duplicate side effects.

## Page 5: Idempotency

An idempotent command produces the same business result when repeated. Store an idempotency key and result, or use a state transition that safely recognizes duplicates.

## Page 6: Consistency

Strong consistency simplifies reads but costs latency and availability. Eventual consistency scales well but requires versions, reconciliation, and user-visible stale-state handling.

## Page 7: Messaging Failure

A consumer can crash after changing data but before acknowledging a message. At-least-once delivery therefore requires idempotent consumers and durable processing state.

## Page 8: Scale and Fairness

Partition by a stable entity key, isolate noisy tenants, apply backpressure, and measure queue lag. Capacity planning must include bursts, retries, and dependency limits.

## Page 9: Recovery

Use dead letters, replay tools, reconciliation jobs, and runbooks. Recovery is part of design, not an emergency invention.

## Page 10: Capstone

Design a device remediation workflow for one million devices. Document data flow, partitioning, delivery guarantees, duplicate handling, offline behavior, and regional failure.

**Ready when:** you can describe what happens after every component fails at each step of a workflow.
