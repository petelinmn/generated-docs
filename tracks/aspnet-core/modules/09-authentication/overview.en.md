---
title: "Authentication"
lang: en
track: aspnet-core
kind: module
doc: overview
slug: 09-authentication
part: 2
levels: [1, 2, 3, 4]
tags: [aspnet-core, authentication, cookie, jwt, claims]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Authentication

🌐 [Русский](overview.ru.md) · **English**

## In short

Authentication answers the question "who are you". A scheme handler reads the evidence from the request (a cookie, a token, a key) and creates a `ClaimsPrincipal`, a set of statements about the user. What the user is allowed to do is decided by [authorization](../10-authorization/overview.en.md).

## Key ideas

- A scheme is a name plus a handler plus settings.
- The result is `HttpContext.User` with claims.
- Cookies for a browser, a bearer token for an API.
- Challenge means "identify yourself" (`401`), forbid means "not allowed" (`403`).
- You do not write your own cryptography and password storage: use Identity or an external provider.

## Minimal example

```csharp
builder.Services.AddAuthentication().AddCookie();
builder.Services.AddAuthorization();
app.MapGet("/me", (ClaimsPrincipal user) => user.Identity!.Name).RequireAuthorization();
```

## When to use it and when not

- ✅ A cookie for a web application with its own UI, JWT for an API with a separate token server.
- ❌ Do not issue tokens with a home-made server where a ready OpenID Connect provider fits.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | schemes, cookies, claims |
| [2. Advanced theory](advanced.en.md) | JWT bearer, your own handler, several schemes |
| [3. Expert theory](expert.en.md) | the five scheme operations, JWT gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn aspnet-core 09-authentication level 5` |
| 6. Tests | not created yet — `/learn aspnet-core 09-authentication level 6` |

## Related materials

- Prerequisites: [02 · Middleware](../02-middleware/overview.en.md)
- Recipe: [JWT authentication](../../../csharp/recipes/jwt-auth/overview.en.md)
- Security: [basics](../../../application-security/modules/01-security-basics/overview.en.md), [CSRF and cookies](../../../application-security/modules/04-cross-site-requests/overview.en.md)
- Next step: [10 · Authorization](../10-authorization/overview.en.md)
- [Identity · Sessions and cookies](../../../identity/modules/03-sessions-and-cookies/overview.en.md)
- [Identity · Passwords and MFA](../../../identity/modules/02-passwords-and-mfa/overview.en.md)
- [Identity · Tokens and JWT](../../../identity/modules/04-tokens-and-jwt/overview.en.md)
- [Identity · OAuth 2.0](../../../identity/modules/06-oauth2/overview.en.md)
- [Identity · OpenID Connect](../../../identity/modules/07-openid-connect/overview.en.md)
- [Identity · Implementation in .NET](../../../identity/modules/11-implementation-in-dotnet/overview.en.md)
