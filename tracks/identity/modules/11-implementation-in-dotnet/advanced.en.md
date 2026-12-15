---
title: "Implementation in .NET: advanced"
lang: en
track: identity
kind: module
doc: advanced
slug: 11-implementation-in-dotnet
part: 3
tags: [aspnet-core, jwt-bearer, authorization-policy, aspnet-core-identity, password-hasher, openid-connect-client, claims]
versions: ".NET 11, ASP.NET Core 11, Microsoft.AspNetCore.Authentication.JwtBearer 11.x"
status: draft
updated: 2026-12-15
---

# Implementation in .NET: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Closed by default

A useful practice: set a `FallbackPolicy` requiring an authenticated user for all endpoints and mark open ones with `AllowAnonymous`. Then a forgotten endpoint does not end up public.

```csharp
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());
```

## Checking object ownership

A role policy answers "may it at all", not "may it on this object". Ownership is checked in the data query (a filter by owner) or by resource authorization: a handler receives the resource and the user ([authorization models](../05-authorization-models/advanced.en.md)).

## Custom requirements

If the built-in `RequireClaim`/`RequireRole` are not enough, one writes an `IAuthorizationRequirement` and an `AuthorizationHandler<T>` with logic (time, attributes, ownership). Policies are tested separately from endpoints.

## Provider keys

With a real provider's tokens `Authority` sets the issuer, keys are loaded from its metadata and refreshed on rotation ([providers](../08-identity-providers/advanced.en.md)). The static `IssuerSigningKey` from the example is fit for tests.

## Testing

Endpoints are tested with `TestServer`/`WebApplicationFactory` and test tokens, as in the example; do not disable authentication in tests — check 401/403 ([ASP.NET Core](../../../aspnet-core/overview.en.md)).

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).
- [ASP.NET Core · authorization](../../../aspnet-core/modules/10-authorization/advanced.en.md).

## Sources

- [ASP.NET Core: JWT bearer authentication](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/)
- [ASP.NET Core: Policy-based authorization](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/policies)
- [ASP.NET Core: Introduction to Identity](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity)
- [PasswordHasher source (aspnetcore)](https://github.com/dotnet/aspnetcore/blob/main/src/Identity/Extensions.Core/src/PasswordHasher.cs)
