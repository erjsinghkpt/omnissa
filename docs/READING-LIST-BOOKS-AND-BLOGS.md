# Must-Read Books and Blogs

This list is designed for the Omnissa Workspace ONE UEM Staff/Engineering role. Read for engineering judgment and system design, not memorization. Prioritize the first section before joining; use the rest alongside real project work.

## Start With These Books

### 1. Designing Data-Intensive Applications
**Author:** Martin Kleppmann

The most important book for event-driven systems, replication, consistency, partitioning, streams, databases, and distributed-system tradeoffs.

**Focus chapters:** data models, storage, replication, partitioning, transactions, distributed systems, batch/stream processing.

### 2. Fundamentals of Software Architecture
**Authors:** Mark Richards and Neal Ford

Useful for architectural characteristics, tradeoffs, coupling, modularity, decision-making, and communicating architecture.

### 3. Software Architecture: The Hard Parts
**Authors:** Neal Ford, Mark Richards, Pramod Sadalage, and Zhamak Dehghani

Study this for distributed architecture tradeoffs, service boundaries, data ownership, contracts, and evolutionary design.

### 4. Release It!
**Author:** Michael T. Nygard

A practical guide to production stability, timeouts, circuit breakers, bulkheads, cascading failures, and operational thinking.

### 5. Site Reliability Engineering
**Authors:** Betsy Beyer, Chris Jones, Jennifer Petoff, and Niall Richard Murphy

Free online from Google. Learn SLOs, error budgets, monitoring, incident response, capacity, and sustainable operations.

### 6. The Site Reliability Workbook
**Google SRE contributors**

The practical companion to SRE. Use it for alerting, service levels, incident response, and applying reliability practices to real teams.

### 7. Effective C#
**Author:** Bill Wagner

Build strong C# judgment around language features, resource management, performance, API design, and maintainability.

### 8. Pro .NET Memory Management
**Author:** Konrad Kokosa

Important for diagnosing allocations, garbage collection, latency, memory pressure, and high-throughput .NET services.

### 9. ASP.NET Core in Action
**Author:** Andrew Lock

A practical ASP.NET Core reference for hosting, middleware, dependency injection, configuration, security, testing, and production APIs.

### 10. Code Complete
**Author:** Steve McConnell

A broad engineering-quality reference for construction practices, complexity, debugging, testing, and maintainable code.

## Distributed Systems and Messaging

### Designing Distributed Systems
**Author:** Brendan Burns

Good introduction to distributed-system patterns, controllers, workers, queues, coordination, and cloud-native design.

### Enterprise Integration Patterns
**Authors:** Gregor Hohpe and Bobby Woolf

Use this as a pattern reference for messaging, routing, transformation, reliability, and integration boundaries.

### Kafka: The Definitive Guide
**Authors:** Gwen Shapira, Neha Narkhede, Todd Palino, and others

Learn topics, partitions, consumer groups, offsets, delivery semantics, rebalancing, retention, and operational design.

### RabbitMQ in Action
**Authors:** Alvaro Videla and Jason J. W. Williams

Useful for exchanges, queues, routing, acknowledgements, prefetch, dead letters, and work distribution.

### Designing Event-Driven Systems
**Author:** Ben Stopford

A focused guide to event streaming, event-oriented architectures, state, and Kafka-based design.

## Data, Cloud, and Security

### Database Internals
**Author:** Alex Petrov

Learn storage engines, indexes, transactions, distributed databases, and the mechanics behind database behavior.

### PostgreSQL: Up and Running
**Authors:** Regina Obe and Leo Hsu

A practical PostgreSQL reference for schema design, queries, indexes, administration, and performance.

### Cloud Native Patterns
**Author:** Cornelia Davis

Learn resilient cloud application patterns, configuration, service discovery, health, deployment, and failure handling.

### Building Secure and Reliable Systems
**Authors:** Heather Adkins, Betsy Beyer, Paul Blankinship, Piotr Lewandowski, and others

Connect security and reliability practices to architecture, operations, identity, and risk reduction.

### Threat Modeling: Designing for Security
**Author:** Adam Shostack

Learn how to identify assets, trust boundaries, threats, mitigations, and residual risk before implementation.

### Zero Trust Networks
**Authors:** Evan Gilman and Doug Barth

Build a practical understanding of identity-based access, service authentication, segmentation, and continuous verification.

## Staff Engineer and Leadership

### Staff Engineer
**Author:** Will Larson

A direct guide to Staff-plus career paths, technical strategy, influence, scope, and organizational impact.

### An Elegant Puzzle
**Author:** Will Larson

Useful for understanding engineering organizations, team topology, planning, and leadership decisions.

### The Manager's Path
**Author:** Camille Fournier

Even as an individual contributor, this helps with mentoring, collaboration, feedback, and organizational context.

### The Making of a Manager
**Author:** Julie Zhuo

Read selectively for communication, decision-making, feedback, and understanding the people side of technical leadership.

### Thinking in Systems
**Author:** Donella H. Meadows

Strengthens reasoning about feedback loops, delayed effects, incentives, bottlenecks, and unintended consequences.

### Accelerate
**Authors:** Nicole Forsgren, Jez Humble, and Gene Kim

Learn how delivery performance, reliability, automation, and organizational practices influence each other.

## Official Documentation and Blogs

