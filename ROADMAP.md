# Omnissa Learning Path Roadmap

A structured path from C# fundamentals to a production-minded Unified Endpoint Management (UEM) platform. Each module should produce working code, tests, documentation, and operational notes. The sequence is intentional: later modules assume the foundations established earlier.

## How to Use This Roadmap

For every module:

1. Read the concepts and official documentation.
2. Implement the suggested exercises in the matching numbered folder.
3. Add unit tests and at least one integration or end-to-end check where applicable.
4. Record key decisions, commands, diagrams, and lessons learned in that folder.
5. Do not move on until the exit criteria are met.

Recommended weekly rhythm:

- **Learn:** Read, watch, or experiment with the core concepts.
- **Build:** Implement a small feature without copying a complete solution.
- **Break:** Add invalid input, latency, failures, cancellation, and concurrency tests.
- **Explain:** Write a short README and diagram for what you built.
- **Review:** Refactor for naming, testability, observability, and security.

## Target Outcome

By the end of the path, build and operate a small but credible UEM platform that can:

- Register users, organizations, devices, and device groups.
- Authenticate administrators and devices securely.
- Track device inventory, health, compliance, and last-seen state.
- Apply configuration profiles and compliance policies.
- Queue commands and process device acknowledgements reliably.
- Ingest device events and publish domain events.
- Search device and audit data.
- Scale API, workers, and storage independently.
- Run locally with Docker and deploy to Kubernetes.
- Expose logs, metrics, traces, health checks, and operational dashboards.
- Handle retries, idempotency, partial failure, authorization, and data protection.

## Dependency Flow

```text
01 C#
  -> 02 Advanced C#
  -> 03 Async and Concurrency
  -> 04 ASP.NET Core
  -> 05 PostgreSQL + 06 Redis
  -> 07 Kafka + 08 RabbitMQ
  -> 09 OpenSearch
  -> 10 Microservices
  -> 11 Docker
  -> 12 Kubernetes
  -> 13 Observability
  -> 14 Distributed Systems
  -> 15 UEM Project
```

# Phase 1: Language and Runtime Foundations

## 01-CSharp - C# Fundamentals

### Goal

Become comfortable writing clear, tested C# programs and understanding the .NET execution model.

### Topics

- .NET SDK, projects, solutions, build, restore, run, and publish.
- Top-level statements, namespaces, classes, structs, records, and enums.
- Variables, value types, reference types, nullability, and conversions.
- Control flow, pattern matching, expressions, and switch expressions.
- Methods, parameters, optional values, tuples, and local functions.
- Collections: arrays, lists, dictionaries, sets, stacks, and queues.
- Strings, interpolation, formatting, regular expressions, and culture.
- Exceptions, validation, and resource cleanup with `using`.
- Generics, interfaces, inheritance, composition, and access modifiers.
- Delegates, lambdas, events, and basic LINQ.
- Unit testing, debugging, breakpoints, and structured console output.

### Suggested Builds

- A command-line device inventory tracker.
- A CSV import and validation utility for device records.
- A policy evaluator that reports compliant and non-compliant devices.
- A small library with records for `Device`, `User`, `Policy`, and `ComplianceResult`.

### Exit Criteria

- Explain when to use a class, record, struct, enum, or interface.
- Write code that handles null and invalid input deliberately.
- Use LINQ without hiding expensive or unclear operations.
- Add tests for normal, boundary, and invalid cases.
- Build and run the project from a clean checkout using documented commands.

## 02-AdvancedCSharp - Advanced C# and .NET Design

### Goal

Write maintainable application code using the language and runtime features used in production services.

### Topics

- SOLID principles and composition over inheritance.
- Dependency injection and service lifetimes.
- Generics constraints, covariance, contravariance, and reusable abstractions.
- Delegates, events, expression trees, and functional-style pipelines.
- Advanced pattern matching and discriminated-union-like result types.
- Nullable reference types and API contract design.
- Reflection, attributes, source generators, and when to avoid them.
- Memory concepts, allocations, spans, pools, and `IAsyncEnumerable`.
- Serialization with `System.Text.Json`, converters, versioning, and compatibility.
- Configuration options, validation, logging, and environment-specific settings.
- Roslyn analyzers, formatting, code quality, and API documentation.

