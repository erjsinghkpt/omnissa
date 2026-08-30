# Event-Driven Architecture

## 80/20 Skills

- Commands express requested work; events record facts that already happened.
- Define producers, consumers, schemas, ownership, delivery guarantees, and failure behavior.
- Use correlation and causation IDs to trace workflows.
- Design for duplicates, retries, out-of-order delivery, replay, poison messages, and dead letters.
- Version schemas compatibly and preserve enough history to rebuild derived state.
- Separate transactional state from projections and search indexes.

## Device Workflow

Desired policy -> target selection -> command generation -> queue -> worker -> device check-in -> acknowledgement -> reconciliation.

## Practice

Model enrollment, inventory, compliance, and remediation as events and state transitions. Simulate offline devices and duplicate acknowledgements.

## Role Outcome

You should be able to design event flows that remain understandable and recoverable when components fail independently.
