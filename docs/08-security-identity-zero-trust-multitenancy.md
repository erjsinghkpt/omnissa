# Security, Identity, Zero Trust, and Multi-Tenancy

## 80/20 Skills

- Authentication proves identity; authorization decides access.
- Distinguish user, device, service, and tenant identities.
- Least privilege, secure defaults, defense in depth, and fail-closed behavior.
- OAuth2, OpenID Connect, JWT validation, certificates, SSO, MFA, Kerberos, and service accounts.
- Tenant isolation, object-level authorization, secret rotation, encryption, auditability, and data minimization.
- Threat modeling, abuse cases, privacy, retention, and deletion.

## Endpoint Rule

A highly privileged agent must not trust every local request. IPC needs authentication, authorization, input validation, replay protection where needed, and audit logging.

## Review Questions

Can a user access another tenant? Can a command be replayed? Does an error disclose sensitive inventory? Can an operator prove who changed a policy?

## Practice

Add explicit tenant and caller authorization to a device API and test cross-tenant access, expired identity, duplicate commands, and secret leakage.
