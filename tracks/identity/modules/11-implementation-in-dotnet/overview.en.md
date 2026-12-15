---
title: "Implementation in .NET"
lang: en
track: identity
kind: module
doc: overview
slug: 11-implementation-in-dotnet
part: 3
levels: [1, 2, 3, 4]
tags: [aspnet-core, jwt-bearer, authorization-policy, aspnet-core-identity, password-hasher, openid-connect-client, claims]
versions: ".NET 11, ASP.NET Core 11, Microsoft.AspNetCore.Authentication.JwtBearer 11.x"
status: draft
updated: 2026-12-15
---

# Implementation in .NET

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

In ASP.NET Core authentication and authorization are assembled from ready blocks: the JWT bearer handler verifies API tokens, the OpenID Connect handler with a cookie session signs users in through a provider, policies describe endpoint requirements, ASP.NET Core Identity stores users and passwords. What matters is the right middleware order, explicit token validation parameters and closed-by-default access.

## Key ideas

- `AddJwtBearer` + `TokenValidationParameters`: issuer, audience, key, algorithm, `ClockSkew`.
- The order: `UseAuthentication`, then `UseAuthorization`.
- 401 — not authenticated, 403 — no rights.
- Policies: `RequireAuthenticatedUser`, `RequireClaim`, `RequireRole` and custom requirements.
- `MapInboundClaims = false` and `NameClaimType`/`RoleClaimType` — consistent claim names.
- Sign-in through a provider: `AddOpenIdConnect` + `AddCookie`.
- ASP.NET Core Identity hashes passwords with PBKDF2 (the V3 format).

## Minimal example

```csharp
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("AdminOnly", p => p.RequireRole("admin"));
app.MapGet("/admin", () => "admin area").RequireAuthorization("AdminOnly");
```

```text
/admin, role user            403 Forbidden
/admin, role admin           200 OK
```

## When to use and when not to

- ✅ An API protected by provider tokens: JWT bearer.
- ✅ A web application with sign-in through a provider: OpenID Connect + a cookie.
- ✅ Your own users and passwords: ASP.NET Core Identity.
- ❌ Writing your own JWT verification and password storage.
- ❌ Leaving endpoints without a policy in an API that is meant to be closed.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | the pipeline, JWT bearer, policies |
| [2. Advanced](advanced.en.md) | the OIDC client, ASP.NET Core Identity |
| [3. Expert](expert.en.md) | configuration mistakes, checklist, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- - Previous module: [API and service authentication](../10-service-authentication/overview.en.md)
- - Theory: [Tokens and JWT](../04-tokens-and-jwt/overview.en.md), [OpenID Connect](../07-openid-connect/overview.en.md)
- - ASP.NET Core: [Authentication](../../../aspnet-core/modules/09-authentication/overview.en.md), [Authorization](../../../aspnet-core/modules/10-authorization/overview.en.md)
- - Passwords: [Cryptography · password storage](../../../cryptography/modules/04-password-storage/overview.en.md)
- - [Track glossary](../../glossary.en.md)
