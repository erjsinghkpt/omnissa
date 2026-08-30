# Security, Identity, Zero Trust, and Multi-Tenancy 101

## Page 1: Security Mindset

Assume components and credentials can be compromised. Reduce privilege, limit blast radius, validate at boundaries, and make sensitive actions auditable.

## Page 2: Identity

Authentication identifies a user, device, service, or tenant. These identities are related but not interchangeable. Understand certificates, service accounts, Kerberos, OAuth2, OIDC, SSO, and MFA.

## Page 3: Authorization

Authorization evaluates action, resource, caller, tenant, and context. Enforce it server-side at every object boundary, not only in the UI.

## Page 4: Zero Trust

Do not trust a network location or previous login automatically. Verify identity, device posture, policy, and request context continuously enough for the risk.

## Page 5: Endpoint Agents

A SYSTEM-level agent must authenticate local callers, validate input, restrict commands, protect secrets, and log decisions. Privilege is a responsibility, not permission to trust everyone.

## Page 6: Multi-Tenancy

Carry tenant context through API, messages, queries, caches, search indexes, and logs. Test that every read and write cannot cross tenant boundaries.

## Page 7: Secrets and Data

Use a secret manager, rotate credentials, encrypt in transit and at rest, minimize collection, classify data, and define retention and deletion.

## Page 8: Threat Modeling

List assets, actors, trust boundaries, abuse cases, mitigations, and residual risk. Revisit threats when architecture or data flows change.

## Page 9: Audit and Compliance

Record who performed what action, on which resource, when, with which result and policy version. Keep audit data tamper-resistant and privacy-aware.

## Page 10: Capstone

Threat-model a UEM remediation command and implement tenant authorization, token validation, audit logging, replay protection, and sensitive-error handling.

**Ready when:** you can show how identity, authorization, tenant isolation, privacy, and auditability work together.
