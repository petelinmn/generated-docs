---
title: "API and service authentication"
lang: en
track: identity
kind: module
doc: overview
slug: 10-service-authentication
part: 2
levels: [1, 2, 3, 4]
tags: [api-keys, mtls, service-accounts, token-exchange, workload-identity, client-credentials, certificate-bound-tokens, x5t-s256]
versions: "RFC 8693, RFC 8705, RFC 6749, Kubernetes projected service account tokens, Python 3.14"
status: draft
updated: 2026-12-15
---

# API and service authentication

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

When one service calls another there may be no user, and you need to prove which service is calling and what it is allowed. The ways: API keys, client credentials under OAuth 2.0, mutual TLS (mTLS) and certificate-bound tokens, token exchange (RFC 8693) to pass context along a chain, workload identity (short-lived tokens from the platform instead of long-lived secrets). The common rules: each service has its own identity, minimal rights and a lifetime, and secrets are not in code.

## Key ideas

- A service is a subject too: its own identity, minimal rights, a lifetime.
- An API key is a static secret: store the hash, show it once, rotate it.
- mTLS proves possession of the certificate's private key; a token can be bound to the certificate (`cnf`, `x5t#S256`).
- Client credentials issues a token to the application itself ([OAuth 2.0](../06-oauth2/overview.en.md)).
- Token exchange (RFC 8693) swaps a token for a token for another recipient, narrowing rights.
- Workload identity replaces long-lived secrets with short-lived platform tokens.
- Secrets are not stored in the repository and images.

## Minimal example

```python
import hashlib, secrets
key = "sk_" + secrets.token_urlsafe(32)
stored = hashlib.sha256(key.encode()).hexdigest()
print(key[:3], len(key), key != stored)
```

```text
sk_ 46 True
```

## When to use and when not to

- ✅ A service calls a service with no user: client credentials or workload identity.
- ✅ Protection from token theft is needed: mTLS and binding.
- ✅ A chain of services preserving the user's context: token exchange.
- ❌ One shared key for all services.
- ❌ Long-lived secrets in images and repositories.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | API keys, client credentials, mTLS |
| [2. Advanced](advanced.en.md) | bound tokens, token exchange, workload identity |
| [3. Expert](expert.en.md) | mistakes, checklist, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- - Previous module: [SSO and federation](../09-sso-and-federation/overview.en.md)
- - Protocol: [OAuth 2.0](../06-oauth2/overview.en.md)
- - Tokens: [Tokens and JWT](../04-tokens-and-jwt/overview.en.md)
- - Certificates and TLS: [Cryptography · PKI](../../../cryptography/modules/08-pki-and-certificates/overview.en.md)
- - API security: [Application security · API](../../../application-security/modules/11-api-security/overview.en.md)
- - Secrets: [Application security · secrets](../../../application-security/modules/09-secrets-and-configuration/overview.en.md)
- - [Track glossary](../../glossary.en.md)
- [Infrastructure security: PKI operations and secrets](../../../infrastructure-security/modules/13-pki-operations/overview.en.md)