### .NET and C#

- [.NET Blog](https://devblogs.microsoft.com/dotnet/) - Runtime, C#, ASP.NET Core, performance, and release guidance.
- [ASP.NET Core documentation](https://learn.microsoft.com/aspnet/core/) - APIs, middleware, security, hosting, testing, and deployment.
- [C# documentation](https://learn.microsoft.com/dotnet/csharp/) - Language features, async, types, and modern coding patterns.
- [.NET Architecture Center](https://dotnet.microsoft.com/learn/dotnet/architecture-guides) - Service architecture, cloud-native patterns, and reference guidance.
- [Microsoft .NET performance](https://learn.microsoft.com/dotnet/core/diagnostics/) - Diagnostics, profiling, tracing, and performance investigation.

### Distributed Systems, Cloud, and Reliability

- [Google SRE books](https://sre.google/books/) - SRE, service levels, incident response, and reliability practices.
- [AWS Architecture Blog](https://aws.amazon.com/blogs/architecture/) - Scalability, resilience, messaging, security, and cloud tradeoffs.
- [Azure Architecture Center](https://learn.microsoft.com/azure/architecture/) - Reference architectures, reliability, identity, integration, and cloud design.
- [Microsoft Cloud Adoption Framework](https://learn.microsoft.com/azure/cloud-adoption-framework/) - Governance, operations, security, and platform adoption.
- [Martin Fowler](https://martinfowler.com/) - Architecture, refactoring, microservices, evolutionary design, and delivery.
- [InfoQ](https://www.infoq.com/) - Architecture discussions, engineering practices, distributed systems, and technology trends.
- [The Morning Paper archive](https://blog.acolyer.org/) - Research summaries on distributed systems, databases, and infrastructure.

### Kafka, RabbitMQ, Redis, PostgreSQL, and OpenSearch

- [Confluent Developer](https://developer.confluent.io/) - Kafka fundamentals, streams, schemas, consumers, and event design.
- [Apache Kafka documentation](https://kafka.apache.org/documentation/) - Authoritative Kafka concepts and configuration.
- [RabbitMQ documentation](https://www.rabbitmq.com/docs) - Messaging concepts, reliability, operations, and tutorials.
- [Redis documentation](https://redis.io/docs/latest/) - Data structures, caching, streams, persistence, and operations.
- [PostgreSQL documentation](https://www.postgresql.org/docs/) - SQL, indexes, transactions, administration, and internals.
- [OpenSearch documentation](https://docs.opensearch.org/latest/) - Indexing, mappings, search, shards, observability, and operations.
- [High Scalability](http://highscalability.com/) - Architecture lessons and system-scale discussions.

### Security and Identity

- [Microsoft security blog](https://www.microsoft.com/security/blog/) - Identity, cloud security, threats, and defensive practices.
- [Microsoft identity platform documentation](https://learn.microsoft.com/entra/identity-platform/) - OAuth, OpenID Connect, tokens, applications, and identity integration.
- [OWASP](https://owasp.org/) - Web risks, secure development, threat modeling, and application security.
- [NIST Cybersecurity Framework](https://www.nist.gov/cyberframework) - Risk management and security program fundamentals.
- [CIS Benchmarks](https://www.cisecurity.org/cis-benchmarks) - Configuration hardening and operational security baselines.

### Omnissa and Workspace ONE

- [Omnissa documentation](https://docs.omnissa.com/) - Workspace ONE, Horizon, Unified Access Gateway, and platform documentation.
- [Omnissa Tech Zone](https://techzone.omnissa.com/) - Reference architectures, deployment guidance, and technical walkthroughs.
- [Omnissa blog](https://www.omnissa.com/blog/) - Product direction, platform capabilities, and customer context.
- [Workspace ONE UEM documentation](https://docs.omnissa.com/bundle/WorkspaceONE-UEMSaaS/page/Home.html) - UEM workflows, enrollment, profiles, compliance, and management.
- [Horizon documentation](https://docs.omnissa.com/bundle/HorizonV2209DeployingDesktopsApplications/page/Home.html) - Virtual desktops, applications, pools, and access patterns.

Always verify product URLs and version-specific documentation after joining, because Omnissa product documentation and navigation can change.

## Reading Order

### Before Joining

1. *Designing Data-Intensive Applications*
2. *Release It!*
3. *Effective C#*
4. *ASP.NET Core in Action*
5. Google SRE books
6. Omnissa documentation and Tech Zone fundamentals

### First Three Months

1. *Fundamentals of Software Architecture*
2. *Software Architecture: The Hard Parts*
3. *Enterprise Integration Patterns*
4. Kafka, RabbitMQ, Redis, and PostgreSQL documentation
5. OWASP and Microsoft identity documentation

### First Six Months

1. *Staff Engineer*
2. *Accelerate*
3. *Building Secure and Reliable Systems*
4. *Database Internals*
5. *Threat Modeling: Designing for Security*
6. Deep dives into the services, incidents, and design documents of the team

## Weekly Reading Method

- Read one chapter or technical article.
- Write five practical notes in your own words.
- Connect one idea to a current project or UEM workflow.
- Implement or test one idea.
- Explain the tradeoff to another engineer.

The best reading is the reading that changes a design, catches a failure mode, improves a test, or makes an incident easier to diagnose.
