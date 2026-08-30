# Staff Engineer 80 Percent Learning Guide

This guide is a post-offer preparation playbook for the Omnissa Workspace ONE UEM Platform Staff/Engineering role. It targets the highest-value 80 percent: building scalable C#/.NET services, reasoning about distributed systems, operating production software, and leading technical decisions.

Congratulations on the offer. The goal is not to memorize every product detail before joining. Build strong engineering fundamentals, learn the UEM domain in context, and arrive ready to ask precise questions and contribute safely.

## How to Use This Guide

### Before Joining

- Complete the C#/.NET, ASP.NET Core, distributed-systems, SQL, messaging, and observability sections.
- Build at least one end-to-end project from the practical project sequence.
- Practice explaining tradeoffs using the interview preparation checklist.
- Review the 30-90-180 day plan and prepare questions about team ownership, architecture, and success measures.

### During the First Six Months

- Use the first 30 days to learn the product, architecture, and operational reality.
- Use the first 3 months to own a service or workflow and improve it with evidence.
- Use the first 6 months to lead a measurable cross-team improvement.
- Keep this document as a living checklist and replace assumptions with knowledge from the actual platform.

## The Role in One Sentence

A Staff Engineer turns ambiguous customer and platform problems into reliable, secure, scalable systems, then helps several teams deliver and operate those systems successfully.

## Priority Order

Learn these in order:

1. C# and modern .NET service engineering
2. Distributed systems and event-driven architecture
3. Data systems and messaging infrastructure
4. Production debugging and observability
5. Security, identity, and multi-tenancy
6. Cloud architecture and delivery
7. Testing and reliability engineering
8. Staff-level design and technical leadership
9. Workspace ONE UEM and endpoint-management domain knowledge
10. Angular and web fundamentals sufficient for collaboration

## 1. C# and .NET: Required Working Depth

### Know

- Classes, interfaces, records, generics, delegates, events, and pattern matching
- Encapsulation, composition, dependency inversion, and SOLID tradeoffs
- Nullable reference types and API contracts
- `async`/`await`, `Task`, `ValueTask`, cancellation, timeouts, and exception flow
- Thread safety, locks, concurrent collections, channels, and immutable state
- Dependency injection lifetimes: singleton, scoped, and transient
- Configuration, options, logging, health checks, hosted services, and graceful shutdown
- ASP.NET Core routing, middleware, authentication, authorization, model binding, and validation
- Performance basics: allocations, pooling, serialization, connection reuse, and backpressure
- Versioning, compatibility, package management, and deployment behavior

### Be Able To Explain

- Why async I/O does not automatically make CPU-heavy work faster
- How a deadlock, thread-pool starvation, race condition, or unbounded queue occurs
- When to use a background worker, channel, queue, or scheduled job
- How cancellation propagates through an HTTP request and downstream operation
- How to design an API that remains compatible with older clients
- Why a singleton depending on a scoped service is a lifetime bug

### Practice

Build an ASP.NET Core service with:

- A versioned API
- PostgreSQL persistence
- Redis caching
- A background worker
- Structured logs and health checks
- Cancellation and timeout handling
- Unit and integration tests

## 2. Distributed Systems: The Core Mental Model

A distributed system is a collection of independent components that communicate over unreliable networks and can fail independently.

### Know

- Availability, latency, throughput, consistency, and durability
- Partial failure, retries, timeouts, and failure detection
- At-most-once, at-least-once, and effectively-once processing
- Idempotency keys and deduplication
- Eventual consistency and stale reads
- Ordering, partitioning, consumer groups, and replay
- Backpressure, rate limiting, load shedding, and circuit breakers
- Leader election, leases, locks, and split-brain risks
- Schema evolution and backward-compatible events
- Sagas, compensating actions, and workflow state machines

### The Reliable Command Pattern

For a device command:

1. Create a unique command ID.
2. Persist the command state before publishing work.
3. Publish the command with an idempotency key.
4. Allow the device or worker to receive duplicates safely.
5. Record acknowledgement, failure, timeout, or expiration.
6. Retry only according to a bounded policy.
7. Reconcile actual device state with desired state.

Never assume that a network response proves the business operation happened exactly once.

### Interview-Level Questions

- What happens if the database commit succeeds but message publishing fails?
- What happens if a consumer processes a message and crashes before acknowledgement?
- How do you prevent a retry storm during a dependency outage?
- How would you scale one tenant without allowing it to starve others?
- How do you rebuild state after losing a derived read model?
- Which operations are safe to retry, and which require a compensating action?

## 3. Event-Driven Architecture

### Kafka

Know topics, partitions, keys, consumer groups, offsets, retention, replay, rebalancing, lag, and delivery semantics.

Use a stable key when ordering for one entity matters. Accept that ordering is generally per partition, not globally.

### RabbitMQ

