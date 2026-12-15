---
title: "Authorization"
lang: en
track: aspnet-core
kind: module
doc: overview
slug: 10-authorization
part: 2
levels: [1, 2, 3, 4]
tags: [aspnet-core, authorization, policies, access-control]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Authorization

🌐 [Русский](overview.ru.md) · **English**

## In short

Authorization decides whether an already identified user may perform an action. In ASP.NET Core these are policies made of requirements, checked on an endpoint or in code when the decision depends on a particular object.

## Key ideas

- By default an endpoint is open to everyone.
- A role is the simple case; a policy expresses any rule.
- The right to a particular object is checked after it is loaded.
- The fallback policy closes everything that is not explicitly opened.
- An anonymous user gets `401`, an insufficiently entitled one `403`.

## Minimal example

```csharp
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("CanRefund", p => p.RequireRole("manager").RequireClaim("department", "sales"));

app.MapPost("/refunds", Refund).RequireAuthorization("CanRefund");
```

## When to use it and when not

- ✅ Policies on endpoints and an owner check in the handler.
- ❌ Do not hide a button in the UI instead of a check on the server.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | RequireAuthorization, roles, policies |
| [2. Advanced theory](advanced.en.md) | requirements and handlers, resource checks, fallback policy |
| [3. Expert theory](expert.en.md) | how rules combine, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn aspnet-core 10-authorization level 5` |
| 6. Tests | not created yet — `/learn aspnet-core 10-authorization level 6` |

## Related materials

- Prerequisites: [09 · Authentication](../09-authentication/overview.en.md)
- Security: [access control](../../../application-security/modules/05-access-control/overview.en.md)
- Next step: [11 · OpenAPI and versioning](../11-openapi-and-versioning/overview.en.md)
- [Identity · Authentication and authorization](../../../identity/modules/01-authn-vs-authz/overview.en.md)
- [Identity · Authorization models](../../../identity/modules/05-authorization-models/overview.en.md)
- [Identity · Implementation in .NET](../../../identity/modules/11-implementation-in-dotnet/overview.en.md)
