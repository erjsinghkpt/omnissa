# 30-90-180 Day Roadmap

## Role Context

This roadmap is for stepping into a Staff/Engineering role on an Omnissa Workspace ONE UEM Platform team. The role combines hands-on C#/.NET engineering with architecture, distributed systems, scale, reliability, security, and technical leadership.

The goal is to become effective in the existing system first, then improve one meaningful part of the platform, and finally lead a measurable cross-team engineering initiative.

## Guiding Principles

- Understand the customer and platform before proposing large changes.
- Use production evidence, telemetry, and incident history to guide decisions.
- Prefer incremental, reversible improvements with clear ownership.
- Treat scale, security, operability, and supportability as design requirements.
- Share context through design documents, reviews, tests, and operational runbooks.

## First 30 Days: Learn, Connect, and Contribute

### Primary Outcomes

- Understand the Workspace ONE UEM product, users, device lifecycle, and business priorities.
- Build a working map of the service architecture and the team ownership boundaries.
- Run the local development and test workflows successfully.
- Deliver one small production-quality improvement.

### Technical Focus

- C# and modern .NET service patterns used by the team.
- ASP.NET Core APIs, dependency injection, configuration, middleware, and background processing.
- Event-driven workflows and the role of Kafka, RabbitMQ, Redis, SQL/PostgreSQL, and OpenSearch.
- Device enrollment, inventory, compliance, policy, command, and acknowledgement flows.
- Logging, metrics, traces, alerts, dashboards, and incident response practices.
- Authentication, authorization, tenant isolation, secrets, and data protection.

### Actions

- Meet engineering, product, SRE, security, QA, and support stakeholders.
- Read architecture documents, service ownership records, recent design proposals, and post-incident reviews.
- Trace one device workflow end to end from API or event ingestion to persistence and device response.
- Set up the full build, test, debugging, and local observability environment.
- Pair with engineers on a bug, operational issue, or small feature.
- Review recent production incidents and identify recurring failure patterns.

### Deliverables

- A one-page system and ownership map.
- A glossary of product, platform, and domain terms.
- One small merged code change with unit and integration test coverage.
- A short technical note describing one reliability or supportability opportunity.
- A personal list of open questions, risks, and dependencies.

### Success Indicators

- Can explain the main device lifecycle and the path of a representative command.
- Can independently run relevant services and tests.
- Has established working relationships with key partner teams.
- Has completed a reviewed contribution without introducing operational risk.

## First 3 Months: Own a Service and Improve Reliability

### Primary Outcomes

- Take clear ownership of one service, subsystem, or domain workflow.
- Improve its reliability, diagnosability, or performance using measured evidence.
- Become a dependable reviewer and design contributor.
- Understand the system’s scaling limits and operational failure modes.

### Technical Focus

- API and event contract design, compatibility, schema evolution, and versioning.
- Idempotency, retries, deduplication, ordering, backpressure, and dead-letter handling.
- Database indexing, query plans, transactions, connection pooling, and data lifecycle.
- Redis caching and coordination patterns, including expiration and failure behavior.
- Kafka or RabbitMQ partitioning, consumer groups, delivery semantics, and replay strategy.
- OpenSearch indexing, retention, search performance, and operational cost.
- Multithreading, asynchronous code, cancellation, resource ownership, and contention.
- Automated unit, integration, contract, performance, and end-to-end testing.

### Actions

- Define the service’s SLOs, key dependencies, alerts, dashboards, and runbook.
- Baseline latency, throughput, error rate, queue lag, database load, and resource usage.
- Identify one bottleneck or reliability gap and write a design proposal with alternatives.
- Implement the approved improvement in small increments.
- Add missing telemetry and failure-path tests before or alongside the change.
- Participate in incident response, root-cause analysis, and operational reviews.
- Review designs and pull requests with attention to correctness, compatibility, security, and operability.

### Deliverables

- Service ownership document and operational runbook.
- Baseline dashboard with meaningful health and business indicators.
- Approved design document for a scalability or reliability improvement.
- Production implementation with rollout and rollback plans.
- Test coverage for normal, duplicate, delayed, rejected, and failed messages.
- Post-implementation report with before-and-after measurements.

### Success Indicators