### Suggested Builds

- A reusable policy engine with pluggable rules.
- A typed `Result<T>` or error model used across the exercises.
- A JSON versioning example that can read old and new device payloads.
- A benchmark comparing straightforward code with an optimized implementation.

### Exit Criteria

- Design a small library with stable public contracts.
- Explain service lifetime choices and identify captive dependencies.
- Measure allocations or execution time before optimizing.
- Use cancellation, nullability, and serialization settings consistently.
- Keep abstractions justified by a real testing or composition need.

## 03-AsyncConcurrency - Asynchronous Programming and Concurrency

### Goal

Build responsive and reliable code that performs multiple I/O operations without blocking threads or corrupting shared state.

### Topics

- `Task`, `ValueTask`, async/await, continuations, and synchronization context.
- Cancellation tokens, timeouts, deadlines, and cooperative cancellation.
- Exception propagation and aggregation in asynchronous workflows.
- Sequential, parallel, and bounded-concurrency execution.
- Channels, producer-consumer pipelines, semaphores, locks, and atomics.
- Race conditions, deadlocks, starvation, and thread-pool behavior.
- Rate limiting, backpressure, batching, and graceful shutdown.
- Retry policies, jitter, transient failures, and idempotent operations.
- `IAsyncEnumerable` for streaming device events.
- Testing asynchronous and concurrent code deterministically.

### Suggested Builds

- A bounded device-health polling worker.
- A command dispatcher with timeout, cancellation, retry, and dead-letter behavior.
- A concurrent enrollment simulator that safely updates shared state.
- A benchmark showing the effect of unbounded versus bounded concurrency.

### Exit Criteria

- Never block on asynchronous work with `.Result` or `.Wait()` in application code.
- Demonstrate safe cancellation and shutdown.
- Explain why a chosen concurrency limit exists.
- Test duplicate delivery, timeout, cancellation, and partial failure.
- Show that shared state remains correct under load.

# Phase 2: Service and Data Foundations

## 04-AspNetCore - ASP.NET Core Web APIs

### Goal

Create secure, testable, documented HTTP APIs suitable for the UEM domain.

### Topics

- Minimal APIs versus controllers and choosing a consistent style.
- HTTP methods, status codes, headers, content negotiation, and versioning.
- Routing, model binding, validation, and standardized problem details.
- Middleware order, filters, endpoint metadata, and exception handling.
- Dependency injection, configuration, options, and hosted services.
- Authentication, authorization policies, roles, claims, and API keys.
- OpenAPI/Swagger, health checks, rate limiting, and CORS.
- Logging, correlation IDs, request limits, and secure error responses.
- Unit, integration, contract, and endpoint tests.
- Clean boundaries between transport, application, domain, and infrastructure code.

### Suggested Build

Create a Device Management API with endpoints for:

- Organizations and administrators.
- Device enrollment and device inventory.
- Device groups and tags.
- Compliance policies and evaluation results.
- Commands and command status.
- Audit events.

### Exit Criteria

- APIs return predictable status codes and problem details.
- All write endpoints validate input and enforce authorization.
- Integration tests run against a real or containerized dependency.
- OpenAPI documentation reflects the actual API behavior.
- Health endpoints distinguish liveness from readiness.

## 05-PostgreSQL - Relational Data with PostgreSQL

### Goal

Model UEM data relationally and access it safely and efficiently.

### Topics

- Relational modeling, normalization, keys, constraints, and migrations.
- PostgreSQL data types, JSONB, arrays, UUIDs, timestamps, and enums.
- SQL querying, joins, aggregation, CTEs, window functions, and transactions.
- Isolation levels, locks, deadlocks, optimistic concurrency, and consistency.
- Index design, query plans, statistics, pagination, and full-text basics.
- Entity Framework Core or a deliberate SQL-first data access approach.
- Connection pooling, prepared statements, parameterization, and N+1 queries.
- Outbox and inbox tables for reliable event publishing and deduplication.
- Backup, restore, retention, migration rollback, and test data management.

### Suggested Build

Persist organizations, users, devices, policies, assignments, commands, and audit records. Add:

