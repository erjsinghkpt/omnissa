# Debugging and Observability 101

## Page 1: Evidence First

Start with symptom, time, scope, version, and impact. Avoid changing code before identifying what is actually failing.

## Page 2: Logs

Use structured events with stable names, correlation IDs, duration, outcome, and safe context. Log state transitions and boundaries, not every line of code.

## Page 3: Metrics

Traffic, errors, latency, and saturation show service health. Add queue lag, retries, database latency, resource use, and business outcomes for UEM workflows.

## Page 4: Traces

Traces connect a request across services and dependencies. Propagate trace and correlation context through HTTP, messages, workers, and persistence operations.

## Page 5: Investigation

Define scope, compare success and failure, follow the request path, check dependencies and recent changes, form one hypothesis, and run a disconfirming diagnostic.

## Page 6: Common Failures

Learn thread-pool starvation, connection exhaustion, queue growth, lock contention, stale cache, schema mismatch, retry storms, and clock-related issues.

## Page 7: Incident Response

Stabilize first, communicate impact, preserve evidence, reduce blast radius, and verify recovery. Root-cause analysis should include contributing system conditions.

## Page 8: Alerting

Alert on actionable symptoms with ownership, severity, runbook, and escalation. Too many low-value alerts train operators to ignore the system.

## Page 9: Supportability

Expose version, configuration revision, last successful dependency call, health state, and safe diagnostic identifiers. Make common investigations self-service.

## Page 10: Capstone

Investigate a simulated command outage. Produce a timeline, hypothesis, query evidence, mitigation, regression test, dashboard change, and runbook.

**Ready when:** you can move from a user symptom to a verified root cause without guesswork.
