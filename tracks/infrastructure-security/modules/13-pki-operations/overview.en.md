---
title: "PKI operations"
lang: en
track: infrastructure-security
kind: module
doc: overview
slug: 13-pki-operations
part: 3
levels: [1, 2, 3, 4]
tags: [pki, certificate-authority, mtls, certificate-rotation, openssl, cert-manager, san, certificate-expiry, x509]
versions: "OpenSSL 3.5.6, TLS 1.3; cert-manager (концепции / concepts)"
status: draft
updated: 2026-12-15
---

# PKI operations

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

PKI in operation is not issuing one certificate but a process: an internal certificate authority (CA) with a protected root, short-lived certificates, automatic issuing and rotation, mutual service authentication (mTLS), revocation and expiry monitoring. The most frequent PKI outage is a forgotten expired certificate, so everything is automated and watched.

## Key ideas

- A two-level hierarchy: the root CA offline, intermediates issue certificates.
- A certificate carries names (SAN), purpose (EKU) and expiry; verification checks all of it, not just the signature.
- Short lifetimes + automatic rotation are more reliable than revocation.
- mTLS: both sides present certificates — this is service identity.
- cert-manager and ACME automate issuing and renewal in Kubernetes.
- Expiry monitoring and early alerts: an expired certificate is a service outage.
- Protecting CA keys: offline/HSM, role separation, an issuance log.

## Minimal example

```bash
openssl verify -CAfile root.pem srv.pem
```

```text
srv.pem: OK
```

## When to use and when not to

- ✅ Internal services that need mutual authentication and encryption.
- ✅ Many certificates and teams: automation and common rules are needed.
- ❌ Self-signed certificates "trusted by everything" without management.
- ❌ Manual issuing with yearly lifetimes without reminders.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | CA, issuing, chain verification, names and purpose |
| [2. Advanced](advanced.en.md) | mTLS, rotation, lifetimes, cert-manager |
| [3. Expert](expert.en.md) | revocation, key protection, gotchas, checklist |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: incident response](../12-incident-response/overview.en.md)
- [Next module: compliance](../14-compliance/overview.en.md)
- [Cryptography: PKI and certificates](../../../cryptography/modules/08-pki-and-certificates/overview.en.md)
- [Cryptography: TLS](../../../cryptography/modules/09-tls/overview.en.md)
- [Identity: service authentication](../../../identity/modules/10-service-authentication/overview.en.md)
- [Secrets management](../04-secrets-management/overview.en.md)
- [Track glossary](../../glossary.en.md)
