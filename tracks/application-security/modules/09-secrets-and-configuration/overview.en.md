---
title: "Secrets and configuration"
lang: en
track: application-security
kind: module
doc: overview
slug: 09-secrets-and-configuration
part: 2
levels: [1, 2, 3, 4]
tags: [security, application-security, secrets, security-headers, misconfiguration]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Secrets and configuration

🌐 [Русский](overview.ru.md) · **English**

## In short

A secret is a password, key or token that grants access. It must not live in code, an image or a log. Security misconfiguration (A02 in OWASP Top 10:2025) means debugging left on, extra services and default values that stayed in production.

## Key ideas

- Secrets come from the environment or a secret store, not from the repository.
- A secret that reached git counts as leaked: replace it, do not just delete it.
- The best secret is the one that does not exist: managed identities and short-lived tokens.
- Do not show error details in production.
- Default settings must be safe.

## Minimal example

```python
import os

key = os.environ.get("API_KEY")
print("configured" if key else "API_KEY is not set")
```

If the variable is not set, the output is:

```text
API_KEY is not set
```

## When to apply it and when not

- ✅ Always: even a learning project's repository may become public.
- ❌ Do not treat environment variables as a store: the process and its children see them.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | where to keep secrets, leaks in git, error pages |
| [2. Advanced theory](advanced.en.md) | rotation, security headers, diagnostics without leaks |
| [3. Expert theory](expert.en.md) | header reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn application-security 09-secrets-and-configuration level 5` |
| 6. Tests | not created yet — `/learn application-security 09-secrets-and-configuration level 6` |

## Related materials

- Prerequisites: [01 · Basics and threat modelling](../01-security-basics/overview.en.md)
- Stores: [Key Vault and configuration in the cloud](../../../cloud/modules/11-secrets-and-configuration/overview.en.md), [secrets in CI/CD](../../../cicd/modules/06-secrets-and-environments/overview.en.md), [ConfigMap and Secret](../../../kubernetes/modules/07-config-and-secrets/overview.en.md)
- Encryption: [key management](../../../cryptography/overview.en.md)
- Next step: [10 · Dependencies and supply chain](../10-supply-chain/overview.en.md)
- [Git: basics](../../../git/modules/01-basics/overview.en.md) — why a secret stays in history
- Hooks against committing secrets: [Git: 10 · Hooks and attributes](../../../git/modules/10-hooks-and-attributes/overview.en.md)
- Removing a secret from Git history: [Git: 12 · Rewriting history](../../../git/modules/12-rewriting-history/overview.en.md)
- Commit signing and the supply chain: [Git: 15 · Signing and security](../../../git/modules/15-signing-and-security/overview.en.md)
- [Identity · API and service authentication](../../../identity/modules/10-service-authentication/overview.en.md)
- [Infrastructure security: secrets management](../../../infrastructure-security/modules/04-secrets-management/overview.en.md)
- C#: [DI, Options and Configuration catalog](../../../csharp/modules/13a-di-options-configuration-catalog/overview.en.md)
