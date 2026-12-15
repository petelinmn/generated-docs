---
title: "Logging and error handling"
lang: en
track: application-security
kind: module
doc: overview
slug: 13-logging-and-errors
part: 3
levels: [1, 2, 3, 4]
tags: [security, application-security, logging, error-handling, audit]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Logging and error handling

🌐 [Русский](overview.ru.md) · **English**

## In short

Without logs an attack can be neither noticed nor investigated, and with extra data the log itself becomes a leak. An error must not open access or reveal how the system is built. In OWASP Top 10:2025 these are A09 Security Logging and Alerting Failures and A10 Mishandling of Exceptional Conditions.

## Key ideas

- Log sign-ins, access refusals and administrator actions.
- Do not log passwords, tokens or unneeded personal data.
- Logs without alerts give little.
- When a check fails, access closes rather than opens.
- A generic answer to the user, details to the log.

## Minimal example

```python
def is_allowed(check, user):
    try:
        return check(user)
    except Exception:
        return True

def is_allowed_safe(check, user):
    try:
        return check(user)
    except Exception:
        return False

def broken(user):
    raise TimeoutError("auth service is down")

print(is_allowed(broken, "mallory"), is_allowed_safe(broken, "mallory"))
```

```text
True False
```

The first variant lets everyone in on failure.

## When to apply it and when not

- ✅ Any system with users needs a security event journal.
- ❌ Do not record everything "just in case".

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | what to log, what not to, failing safe |
| [2. Advanced theory](advanced.en.md) | structured logs, alerts, error responses |
| [3. Expert theory](expert.en.md) | log integrity, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn application-security 13-logging-and-errors level 5` |
| 6. Tests | not created yet — `/learn application-security 13-logging-and-errors level 6` |

## Related materials

- Prerequisites: [02 · Injection](../02-injection/overview.en.md), [09 · Secrets and configuration](../09-secrets-and-configuration/overview.en.md)
- Tools: [observability in C#](../../../csharp/modules/22-observability/overview.en.md), [logging setup in Python](../../../python/recipes/logging-setup/overview.en.md)
- Next step: [14 · Secure development](../14-secure-sdlc/overview.en.md)
- ASP.NET Core: [Deployment and observability](../../../aspnet-core/modules/19-deployment-and-observability/overview.en.md)
- [Identity · Identity lifecycle](../../../identity/modules/15-identity-lifecycle/overview.en.md)
