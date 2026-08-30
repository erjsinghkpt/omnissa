# C# and Modern .NET 101

A ten-page practical course for production C# service engineering.

## Page 1: The Runtime Model

C# compiles to IL and runs on the .NET runtime. The runtime provides garbage collection, type safety, async primitives, networking, and diagnostics. Learn the difference between source code, assemblies, processes, threads, and tasks.

**Exercise:** create a console app, inspect its assembly output, and log process ID and runtime version.

## Page 2: Types and Design

Use classes for behavior and records for data. Prefer composition over inheritance. Interfaces define boundaries, not every class. Nullable reference types make missing values visible in the type system.

**Checkpoint:** explain why a record is useful for an immutable request but not necessarily for a stateful service.

## Page 3: Exceptions and Resources

Exceptions represent failures, not normal branching. Use `using` and `IAsyncDisposable` for files, connections, streams, and cancellation registrations. Preserve the original exception when adding context.

**Exercise:** write a method that opens a resource, supports cancellation, and always disposes it.

## Page 4: Async Programming

`async`/`await` frees threads during I/O; it does not make CPU work faster. Pass cancellation tokens down the call chain. Apply explicit timeouts at external boundaries. Avoid `.Result` and `.Wait()` in asynchronous code.

**Failure mode:** unbounded tasks can exhaust connections or memory.

## Page 5: Concurrency

Race conditions occur when multiple operations mutate shared state without a safe protocol. Use immutable objects, `Channel<T>`, concurrent collections, or carefully scoped locks. Keep critical sections small.

**Exercise:** implement a bounded producer-consumer worker with graceful cancellation.

## Page 6: Dependency Injection

Singletons live for the process, scoped services live for a request, and transient services are created each time. A singleton must not capture a scoped dependency. Put configuration in options objects and validate it at startup.

**Checkpoint:** identify why a database context is normally scoped.

## Page 7: Service Hosting

Hosted services start with the host and must stop cleanly. Startup should validate dependencies without doing unbounded work. Shutdown must cancel workers, stop accepting work, drain safely, and release resources.

**Exercise:** add a hosted worker with startup, cancellation, and structured logs.

## Page 8: Performance

Measure before optimizing. Watch allocations, serialization, database calls, connection pools, lock contention, and queue depth. Reuse expensive clients. Use batching only when it improves measured throughput without damaging latency.

## Page 9: Production Patterns

Use configuration validation, health checks, structured logging, correlation IDs, feature flags, and explicit versioning. Make failures observable and retries bounded. Treat public contracts as compatibility commitments.

## Page 10: Capstone

Build a .NET service with an API, background worker, PostgreSQL repository, Redis cache, cancellation, health checks, logs, and tests.

**Ready when:** you can explain every lifetime, asynchronous boundary, failure path, and resource owner in the service.
