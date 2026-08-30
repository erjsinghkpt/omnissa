# Angular Collaboration 101

## Page 1: Frontend Role

The UI exposes user workflows over backend contracts. Backend design must account for loading, stale data, partial failure, permissions, and retries.

## Page 2: Angular Structure

Know components, services, routing, dependency injection, forms, observables, and HTTP clients well enough to follow a feature across layers.

## Page 3: API Contracts

Define stable response shapes, pagination, filtering, sorting, validation errors, trace IDs, and versioning. Avoid contracts that force excessive network calls.

## Page 4: Authentication

Understand login flow, token storage risks, route guards, token expiry, refresh behavior, and server-side authorization. A hidden button is not authorization.

## Page 5: State and Observables

Understand subscriptions, cancellation, shared state, race conditions, and stale responses. Make long-running requests cancellable where practical.

## Page 6: User Experience

Design explicit loading, empty, error, retry, forbidden, and stale-state behavior. These states affect API and domain decisions.

## Page 7: Performance

Reduce payload size, avoid chatty APIs, paginate large collections, and measure browser and server latency together.

## Page 8: Security

Prevent sensitive data in URLs, logs, browser storage, and error messages. Use server authorization and safe rendering practices.

## Page 9: Collaboration

Review API designs with frontend engineers early. Agree on ownership, error semantics, compatibility, and rollout before implementation.

## Page 10: Capstone

Build a device inventory screen with pagination, filtering, retry, permission handling, and a versioned ASP.NET Core API.

**Ready when:** you can improve a user workflow by changing both API behavior and UI states coherently.
