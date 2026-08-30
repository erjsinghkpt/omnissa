# PostgreSQL and OpenSearch

## PostgreSQL

Learn schema design, joins, composite indexes, transactions, isolation levels, locks, query plans, pagination, migrations, connection pools, and partitioning.

For every query ask which rows are read, which index is used, how it behaves at ten times the data, and what happens under concurrent updates.

## OpenSearch

Learn mappings, analyzers, inverted indexes, shards, replicas, refresh behavior, bulk ingestion, aliases, retention, and query cost.

Use OpenSearch for search and analytics, not as an accidental replacement for transactional state.

## Data Ownership

Document the system of record, update owner, consistency expectation, retention period, privacy classification, and rebuild method for every important field.

## Practice

Build a transactional device store in PostgreSQL and a rebuildable OpenSearch read model, then measure query latency and ingestion behavior.