Know exchanges, queues, bindings, routing keys, acknowledgements, prefetch, dead-letter exchanges, and redelivery.

Use it for work distribution and routing patterns where queue semantics are more important than a long replayable event log.

### Redis

Know caching, TTLs, invalidation, atomic operations, distributed locks, streams, pub/sub limitations, and failure behavior.

Do not treat a cache as the source of truth unless the design explicitly accepts cache loss.

### Event Design Checklist

Every event should define:

- Event ID and correlation ID
- Event type and schema version
- Entity ID and tenant ID
- Producer timestamp and causation ID
- Required data and privacy classification
- Retry and replay behavior
- Consumer compatibility rules

## 4. SQL, PostgreSQL, and OpenSearch

### PostgreSQL

Learn joins, indexes, composite indexes, transactions, isolation levels, locks, query plans, pagination, migrations, connection pools, and partitioning.

Ask for every query:

- Which rows are read?
- Which index is used?
- How does it behave at ten times the current data volume?
- What happens under concurrent updates?
- Can the operation be retried safely?

### OpenSearch

Learn mappings, inverted indexes, analyzers, shards, replicas, refresh behavior, bulk ingestion, aliases, retention, and query cost.

Use OpenSearch for search and analytics workloads, not as an accidental replacement for transactional state.

### Data Ownership

For every important field, document:

- System of record
- Update owner
- Consistency expectation
- Retention period
- Privacy classification
- Rebuild or recovery method

## 5. Debugging and Observability

A Staff Engineer should debug from evidence, not intuition.

### The Investigation Sequence

1. Define the user-visible symptom and exact time window.
2. Identify scope: one user, tenant, region, service, or fleet.
3. Follow the correlation ID across logs, events, traces, and database records.
4. Compare successful and failed requests.
5. Check dependency health, queue lag, retries, resource saturation, and recent changes.
6. Form one falsifiable hypothesis.
7. Run the smallest diagnostic that can disprove it.
8. Apply a controlled fix and verify recovery.
9. Record root cause, contributing factors, and prevention.

### Observability Must Include

- Structured logs with stable event names
- Correlation and causation IDs
- Request count, error rate, latency, and saturation
- Queue depth, consumer lag, retry count, and dead letters
- Database latency, connection usage, locks, and slow queries
- Dependency success rate and timeout rate
- Deployment version and configuration revision
- Business metrics such as enrolled, compliant, offline, and remediated devices

Logs explain individual events. Metrics show patterns. Traces explain cross-service latency.

## 6. Security, Identity, and Compliance

### Know

- Authentication proves who a caller is; authorization decides what they can do.
- User identity, device identity, service identity, and tenant identity are different.
- Least privilege, defense in depth, secure defaults, and fail-closed behavior
- OAuth2, OpenID Connect, JWT validation, certificates, SSO, MFA, Kerberos, and service accounts
- Secrets management, key rotation, encryption in transit and at rest
- Tenant isolation and object-level authorization
- Audit trails, data minimization, retention, deletion, and privacy
- Threat modeling and abuse cases

### Endpoint Context

An endpoint agent may run with high privilege, but it must not trust every local request. The local IPC boundary needs authentication, authorization, input validation, replay protection where applicable, and audit logging.

### Security Review Questions

- Can a user access another tenant's device?
- Can a command be replayed or duplicated?
- What happens if the token is expired or the identity provider is unavailable?
- Does an error disclose secrets or sensitive inventory?
- Can a compromised agent impersonate a healthy device?
- Can an operator prove who changed a policy and which devices received it?

## 7. Cloud and Large-Scale Architecture

### Know

- Stateless services behind load balancers
- API gateways, service discovery, configuration, and secrets
- Horizontal scaling and partitioning strategy
- Multi-region availability and data locality
- Queues and workers for asynchronous work
- Object storage, relational storage, cache, and search responsibilities
- Infrastructure as code and immutable deployments
- Feature flags, canaries, rollback, and migration safety
- SLOs, error budgets, and capacity planning

### UEM Scale Model

At fleet scale, the platform is not simply a loop over devices. It is a control plane:

Desired policy -> target selection -> command generation -> queue -> workers -> device check-in -> acknowledgement -> state reconciliation

Design for offline endpoints, duplicate delivery, bursty policy changes, tenant fairness, rate limits, and partial regional failures.

## 8. Testing and Reliability

### Test Pyramid

- Unit tests: fast rules and transformations
- Integration tests: real database, broker, cache, and serialization boundaries
- Contract tests: producer and consumer compatibility
- End-to-end tests: critical customer workflows
- Load tests: throughput, latency, and resource behavior
- Failure tests: timeouts, duplicates, unavailable dependencies, restart, and replay

### What Good Tests Prove

