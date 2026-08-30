# ASP.NET Core Services 101

## Page 1: HTTP and APIs

HTTP requests contain a method, URL, headers, and optional body. Responses contain status, headers, and body. Design APIs around resources and business operations, and choose status codes that communicate retryability.

## Page 2: Application Structure

Separate transport, application logic, domain rules, and infrastructure. Controllers or endpoints should coordinate; they should not contain database and policy logic. Keep dependencies pointing toward stable abstractions.

## Page 3: Dependency Injection

Register services with intentional lifetimes. Keep request-specific state scoped. Use options validation for required configuration. Avoid service locators and hidden global state.

## Page 4: Middleware

Middleware runs in order. Exception handling, correlation IDs, authentication, authorization, routing, and endpoints must be arranged deliberately. A middleware should have one clear responsibility.

## Page 5: Validation and Errors

Validate syntax at the boundary and business rules in the application layer. Return a stable error shape with a trace ID, safe message, and field details. Never expose stack traces or secrets to clients.

## Page 6: Security

Authentication identifies the caller. Authorization evaluates policies and resource ownership. Validate token issuer, audience, expiry, and signature. Apply tenant checks at every object boundary.

## Page 7: Reliability

Use timeouts, cancellation, rate limits, and bounded retries for dependencies. Health checks distinguish process liveness from readiness. Graceful shutdown stops new work before terminating existing work.

## Page 8: Data and Contracts

Use pagination for collections, optimistic concurrency for updates, and explicit API versions. Document ownership, consistency, and compatibility for every response field.

## Page 9: Observability

Log event names, correlation IDs, tenant-safe context, duration, outcome, and version. Add latency, error, traffic, and saturation metrics. Trace calls crossing databases, queues, and services.

## Page 10: Capstone

Build a versioned device inventory API with authentication, tenant authorization, validation, PostgreSQL, Redis, health checks, structured errors, and integration tests.

**Ready when:** you can design the contract, security policy, failure behavior, telemetry, and rollout plan before writing the endpoint.
