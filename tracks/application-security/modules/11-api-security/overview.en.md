---
title: "API security"
lang: en
track: application-security
kind: module
doc: overview
slug: 11-api-security
part: 3
levels: [1, 2, 3, 4]
tags: [security, application-security, api-security, rate-limiting, owasp]
versions: ".NET 11, OWASP API Security Top 10 2023"
status: draft
updated: 2026-12-14
---

# API security

🌐 [Русский](overview.ru.md) · **English**

## In short

An API hands out data and actions directly: there is no interface that "would not show the button". The main risks are access to other people's objects and fields, missing limits and forgotten versions. There is a separate list for this, OWASP API Security Top 10.

## Key ideas

- Permissions are checked per object, per field and per function.
- Every resource is limited: rate, page size, body, time.
- Return only the fields that are needed.
- Know all your endpoints and versions.
- Answers of third-party APIs cannot be trusted either.

## Minimal example

```python
def page_size(requested):
    return max(1, min(requested or 20, 100))

print(page_size(1000000), page_size(-5), page_size(None))
```

```text
100 1 20
```

## When to apply it and when not

- ✅ For public and internal APIs.
- ❌ Do not treat an API as closed because "nobody knows" its address.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | how an API differs from a website, object and field permissions |
| [2. Advanced theory](advanced.en.md) | limits, inventory, third-party APIs |
| [3. Expert theory](expert.en.md) | GraphQL and gRPC, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn application-security 11-api-security level 5` |
| 6. Tests | not created yet — `/learn application-security 11-api-security level 6` |

## Related materials

- Prerequisites: [05 · Access control](../05-access-control/overview.en.md), [06 · SSRF](../06-ssrf/overview.en.md)
- Design: [API design](../../../system-design/modules/05-api-design/overview.en.md), [REST](../../../software-design/modules/15-rest-architecture/overview.en.md)
- Limits: [rate limiting in ASP.NET Core](../../../csharp/recipes/rate-limiting/overview.en.md), [distributed rate limiter](../../../system-design/recipes/distributed-rate-limiter/overview.en.md)
- Next step: [12 · Business logic and races](../12-business-logic-and-races/overview.en.md)
- [Identity · Tokens and JWT](../../../identity/modules/04-tokens-and-jwt/overview.en.md)
- [Identity · OAuth 2.0](../../../identity/modules/06-oauth2/overview.en.md)
- [Identity · API and service authentication](../../../identity/modules/10-service-authentication/overview.en.md)
- [08 · Authentication and authorization (FastAPI)](../../../fastapi/modules/08-security/overview.en.md)
- From the API design side: [REST API · Security](../../../rest/modules/10-security/overview.en.md)