- A migration history.
- Unique constraints for enrollment identifiers.
- An outbox table for domain events.
- Queries for device search, compliance summaries, and command history.

### Exit Criteria

- Data integrity is enforced by database constraints, not only application code.
- Transactions cover operations that must commit together.
- Slow queries are analyzed with an execution plan.
- Migrations can be applied to an empty database and an existing database.
- Sensitive fields have an explicit retention and protection decision.

## 06-Redis - Caching and Fast Ephemeral State

### Goal

Use Redis for low-latency workloads without treating the cache as the system of record.

### Topics

- Keys, values, hashes, sets, sorted sets, lists, streams, and expiration.
- Cache-aside, write-through, refresh-ahead, and invalidation strategies.
- TTL selection, stampede prevention, serialization, and namespace design.
- Distributed locks and their limitations.
- Rate limiting, idempotency keys, sessions, and short-lived tokens.
- Pub/sub versus durable messaging.
- Redis transactions, Lua scripts, atomic commands, and failure behavior.
- Memory policies, eviction, persistence, replication, and monitoring.

### Suggested Builds

- Cache device summaries and policy lookups.
- Implement an enrollment rate limiter.
- Add an idempotency-key store for a command submission endpoint.
- Build a short-lived presence record for device last-seen status.

### Exit Criteria

- Every cached value has an owner, key format, TTL, and invalidation plan.
- The application behaves acceptably when Redis is unavailable.
- Redis is not used for data that requires durable recovery unless explicitly configured.
- Cache hit rate, latency, errors, and evictions are measurable.

# Phase 3: Messaging and Search

## 07-Kafka - Event Streaming with Kafka

### Goal

Design durable event streams for high-volume device and platform events.

### Topics

- Topics, partitions, brokers, replication, leaders, and consumer groups.
- Keys, partition ordering, offsets, rebalancing, and consumer lag.
- At-least-once delivery, duplicate handling, and idempotent consumers.
- Event envelopes, schemas, compatibility, versioning, and serialization.
- Retention, compaction, replay, dead-letter topics, and poison messages.
- Producer acknowledgements, batching, retries, and delivery guarantees.
- Stream processing concepts, correlation, aggregation, and windowing.
- Security: TLS, authentication, authorization, and secret handling.

### Suggested Build

Publish events such as `DeviceEnrolled`, `DeviceSeen`, `ComplianceEvaluated`, `CommandIssued`, and `CommandAcknowledged`. Build a consumer that maintains a searchable device projection.

### Exit Criteria

- Partition keys preserve ordering where the domain requires it.
- Consumers tolerate retries and duplicate events.
- Event schemas are versioned and documented.
- Consumer lag and failed-message handling are operationally visible.
- A replay from a known offset produces a correct projection.

## 08-RabbitMQ - Work Queues and Command Delivery

### Goal

Use a message broker for task-oriented work, commands, and controlled delivery workflows.

### Topics

- Exchanges, queues, bindings, routing keys, and virtual hosts.
- Direct, topic, fanout, and headers exchanges.
- Acknowledgements, prefetch, consumer concurrency, and redelivery.
- Durable queues, persistent messages, publisher confirms, and quorum queues.
- Retry queues, delayed delivery, dead-letter exchanges, and poison messages.
- Request/reply, correlation IDs, and command result handling.
- Backpressure, queue depth, fairness, and graceful consumer shutdown.
- Security, connection recovery, topology declaration, and testing.

### Suggested Build

Implement a command workflow that sends a device command, retries transient delivery failures, moves terminal failures to a dead-letter queue, and records acknowledgements in PostgreSQL.

### Exit Criteria

- Acknowledgement timing cannot lose work during consumer failure.
- Retry policy distinguishes transient and permanent errors.
- Commands are idempotent and have an explicit expiration.
- Queue depth, redelivery, failures, and processing time are measured.
- The team can explain when Kafka is preferable to RabbitMQ and vice versa.

## 09-OpenSearch - Search and Analytics

### Goal

Provide fast operational search and useful exploration of device and audit data.

### Topics