- A duplicate command does not create a duplicate side effect.
- A timeout releases resources and reports a useful state.
- An old client can communicate with a new service.
- A failed dependency does not cause unbounded retries.
- A tenant cannot read another tenant's data.
- A service restart resumes work safely.
- A migration can roll forward and recover safely.

Avoid tests that only verify mocks were called. Prefer tests that prove observable behavior at the correct boundary.

## 9. Angular and Front-End Collaboration

You do not need to be the primary UI specialist, but you should understand:

- Components, services, routing, forms, observables, and HTTP clients
- Authentication guards and error handling
- API contracts, pagination, filtering, and optimistic updates
- Browser security basics and sensitive-data handling
- How frontend performance depends on API shape and query design

Be able to review an API from the user's perspective: loading states, partial failure, retries, stale data, and actionable errors.

## 10. Staff Engineer Behaviors

### Design

Write the problem, constraints, current state, options, decision, risks, rollout, observability, and rollback. Make tradeoffs explicit.

### Ownership

Do not stop at merged code. Follow the feature through deployment, telemetry, support, incident response, and maintenance.

### Influence

Create alignment through clear documents, thoughtful reviews, prototypes, and evidence. Escalate disagreements with alternatives and measurable consequences.

### Technical Judgment

Know when to simplify, when to standardize, and when a local exception is justified. Avoid architecture built only from fashionable components.

### Communication

Explain the same design at three levels:

- Executive: customer value, risk, and investment
- Engineering: interfaces, tradeoffs, and failure modes
- Operations: alerts, runbooks, rollout, and recovery

## Practical Project Sequence

### Project 1: Reliable Device Command Service

Build a .NET API that accepts a device command, stores it in PostgreSQL, publishes it to a broker, consumes it with a worker, and records acknowledgement. Add idempotency, retries, dead letters, structured logs, and integration tests.

### Project 2: Device State Reconciliation

Model desired policy, reported device state, version numbers, check-ins, offline devices, and reconciliation. Simulate duplicate messages and out-of-order events.

### Project 3: Production Readiness

Add OpenTelemetry-style traces, dashboards, SLOs, load tests, failure injection, deployment versioning, rollback, and an operator runbook.

### Project 4: Staff-Level Design Review

Write a design for scaling the system from one thousand to one million devices. Include partitioning, tenant fairness, queue capacity, database strategy, regional failure, privacy, rollout, and cost.

## Eight-Week Intensive Plan

### Weeks 1-2: C#/.NET

Build the API and worker. Practice cancellation, DI, validation, error handling, logging, and integration testing.

### Weeks 3-4: Distributed Systems

Add a broker, idempotency, retries, deduplication, ordering, dead letters, and reconciliation.

### Week 5: Data and Search

Add PostgreSQL query tuning, migrations, Redis caching, and an OpenSearch read model.

### Week 6: Security and Cloud

Add authentication concepts, tenant isolation, secret handling, health checks, deployment configuration, and failure boundaries.

### Week 7: Observability and Performance

Measure latency, throughput, queue lag, database load, retries, and resource usage. Run load and failure tests.

### Week 8: Staff-Level Delivery

Write the architecture document, present tradeoffs, create a rollout plan, improve the runbook, and explain the design in an interview.

## Interview Preparation Checklist

Be ready to answer with concrete examples for:

- Designing a multi-tenant device-management platform
- Scaling an event-driven workflow
- Handling duplicate and out-of-order messages
- Choosing Kafka versus RabbitMQ
- Using Redis without creating correctness problems
- Diagnosing high latency or growing queue lag
- Designing a PostgreSQL schema and indexes
- Securing a privileged endpoint agent
- Designing retries and circuit breakers
- Testing distributed failure modes
- Migrating a live system without downtime
- Leading a cross-team architecture decision
- Recovering from a production incident
- Reducing operational cost without reducing reliability

Use this answer structure:

1. Clarify requirements and scale.
2. State assumptions.
3. Draw the major components and data flow.
4. Define data ownership and contracts.
5. Explain failure modes and recovery.
6. Cover security and tenant isolation.
7. Cover observability and testing.
8. Explain rollout, rollback, and tradeoffs.

## Definition of Readiness

You are close to the required 80 percent when you can independently:

- Build and test a production-style .NET service.
- Trace a request across API, database, broker, worker, and device state.
- Explain and implement idempotency, retries, timeouts, and reconciliation.
- Diagnose an incident using logs, metrics, traces, and dependency evidence.
- Design for tenant isolation, security, compatibility, and operational recovery.
- Estimate capacity and identify the likely bottleneck before production.
- Lead a design review and make a decision understandable to multiple teams.
- Connect technical work to device-management and customer outcomes.

The remaining 20 percent comes from Omnissa-specific systems, internal architecture, product details, and experience with the team's real production constraints. The fastest way to learn that part is to combine this guide with code ownership, incident reviews, design participation, and direct customer impact.
