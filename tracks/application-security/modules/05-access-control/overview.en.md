---
title: "Access control"
lang: en
track: application-security
kind: module
doc: overview
slug: 05-access-control
part: 1
levels: [1, 2, 3, 4]
tags: [security, application-security, authorization, idor, mass-assignment]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Access control

🌐 [Русский](overview.ru.md) · **English**

## In short

Authentication answers "who is this", authorization answers "may they do this". Broken access control comes first in OWASP Top 10:2025. The typical mistake is simple: the server checks that the user is signed in but not that the object belongs to them.

## Key ideas

- Permissions are checked on the server, on every request and for every object.
- Access is denied by default.
- A hidden button in the interface is not protection.
- An unguessable identifier does not replace a check.
- Do not bind the request body straight to a model with sensitive fields.
- Keep the rules in one place and cover them with tests.

## Minimal example

```python
orders = {1: ("alice", 10), 2: ("bob", 99)}

def get_order(user, order_id):
    owner, total = orders[order_id]
    return total if owner == user else None

print(get_order("alice", 1), get_order("alice", 2))
```

```text
10 None
```

## When to apply it and when not

- ✅ Whenever different users have different rights to data.
- ❌ Do not replace an object check with a role check: the "customer" role gives no right to someone else's order.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | authentication and authorization, IDOR, deny by default |
| [2. Advanced theory](advanced.en.md) | access models, fallback policy, mass assignment |
| [3. Expert theory](expert.en.md) | multitenancy, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn application-security 05-access-control level 5` |
| 6. Tests | not created yet — `/learn application-security 05-access-control level 6` |

## Related materials

- Prerequisites: [01 · Basics and threat modelling](../01-security-basics/overview.en.md), [04 · Cross-site requests](../04-cross-site-requests/overview.en.md)
- Sign-in and tokens: [JWT in ASP.NET Core](../../../csharp/recipes/jwt-auth/overview.en.md), [sign-in in FastAPI](../../../python/recipes/fastapi-auth/overview.en.md)
- Permissions in infrastructure: [RBAC in Kubernetes](../../../kubernetes/modules/10-namespaces-and-rbac/overview.en.md)
- Next step: [06 · SSRF](../06-ssrf/overview.en.md)
- ASP.NET Core: [Authorization](../../../aspnet-core/modules/10-authorization/overview.en.md)
- [Identity · Authentication and authorization](../../../identity/modules/01-authn-vs-authz/overview.en.md)
- [Identity · Authorization models](../../../identity/modules/05-authorization-models/overview.en.md)
- [Identity · Zero Trust and authorization at scale](../../../identity/modules/14-zero-trust-and-authz-at-scale/overview.en.md)
