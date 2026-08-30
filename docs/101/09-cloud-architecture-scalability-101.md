# Cloud Architecture and Scalability 101

## Page 1: Start With Scale

State devices, tenants, events per second, peak bursts, latency targets, availability, retention, regions, and budget before selecting components.

## Page 2: Stateless Services

Keep request services horizontally scalable. Store durable state in appropriate data systems and use external coordination deliberately.

## Page 3: Asynchronous Work

Queues and workers absorb bursts and isolate slow dependencies. Add bounded concurrency, backpressure, retries, and dead-letter handling.

## Page 4: Partitioning

Partition by a stable key such as device or tenant when ordering and locality matter. Plan for hot keys, resharding, and tenant fairness.

## Page 5: Multi-Region

Define data locality, failover, replication, conflict handling, and degraded behavior. Multi-region is a consistency and operations decision, not only a deployment setting.

## Page 6: Storage Choices

Use relational databases for transactional truth, caches for speed, search for retrieval, and object storage for large immutable data. Document ownership and recovery.

## Page 7: Delivery

Use infrastructure as code, immutable artifacts, feature flags, canaries, health gates, and rollback. Separate deployment from activation when risk is high.

## Page 8: SLOs and Capacity

Set service-level objectives for availability and latency. Track error budgets, saturation, queue lag, cost per device, and capacity headroom.

## Page 9: Failure Planning

Model dependency outage, regional loss, data corruption, backlog growth, credential failure, and bad deployment. Recovery time and data loss targets must be explicit.

## Page 10: Capstone

Design a UEM control plane for one million devices and defend its partitioning, queue model, data stores, regional strategy, SLOs, and cost.

**Ready when:** you can explain not just how the system scales, but where it fails and how operators recover it.
