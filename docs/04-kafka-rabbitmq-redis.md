# Kafka, RabbitMQ, and Redis

## Kafka

Learn topics, partitions, keys, consumer groups, offsets, retention, rebalancing, lag, replay, and delivery semantics. Use stable keys when per-entity ordering matters.

## RabbitMQ

Learn exchanges, queues, bindings, routing keys, acknowledgements, prefetch, redelivery, and dead-letter exchanges. Use it for routed work distribution and queue-oriented workflows.

## Redis

Learn caching, TTLs, invalidation, atomic operations, distributed locks, streams, pub/sub limits, and failure behavior. Do not make a cache the source of truth accidentally.

## Event Checklist

Every message needs an ID, correlation ID, entity ID, tenant ID, schema version, timestamp, causation ID, privacy classification, and replay policy.

## Practice

Implement the same device-command workflow using a durable broker, Redis idempotency state, bounded retries, dead letters, and measurable consumer lag.

## Role Outcome

You should choose messaging technology based on delivery, ordering, replay, routing, and operational requirements rather than familiarity.