- The owned service has clearer operational health signals and documented failure handling.
- At least one measurable improvement is released, such as lower latency, fewer errors, reduced queue lag, or improved recovery time.
- Design and code reviews are trusted by peers and partner teams.
- The engineer can debug a production issue from symptoms through logs, traces, data, and dependencies.

## First 6 Months: Lead a Cross-Team Platform Initiative

### Primary Outcomes

- Lead a significant engineering initiative from problem definition through production adoption.
- Influence architecture across service boundaries without relying only on organizational authority.
- Improve platform scalability, developer efficiency, customer value, or operational resilience.
- Establish a repeatable engineering practice that benefits multiple teams.

### Possible Initiative Areas

- Scale a device command or policy workflow for significantly higher fleet volume.
- Improve event delivery reliability, replay, deduplication, and dead-letter recovery.
- Modernize a .NET service boundary or introduce a versioned contract strategy.
- Reduce database or OpenSearch load through data modeling, indexing, or retention changes.
- Create a common observability and troubleshooting model across platform services.
- Strengthen tenant isolation, authorization, auditability, or compliance controls.
- Improve deployment safety with canaries, feature flags, automated rollback, and health gates.
- Reduce developer feedback time through test, build, and local environment improvements.

### Actions

- Define the customer and business problem with measurable success criteria.
- Align stakeholders across product, engineering, SRE, security, QA, and support.
- Produce an architecture proposal covering scale, failure modes, data ownership, security, and migration.
- Build an incremental delivery plan with milestones, risks, dependencies, and rollback points.
- Lead implementation and resolve cross-team technical decisions.
- Validate behavior with load tests, failure tests, contract tests, and production telemetry.
- Share the outcome through a technical presentation, runbook, and lessons-learned document.
- Mentor engineers through design reviews, debugging sessions, and implementation guidance.

### Deliverables

- Cross-team design document and decision record.
- Capacity model and failure-mode analysis.
- Incremental implementation with dashboards, alerts, and rollback controls.
- Test strategy covering scale, resilience, compatibility, and security.
- Measured production outcome tied to agreed success criteria.
- Reusable pattern, library, runbook, or engineering standard adopted by other teams.

### Success Indicators

- The initiative improves a meaningful platform metric or customer outcome.
- Partner teams understand the design and can operate or extend the result.
- The change survives realistic load and dependency failures.
- Technical decisions are documented and remain useful after delivery.
- The engineer is recognized as a multiplier for architecture, delivery, debugging, and engineering quality.

## Capability Development Plan

| Capability | 30 days | 3 months | 6 months |
| --- | --- | --- | --- |
| Product domain | Learn UEM and device lifecycle | Own one workflow | Shape platform direction |
| C#/.NET | Build and debug existing services | Improve service design and tests | Lead cross-service modernization |
| Distributed systems | Trace events and dependencies | Design retries and idempotency | Lead fleet-scale reliability work |
| Data systems | Understand schemas and queries | Tune a real bottleneck | Define data and retention strategy |
| Cloud | Learn deployment and runtime topology | Improve operational readiness | Lead resilient cloud architecture |
| Security | Understand identity and tenant boundaries | Fix a concrete control gap | Embed security into platform design |
| Leadership | Build relationships and context | Own decisions and reviews | Align teams and mentor engineers |
| Customer value | Learn user and support pain points | Connect work to an outcome | Deliver measurable platform impact |

## Weekly Operating Rhythm

- Reserve time for customer and product context, not only implementation work.
- Review service health, incidents, support themes, and delivery commitments.
- Keep design decisions and operational knowledge written down.
- Pair on difficult problems and share debugging techniques.
- End each week with one clear outcome, one risk, and one next decision.

## Questions to Ask Early

- Which UEM workflows are most important to customers and most expensive to operate?
- What scale target matters most: devices, events, commands, tenants, or geographic regions?
- Which service currently creates the greatest reliability or support burden?
- What are the platform’s delivery guarantees, and where are they intentionally weaker?
- How are tenant isolation, privacy, auditability, and data retention enforced?
- Which engineering metric would demonstrate real improvement in six months?
- Where can a Staff Engineer reduce complexity for several teams at once?

## Final Six-Month Definition of Success

By the end of six months, the engineer should be able to explain the product and platform deeply, own a production subsystem, diagnose difficult distributed failures, design for scale and security, influence decisions across teams, and lead one measurable improvement from idea to reliable operation.
