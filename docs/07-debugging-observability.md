# Debugging and Observability

## Investigation Sequence

1. Define the symptom and exact time window.
2. Identify scope: user, tenant, region, service, or fleet.
3. Follow correlation IDs through logs, events, traces, and data.
4. Compare successful and failed requests.
5. Check dependencies, queue lag, retries, resource saturation, and recent changes.
6. Form one falsifiable hypothesis and run the smallest diagnostic.
7. Verify recovery and document root cause and prevention.

## Required Signals

- Structured logs with stable event names and versions
- Metrics for traffic, errors, latency, saturation, queue lag, retries, and dead letters
- Traces across APIs, brokers, workers, databases, and external dependencies
- Deployment version, configuration revision, and tenant context
- Business metrics such as enrolled, compliant, offline, and remediated devices

## Practice

Take one failure from this agent project and produce a timeline, hypothesis, diagnostic, fix, regression test, and runbook entry.

## Role Outcome

You should debug from evidence instead of intuition and make production behavior explainable to engineering and support teams.