- Indexes, shards, replicas, mappings, analyzers, and aliases.
- Keyword versus text fields, dates, numerics, and nested data.
- Query DSL, filters, pagination, sorting, aggregations, and highlighting.
- Index templates, rollover, retention, reindexing, and aliases.
- Bulk ingestion, refresh intervals, failure handling, and backpressure.
- Search consistency, duplicate documents, and projection rebuilds.
- Access control, field protection, and tenant isolation.
- Dashboards for device inventory, compliance, errors, and activity.

### Suggested Build

Index device inventory and audit events. Support search by serial number, user, organization, platform, compliance state, event type, and time range. Add a projection rebuild command from durable source data.

### Exit Criteria

- Mappings are explicit for fields used in filters and aggregations.
- Search remains correct after duplicate or out-of-order events.
- Index lifecycle and retention policies are documented.
- Reindexing can occur without taking the API offline.
- Search data is treated as a projection, not the source of truth.

# Phase 4: Architecture and Operations

## 10-Microservices - Service Boundaries and Integration

### Goal

Decompose the platform only where independent ownership, scaling, or reliability justifies it.

### Topics

- Modular monolith versus microservices and decomposition signals.
- Bounded contexts, domain ownership, and service contracts.
- Synchronous APIs versus asynchronous events.
- Data ownership, integration events, sagas, and process managers.
- API gateway, service discovery, configuration, and secrets.
- Contract testing, consumer-driven contracts, and compatibility.
- Distributed transactions, outbox/inbox patterns, and idempotency.
- Resilience: timeouts, retries, circuit breakers, bulkheads, and fallbacks.
- Deployment independence, versioning, and team ownership.

### Suggested Build

Split the UEM platform into a small number of clear services, for example:

- **Identity and Tenant Service:** administrators, organizations, and authorization data.
- **Device Service:** enrollment, inventory, groups, and device state.
- **Policy Service:** profiles, assignments, and compliance evaluation.
- **Command Service:** command lifecycle and delivery orchestration.
- **Event Projection Service:** search and reporting projections.

Start with a modular monolith if the boundaries are not yet proven, then extract only the parts that benefit from independent deployment.

### Exit Criteria

- Each service owns its data and publishes explicit contracts.
- Cross-service workflows document consistency and failure behavior.
- Contract tests catch incompatible changes.
- Retries and timeouts do not create request storms.
- A local environment can run the required services with one documented command.

## 11-Docker - Containerization

### Goal

Package services and dependencies into reproducible, secure local and CI environments.

### Topics

- Images, layers, registries, containers, networks, volumes, and health checks.
- Multi-stage Dockerfiles and minimal runtime images.
- Non-root users, read-only filesystems, capabilities, and secret handling.
- Docker Compose for API, workers, PostgreSQL, Redis, Kafka, RabbitMQ, and OpenSearch.
- Environment configuration and twelve-factor service behavior.
- Startup ordering versus readiness and dependency health.
- Image scanning, SBOMs, pinning versions, and patching.
- Resource limits, logging drivers, and container lifecycle.
- CI build, test, tag, publish, and provenance workflow.

### Suggested Build

Create a Compose environment that starts the UEM API, background workers, databases, brokers, and search. Add a smoke-test script that enrolls a device, issues a command, and verifies the resulting event and search projection.

### Exit Criteria

- Images build reproducibly from a clean checkout.
- Services run as non-root where practical.
- Secrets are not baked into images or committed to source control.
- Health checks reflect application readiness.
- The Compose environment documents ports, volumes, dependencies, and reset behavior.

## 12-Kubernetes - Deployment and Orchestration

### Goal

Deploy the platform to Kubernetes with controlled configuration, scaling, and recovery.

### Topics

- Pods, Deployments, StatefulSets, Jobs, CronJobs, Services, and Ingress.
- Namespaces, labels, selectors, annotations, and resource ownership.
- ConfigMaps, Secrets, service accounts, RBAC, and network policies.
- Startup, readiness, and liveness probes.
- Requests, limits, quality of service, autoscaling, and disruption budgets.
- Persistent volumes, storage classes, backups, and stateful dependencies.
- Rolling updates, rollback, topology spread, and scheduling.
- Helm or Kustomize, environment overlays, and GitOps concepts.
- Image promotion, admission controls, and workload security.

### Suggested Build

Deploy the API and workers to a local Kubernetes cluster such as kind or k3d. Use manifests or Helm values for development and staging. Keep production-managed data services external unless there is a reason to operate them in-cluster.

