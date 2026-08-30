# Cloud Architecture and Scalability

## 80/20 Skills

- Stateless services, load balancing, service discovery, configuration, and secrets.
- Horizontal scaling, partitioning, queues, workers, and tenant fairness.
- Multi-region availability, data locality, and dependency isolation.
- Relational storage, caches, search, object storage, and their correct responsibilities.
- Infrastructure as code, immutable deployment, feature flags, canaries, rollback, and health gates.
- SLOs, error budgets, capacity planning, and cost awareness.

## UEM Scale Model

A fleet platform is not a loop over devices. It must handle bursty policy changes, offline devices, duplicate delivery, rate limits, regional failure, and eventual consistency.

## Practice

Design the agent control plane for one thousand, one hundred thousand, and one million devices. State the bottleneck, partition key, recovery plan, and cost risk at each scale.

## Role Outcome

You should make scale assumptions explicit and connect architecture decisions to reliability, customer value, and operating cost.
