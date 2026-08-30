# Kafka, RabbitMQ, and Redis 101

## Page 1: Choose by Semantics

Choose infrastructure from delivery, ordering, replay, routing, latency, durability, and operating constraints. Do not choose only from team familiarity.

## Page 2: Kafka Basics

Kafka stores ordered records in partitioned topics. Consumers track offsets. Consumer groups divide partitions among workers. Retention makes replay possible.

## Page 3: Kafka Design

Keys determine partition placement. Ordering is normally per partition. Watch consumer lag, rebalances, retention, poison messages, and schema compatibility.

## Page 4: RabbitMQ Basics

RabbitMQ routes messages through exchanges to queues. Acknowledgements, prefetch, redelivery, and dead-letter exchanges control work distribution and recovery.

## Page 5: RabbitMQ Design

Use explicit routing keys and queue ownership. Tune prefetch to balance fairness and throughput. Decide what happens to rejected and repeatedly failing messages.

## Page 6: Redis Basics

Redis supports fast key-value operations, TTLs, atomic commands, streams, and coordination patterns. Network, memory, eviction, persistence, and failover affect correctness.

## Page 7: Caching

A cache improves latency but introduces staleness and invalidation. Define freshness, miss behavior, stampede protection, and what happens when Redis is unavailable.

## Page 8: Idempotency and Locks

Use atomic operations for deduplication. Distributed locks need ownership, expiry, and safe release; a lock is not a substitute for transactional correctness.

## Page 9: Operations

Monitor throughput, lag, queue depth, redeliveries, memory, evictions, connection errors, and dead letters. Test restart, replay, duplicate, and dependency outage behavior.

## Page 10: Capstone

Implement the same device command flow with a broker, Redis idempotency keys, retries, dead letters, and metrics. Explain why you selected each technology.

**Ready when:** you can defend Kafka versus RabbitMQ and Redis usage using explicit system requirements.