### Exit Criteria

- A new environment can be created from versioned deployment configuration.
- Pods become ready only after their dependencies and migrations are safe.
- A rolling deployment does not drop in-flight work.
- Resource requests and limits are based on observed behavior.
- A failed pod, node, or deployment has a documented recovery procedure.

## 13-Observability - Logs, Metrics, Traces, and Alerts

### Goal

Make system behavior explainable during normal operation and failure.

### Topics

- The three pillars: logs, metrics, and distributed traces.
- Structured logs, event names, severity, sensitive-data redaction, and correlation.
- Metrics design: counters, gauges, histograms, cardinality, and service-level indicators.
- OpenTelemetry instrumentation for HTTP, database, queues, Kafka, and background work.
- Trace context propagation across HTTP and messaging.
- Health checks, readiness, dependency checks, and synthetic probes.
- Dashboards, alert thresholds, burn rates, and actionable notifications.
- Profiling, runtime counters, memory pressure, GC, thread pool, and queue lag.
- Incident response, runbooks, post-incident review, and operational ownership.

### Suggested Build

Create dashboards and alerts for:

- API latency, error rate, throughput, and saturation.
- Enrollment success and failure rates.
- Command delivery latency, retries, and dead letters.
- Kafka consumer lag and RabbitMQ queue depth.
- PostgreSQL connections, slow queries, and lock waits.
- Redis hit rate, errors, memory, and evictions.
- OpenSearch indexing failures and search latency.

### Exit Criteria

- One request can be followed across API, database, broker, worker, and projection.
- Alerts describe user impact and include a runbook link.
- Logs avoid secrets, access tokens, and unnecessary personal data.
- Every critical dependency has a useful readiness signal.
- A deliberately injected failure can be diagnosed from telemetry.

# Phase 5: Distributed Reliability and Capstone

## 14-DistributedSystems - Reliability at Scale

### Goal

Reason about correctness when communication is slow, duplicated, reordered, or unavailable.

### Topics

- Partial failure, latency, partitions, and the fallacies of distributed computing.
- Consistency models, availability, quorum concepts, and CAP tradeoffs.
- Exactly-once claims versus practical at-least-once processing.
- Idempotency, deduplication, monotonic state, and replay.
- Leader election, leases, clocks, ordering, and causal relationships.
- Sagas, compensating actions, workflow state, and reconciliation.
- Backpressure, load shedding, priority, admission control, and fairness.
- Multi-tenant isolation, noisy neighbors, quotas, and capacity planning.
- Disaster recovery: RPO, RTO, backup verification, failover, and restore drills.
- Security boundaries, threat modeling, auditability, and data minimization.

### Suggested Exercises

- Draw consistency and failure timelines for enrollment and command delivery.
- Inject duplicate, delayed, reordered, and missing events.
- Implement a reconciliation job that repairs projections from PostgreSQL.
- Perform a database restore and verify the recovered system.
- Load-test the platform while measuring saturation and queue growth.
- Write a threat model covering administrator, device, service, broker, and operator identities.

### Exit Criteria

- Every important workflow states its consistency model.
- Duplicate, delayed, and out-of-order messages have defined behavior.
- Recovery objectives are measurable and tested.
- Capacity assumptions are supported by load-test results.
- Security and failure decisions are documented as architecture records.

## 15-UEM-Project - Unified Endpoint Management Platform

### Goal

Deliver an end-to-end UEM platform that demonstrates the full learning path in one coherent system.

### Core Capabilities

#### Tenant and Identity Management

- Create organizations and administrator accounts.
- Authenticate administrators with short-lived access tokens and refresh handling.
- Enforce tenant isolation and role-based authorization.
- Record security-sensitive actions in an audit trail.

#### Device Lifecycle

- Enroll a device using a one-time or short-lived enrollment credential.
- Store device identity, platform, ownership, version, posture, and last-seen time.
- Support device check-in with authenticated, validated payloads.
- Retire, quarantine, and re-enroll devices safely.

#### Policy and Compliance

- Define configuration profiles and compliance rules.
- Assign policies to organizations, groups, or devices.
- Evaluate compliance on enrollment, check-in, and policy change.
- Explain which rules failed and preserve evaluation history.

