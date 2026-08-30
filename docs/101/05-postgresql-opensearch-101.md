# PostgreSQL and OpenSearch 101

## Page 1: Data Responsibilities

Transactional databases protect business state. Search indexes optimize retrieval and analytics. Define the system of record before creating a second representation.

## Page 2: Relational Modeling

Model entities, relationships, identifiers, constraints, and lifecycle states. Normalize correctness-critical data; denormalize only for measured access patterns.

## Page 3: Queries and Indexes

Indexes accelerate reads but slow writes and consume storage. Use `EXPLAIN`, selectivity, composite-index order, and realistic data volumes to validate decisions.

## Page 4: Transactions

Transactions group changes into atomic work. Isolation levels trade concurrency for visibility guarantees. Understand locks, deadlocks, retries, and transaction duration.

## Page 5: PostgreSQL Operations

Manage migrations, connection pools, backups, replication, vacuum behavior, slow queries, and capacity. A schema change needs rollout and rollback thinking.

## Page 6: OpenSearch Basics

Documents are indexed according to mappings and analyzers. Shards distribute data; replicas improve availability and search capacity. Refresh behavior affects visibility latency.

## Page 7: Read Models

Publish changes to build a search projection. Make ingestion repeatable and rebuildable. Handle missing, duplicate, and out-of-order events.

## Page 8: Query and Cost

Control result size, pagination, aggregations, bulk writes, retention, and shard count. Search convenience can become a major infrastructure cost.

## Page 9: Privacy and Recovery

Classify fields, restrict access, define retention, and test deletion. Document how to rebuild an index after corruption or mapping changes.

## Page 10: Capstone

Store devices transactionally in PostgreSQL and project searchable inventory into OpenSearch. Measure query latency, ingestion delay, rebuild time, and failure recovery.

**Ready when:** you can explain data ownership, query behavior, consistency, indexing, and recovery for every stored field.
