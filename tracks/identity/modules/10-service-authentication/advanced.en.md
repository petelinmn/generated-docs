---
title: "API and service authentication: advanced"
lang: en
track: identity
kind: module
doc: advanced
slug: 10-service-authentication
part: 2
tags: [api-keys, mtls, service-accounts, token-exchange, workload-identity, client-credentials, certificate-bound-tokens, x5t-s256]
versions: "RFC 8693, RFC 8705, RFC 6749, Kubernetes projected service account tokens, Python 3.14"
status: draft
updated: 2026-12-15
---

# API and service authentication: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## How to choose

| Situation | Way |
|---|---|
| a simple third-party integration | an API key with a scope and an expiry |
| internal services with a single provider | client credentials |
| high requirements, an internal perimeter | mTLS + certificate-bound tokens |
| services in Kubernetes or a cloud | workload identity |
| a chain with the user's context | token exchange |

## Rotation and lifetime

Every secret has a lifetime and a procedure for replacing it without downtime: two active keys during the transition, then the old one is revoked. Certificates are short-lived with automatic reissue ([PKI](../../../cryptography/modules/08-pki-and-certificates/advanced.en.md)). The platform refreshes workload tokens itself.

## Scope and recipient

Each service has a separate identity and a minimal set of rights ([authorization models](../05-authorization-models/advanced.en.md)). A token is checked by `aud` and `scope`; a shared "super key" allows neither revoking access for one service nor finding out who called.

## Token exchange and delegation

When calling a chain (A → B → C) there are two approaches: **pass on** the original token (dangerous: it is wider than needed, recipients may misuse it) or **exchange** it for a token for C. The exchange keeps the subject (the user), and `actor_token` says who acts on their behalf. The exchange policy limits who may exchange what.

## Logging

Record which service, with which key/token, accessed what, and the result; do not write the secrets themselves to the log. This is the basis of investigation and detecting abuse.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).
- [Application security · secrets](../../../application-security/modules/09-secrets-and-configuration/basics.en.md).

## Sources

- [RFC 8693: OAuth 2.0 Token Exchange](https://www.rfc-editor.org/rfc/rfc8693)
- [RFC 8705: OAuth 2.0 Mutual-TLS Client Authentication and Certificate-Bound Access Tokens](https://www.rfc-editor.org/rfc/rfc8705)
- [Kubernetes: Projected Volumes, serviceAccountToken](https://kubernetes.io/docs/concepts/storage/projected-volumes/#serviceaccounttoken)
- [OWASP: REST Security Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/REST_Security_Cheat_Sheet.html)
- [RFC 6749, раздел 4.4 / section 4.4: Client Credentials Grant](https://www.rfc-editor.org/rfc/rfc6749#section-4.4)
