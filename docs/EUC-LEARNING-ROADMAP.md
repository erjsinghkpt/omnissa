# EUC Learning and Future Roadmap

This roadmap connects the current EUC Agent project with the knowledge needed to build production-grade endpoint management systems in an Omnissa and Workspace ONE environment.

## EUC Mental Model

End-User Computing connects four concerns:

1. **User and identity** - authentication, MFA, SSO, certificates, and authorization.
2. **Device** - enrollment, configuration, compliance, inventory, and posture.
3. **Applications and desktops** - application delivery, VDI, and Desktop as a Service.
4. **Control plane** - policies, commands, telemetry, events, and fleet-level decisions.

The endpoint agent is part of the data plane. The cloud control plane defines desired state, sends work, receives acknowledgements, and records actual state.

## How This Project Maps to EUC

| EUC concept | Current project implementation |
| --- | --- |
| Windows endpoint agent | `MyAgentService` Windows service |
| User-session application | `MyAgentUI` |
| Local control boundary | Windows Service Control Manager |
| Secure local transport | Windows Named Pipes |
| Identity and authorization | Client identity capture and command authorization |
| Device telemetry | `GetDeviceInventory` |
| Agent health | `GetServiceStatus` |
| Identity inspection | `WhoAmI` |
| Local audit trail | Windows Application Event Log |
| Shared protocol contract | `SharedContracts` JSON request/response types |

## Learning Path

### Phase 1: EUC Fundamentals

Learn the purpose and boundaries of:

- EUC, UEM, MDM, MAM, VDI, and DaaS
- Enrollment, provisioning, compliance, and device posture
- Control plane versus data plane
- Application delivery and lifecycle management
- Workspace ONE UEM and Horizon at a conceptual level

**Project exercise:** document each current command as a device-management capability and identify whether it reports identity, inventory, health, or policy state.

### Phase 2: Windows Endpoint Engineering

Learn:

- Windows services, Session 0, SCM recovery, and service accounts
- Windows security principals, SIDs, ACLs, impersonation, and least privilege
- Named Pipe message framing and client lifecycle
- Windows Event Log, ETW, crash reporting, and operational diagnostics
- Registry, WMI/CIM, Windows Management APIs, and hardware inventory

**Project exercise:** add structured service state, process uptime, protocol version, and explicit command audit records.

### Phase 3: Identity and Zero Trust

Learn:

- Active Directory and Entra ID concepts
- Kerberos, NTLM, certificates, SSO, and MFA
- Conditional Access and device compliance decisions
- User identity versus machine identity versus service identity
- Authorization policy, auditability, and secret handling

**Project exercise:** replace broad authenticated-user access with explicit command permissions and record the caller SID, account, decision, and reason for every request.

### Phase 4: Agent and Control-Plane Design

Learn:

- Desired state versus actual state
- Check-in protocols and agent heartbeats
- Command queues, acknowledgements, retries, and idempotency
- Offline devices, duplicate commands, ordering, and expiration
- Configuration versioning and policy evaluation

**Project exercise:** add a cloud-facing check-in model with command IDs, policy versions, acknowledgement states, retry counts, and correlation IDs.

### Phase 5: Cloud and Distributed Systems

Learn:

- API gateways, authentication services, device services, and policy engines
- Durable queues, workers, backpressure, and rate limiting
- Eventual consistency and stale device state
- Observability: metrics, logs, traces, and fleet health
- Data retention, privacy, tenancy, and regional deployment

**Project exercise:** design a small control plane for one thousand simulated devices, including failure recovery and an operational dashboard.

### Phase 6: Workspace ONE and Horizon Depth

Study the product workflows and architecture around:

- Workspace ONE UEM enrollment and device lifecycle
- Profiles, baselines, compliance policies, and application deployment
- Intelligence, telemetry, and reporting
- Unified Access Gateway and secure access patterns
- Horizon pools, images, brokers, protocols, and desktop lifecycle

**Project exercise:** map the local agent capabilities to a hypothetical UEM enrollment, inventory, compliance, and remediation workflow.

## Future Engineering Roadmap

### Near Term

- Fix and test all request/response paths for the three existing commands.
- Add a stable service status model with uptime, version, and last successful request.
- Add command audit events containing correlation ID, command, caller, result, duration, and error.
- Add automated integration tests for service startup, pipe access, malformed requests, timeouts, and reconnects.
- Remove stale or unnecessary package references and make Windows targeting explicit.

### Medium Term

- Introduce a versioned protocol contract and backward-compatible response handling.
- Add a periodic heartbeat and local health snapshot.
- Add policy retrieval and local desired-state storage.
- Add idempotent remediation commands with bounded retries.
- Add structured logs and metrics suitable for centralized collection.
- Protect sensitive inventory fields and define data retention rules.

### Long Term

- Add a secure HTTPS connection to a cloud control plane.
- Register devices with certificates or short-lived tokens.
- Implement enrollment, compliance evaluation, and policy synchronization.
- Add durable command queues and offline-device handling.
- Build fleet-level observability and operational dashboards.
- Evaluate packaging, signed binaries, update channels, rollback, and staged rollout.
- Extend the model to mobile endpoints, application management, and Horizon workloads.

## Questions to Revisit During Design

- What is the source of truth for each device property?
- How does the system behave when a device is offline or has stale policy?
- Can every command be safely retried without causing duplicate side effects?
- How is a command authenticated, authorized, acknowledged, and audited?
- What data is collected, why is it needed, and how long is it retained?
- How can an operator distinguish endpoint failure from control-plane failure?
- How are upgrades rolled back when an agent update fails?

## Suggested Study Order

1. EUC and UEM fundamentals
2. Workspace ONE UEM and endpoint agents
3. Windows services, identity, and security
4. Enrollment, compliance, and application delivery
5. VDI and Horizon architecture
6. Cloud control-plane design
7. Distributed systems for unreliable fleets
8. Security, privacy, observability, and production operations

The central idea is simple: the local agent observes and acts, while the control plane decides, coordinates, and learns from the fleet.
