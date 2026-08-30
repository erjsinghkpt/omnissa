# Event-Driven Architecture 101

## Page 1: Commands and Events

A command asks for work. An event states that something happened. Naming this distinction prevents consumers from treating intent as fact.

## Page 2: Domain Flow

Model enrollment, policy, inventory, compliance, remediation, and acknowledgement as state transitions. Make valid and invalid transitions explicit.

## Page 3: Contracts

Define event ID, entity ID, tenant ID, schema version, timestamp, correlation ID, causation ID, producer, and privacy classification.

## Page 4: Producers

Publish only facts the producer owns. Decide whether state is persisted before publication and how the system handles a database-success/message-failure gap.

## Page 5: Consumers

Consumers should validate, process, record outcome, and acknowledge according to durable state. Make repeated delivery harmless.

## Page 6: Ordering

Global ordering is expensive and often unnecessary. Preserve ordering only where business rules require it, usually by partitioning on entity ID.

## Page 7: Replay

Replay is useful for rebuilding projections and recovering from bugs. Consumers need version awareness, deduplication, and controls that prevent dangerous side effects during replay.

## Page 8: Failure

Handle poison events, unavailable dependencies, malformed schemas, dead letters, lag, and partial processing. Alert on business impact, not only technical errors.

## Page 9: Workflows

Long workflows need explicit state, timeouts, compensation, and operator visibility. Avoid hiding multi-step business processes inside an unobservable method.

## Page 10: Capstone

Design a policy-remediation event flow with desired state, commands, acknowledgements, reconciliation, replay, and tenant-safe observability.

**Ready when:** you can draw the event flow and identify ownership, delivery, recovery, and compatibility at each edge.
