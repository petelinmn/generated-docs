---
title: "Secrets management"
lang: en
track: infrastructure-security
kind: module
doc: overview
slug: 04-secrets-management
part: 1
levels: [1, 2, 3, 4]
tags: [secrets-management, vault, shamir-secret-sharing, envelope-encryption, dynamic-secrets, secret-rotation, secret-scanning, kms]
versions: "Python 3.14, cryptography 51; HashiCorp Vault (концепции / concepts)"
status: draft
updated: 2026-12-15
---

# Secrets management

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Secrets (passwords, API keys, certificates, tokens) must not be kept in code, images and unprotected variables. Secrets management is a store with encryption, access control and a log, issuing secrets to applications by identity, rotation, and where possible dynamic secrets with a short lifetime. A leak of a short-lived secret is nearly harmless.

## Key ideas

- A secret lives in a store, not in Git, an image or a shared chat.
- Access by the application's identity and a least-privilege policy.
- Envelope encryption: data is encrypted with a data key, which is wrapped by a master key.
- The master key is protected by splitting into shares (Shamir): k of n are needed.
- Dynamic secrets are created on request and expire.
- Rotation: a secret can be changed without downtime and code edits.
- Repository scanning catches accidentally committed secrets.

## Minimal example

```python
import secrets
print("secret length:", len(secrets.token_urlsafe(32)))
```

```text
secret length: 43
```

## When to use and when not to

- ✅ Any service with passwords, API keys, certificates.
- ✅ Several environments and teams: one access audit is needed.
- ❌ Keeping secrets in a repository, even "encrypted" with one shared key next to them.
- ❌ Long-lived shared keys without rotation.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | the store, access, envelope encryption, Shamir |
| [2. Advanced](advanced.en.md) | dynamic secrets, rotation, scanning |
| [3. Expert](expert.en.md) | Vault, gotchas, checklist, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: network security](../03-network-security/overview.en.md)
- [Next module: container security](../05-container-security/overview.en.md)
- [Cryptography: key management](../../../cryptography/modules/10-key-management/overview.en.md)
- [Application security: secrets](../../../application-security/modules/09-secrets-and-configuration/overview.en.md)
- [Identity: service authentication](../../../identity/modules/10-service-authentication/overview.en.md)
- [Track glossary](../../glossary.en.md)
