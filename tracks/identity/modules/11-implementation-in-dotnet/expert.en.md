---
title: "Implementation in .NET: expert"
lang: en
track: identity
kind: module
doc: expert
slug: 11-implementation-in-dotnet
part: 3
tags: [aspnet-core, jwt-bearer, authorization-policy, aspnet-core-identity, password-hasher, openid-connect-client, claims]
versions: ".NET 11, ASP.NET Core 11, Microsoft.AspNetCore.Authentication.JwtBearer 11.x"
status: draft
updated: 2026-12-15
---

# Implementation in .NET: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**The pipeline.** `UseAuthentication` builds a `ClaimsPrincipal` from the request (the scheme handler reads the `Authorization` header, verifies the token); `UseAuthorization` applies the endpoint's requirements. The order is mandatory: authentication before authorization. No authentication → the call is rejected as `401` (challenge); authenticated but failing the policy → `403` (forbid). Verified by running.

**Claim mapping.** By default the JWT handler renames incoming claims into .NET types (`sub` → a long URI). `MapInboundClaims = false` keeps the names from the token; then set `NameClaimType`/`RoleClaimType`, otherwise `Identity.Name` and `RequireRole` will not find values. Verified: with `NameClaimType = "sub"` `/me` answered `hello ada`.

**Policies.** A requirement + a handler; ready-made — `RequireAuthenticatedUser`, `RequireClaim`, `RequireRole`. An endpoint without an attribute is open to all (verified: `/public`).

**ASP.NET Core Identity.** Stores users, passwords and roles in a store; the V3 `PasswordHasher` — PBKDF2 (HMAC-SHA512) with a salt and the iteration count inside the hash. Verified: the format marker `1`, `100000` iterations, 61 bytes (a 13-byte header + a 16-byte salt + a 32-byte key). A wrong password → `Failed`.

**The OpenID Connect client.** The handler creates `state`/`nonce`, uses PKCE, verifies the ID token and creates the application's cookie session ([OpenID Connect](../07-openid-connect/expert.en.md)).

> ⚠️ Verify: the OpenID Connect client snippet was not run (a working provider is needed; there is no Docker in this environment). Check the option names against the ASP.NET Core documentation.

## Reference

| Task | Tool |
|---|---|
| verifying a JWT | `AddJwtBearer` + `TokenValidationParameters` |
| user sign-in through a provider | `AddOpenIdConnect` + `AddCookie` |
| an endpoint requirement | `RequireAuthorization("Policy")` |
| a role / claim | `RequireRole`, `RequireClaim` |
| passwords | `PasswordHasher<TUser>` / ASP.NET Core Identity |
| claim names | `MapInboundClaims = false`, `NameClaimType`, `RoleClaimType` |

## Gotchas

### Gotcha 1. Middleware order

`UseAuthorization` before `UseAuthentication` will not see the user; all requests with requirements get a refusal.

### Gotcha 2. Renamed claims

Without `MapInboundClaims = false` `sub`/`role` become long URIs and `RequireRole("admin")` does not work without configuration.

### Gotcha 3. 401 versus 403

No or invalid token → 401; a valid token without rights → 403 (verified: `/orders, no scope 403`).

### Gotcha 4. `ValidAudience` forgotten

Without checking the recipient a token for another service is accepted; verified: `wrong audience 401`.

### Gotcha 5. An endpoint without a policy

If `RequireAuthorization` is not set, the endpoint is open; set a default policy (`FallbackPolicy`) for an API closed by default.

### Gotcha 6. A client secret in code

Secrets come from configuration and a secrets store, not from the repository.

## Code review checklist

- [ ] Authentication is wired before authorization; the scheme and policies are explicit.
- [ ] The issuer, audience, lifetime and algorithm (allow-list) are verified; `ClockSkew` is set.
- [ ] Claim names are consistent (`NameClaimType`, `RoleClaimType`).
- [ ] Access is closed by default (`FallbackPolicy`), open endpoints are marked explicitly.
- [ ] Object ownership is checked in code/the query, not only roles.
- [ ] Secrets from configuration; cookies are `Secure`, `HttpOnly`, `SameSite`.
- [ ] Passwords — `PasswordHasher`/Identity, not custom hashes.

## Interview questions

**1. In what order are authentication and authorization wired?**

<details><summary>Answer</summary>

`UseAuthentication`, then `UseAuthorization`.

</details>

**2. When is it 401 and when 403?**

<details><summary>Answer</summary>

401 — not authenticated or the token is invalid; 403 — authenticated but no rights.

</details>

**3. (Trick) (Trick) Why does `RequireRole("admin")` not work with a valid token with `role: admin`?**

<details><summary>Answer</summary>

Because of claim renaming or a wrong `RoleClaimType`; set `MapInboundClaims = false` and `RoleClaimType = "role"`.

</details>

**4. How to close an API by default?**

<details><summary>Answer</summary>

A `FallbackPolicy` with `RequireAuthenticatedUser`, open endpoints — `AllowAnonymous`.

</details>

**5. How is a policy better than a role check in code?**

<details><summary>Answer</summary>

The requirements are in one place, reusable, testable; handlers with logic can be added.

</details>

**6. How does ASP.NET Core Identity store a password?**

<details><summary>Answer</summary>

A PBKDF2 (HMAC-SHA512) hash with a salt and the iteration count in the V3 format; verified: 100000 iterations.

</details>

**7. (Trick) (Trick) What does the default `ClockSkew` give?**

<details><summary>Answer</summary>

Five minutes of tolerance on the token lifetime; set it explicitly.

</details>

**8. How does an application sign in through an OIDC provider?**

<details><summary>Answer</summary>

The OIDC handler + a cookie session: code + PKCE, ID token verification, creating a cookie.

</details>

**9. Where to keep the client secret?**

<details><summary>Answer</summary>

In configuration/a secrets store, not in code.

</details>

**10. (Trick) (Trick) Is `[Authorize(Roles="editor")]` enough to change a document?**

<details><summary>Answer</summary>

No: object ownership must be checked (IDOR).

</details>

## Cheat sheet

```text
AddAuthentication → AddJwtBearer(TokenValidationParameters)
UseAuthentication → UseAuthorization
401: no/invalid token   403: no rights
MapInboundClaims=false + NameClaimType/RoleClaimType
FallbackPolicy: closed by default
```

## Related materials

- [Advanced](advanced.en.md), [ASP.NET Core · authentication](../../../aspnet-core/modules/09-authentication/expert.en.md), [authorization](../../../aspnet-core/modules/10-authorization/expert.en.md)

## Sources

- [ASP.NET Core: JWT bearer authentication](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/)
- [ASP.NET Core: Policy-based authorization](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/policies)
- [ASP.NET Core: Introduction to Identity](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity)
- [PasswordHasher source (aspnetcore)](https://github.com/dotnet/aspnetcore/blob/main/src/Identity/Extensions.Core/src/PasswordHasher.cs)