#### Command and Event Processing

- Issue commands such as sync, lock, wipe, or refresh policy.
- Deliver commands through a durable queue.
- Apply timeout, retry, idempotency, expiration, and dead-letter handling.
- Accept device acknowledgements and update command state.
- Publish domain events to Kafka and maintain projections.

#### Search and Reporting

- Search devices and audit events by tenant, identity, platform, state, and time.
- Provide compliance summaries and command delivery reports.
- Rebuild search projections from durable source data.
- Export a controlled report without exposing unauthorized tenants.

#### Operations and Delivery

- Run the full stack with Docker Compose for development.
- Deploy stateless services to Kubernetes.
- Instrument HTTP, database, messaging, and background processing.
- Provide dashboards, alerts, health checks, and runbooks.
- Automate build, test, security scan, image publish, and deployment validation.

### Recommended Delivery Milestones

1. **Foundation:** Create the solution structure, coding standards, test projects, local configuration, and architecture decision record.
2. **Enrollment:** Implement tenant-aware device enrollment and inventory persistence.
3. **Policy:** Add policy definitions, assignments, compliance evaluation, and history.
4. **Commands:** Add command submission, queue delivery, device acknowledgement, retries, and dead letters.
5. **Events:** Publish domain events, consume them safely, and build a searchable projection.
6. **Security:** Add authentication, authorization, tenant isolation tests, secret management, and threat-model mitigations.
7. **Operations:** Add containers, Kubernetes deployment, telemetry, dashboards, alerts, and runbooks.
8. **Reliability:** Run failure injection, load, backup/restore, and recovery exercises.
9. **Release:** Produce versioned documentation, API contracts, deployment notes, and a demonstration script.

### Required Quality Gates

- Unit tests cover domain rules and validation.
- Integration tests cover PostgreSQL, Redis, Kafka, RabbitMQ, and OpenSearch boundaries.
- Contract tests cover service and event compatibility.
- End-to-end tests cover enrollment, check-in, compliance, command delivery, acknowledgement, and search.
- Security tests cover authentication, authorization, tenant isolation, injection, replay, and secret exposure.
- Load tests identify throughput, latency, and saturation limits.
- Failure tests cover dependency outage, duplicate delivery, delayed messages, worker restart, and projection rebuild.
- CI performs formatting, compilation, tests, vulnerability scanning, and container image checks.

### Definition of Done

A feature is complete when it has:

- A clear user or operator outcome.
- An API, event, or data contract documented where relevant.
- Validation and authorization at the correct boundary.
- Automated tests for success, failure, retry, and duplicate behavior.
- Structured logs, metrics, and traces for important paths.
- Migration and rollback considerations.
- Security and privacy review.
- Updated runbook or operational notes.
- A reproducible local test command.

# Suggested Repository Standards

- Use one solution with separate projects for API, domain, application, infrastructure, workers, and tests when the project reaches that complexity.
- Keep business rules independent of ASP.NET Core, brokers, and databases.
- Prefer explicit contracts and small interfaces over broad service abstractions.
- Treat PostgreSQL as the durable source of truth and Redis/OpenSearch as supporting systems or projections unless a decision record says otherwise.
- Use UTC timestamps and a consistent identifier strategy.
- Make tenant and authorization context explicit in application operations.
- Keep secrets in environment or secret-management systems, never in source control.
- Document commands from the repository root and keep local setup reproducible.
- Record meaningful architecture decisions in short ADRs rather than relying on tribal knowledge.

# Progress Checklist

- [ ] 01-CSharp complete
- [ ] 02-AdvancedCSharp complete
- [ ] 03-AsyncConcurrency complete
- [ ] 04-AspNetCore complete
- [ ] 05-PostgreSQL complete
- [ ] 06-Redis complete
- [ ] 07-Kafka complete
- [ ] 08-RabbitMQ complete
- [ ] 09-OpenSearch complete
- [ ] 10-Microservices complete
- [ ] 11-Docker complete
- [ ] 12-Kubernetes complete
- [ ] 13-Observability complete
- [ ] 14-DistributedSystems complete
- [ ] 15-UEM-Project complete
