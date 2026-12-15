---
title: "Implementation in .NET: basics"
lang: en
track: identity
kind: module
doc: basics
slug: 11-implementation-in-dotnet
part: 3
tags: [aspnet-core, jwt-bearer, authorization-policy, aspnet-core-identity, password-hasher, openid-connect-client, claims]
versions: ".NET 11, ASP.NET Core 11, Microsoft.AspNetCore.Authentication.JwtBearer 11.x"
status: draft
updated: 2026-12-15
---

# Implementation in .NET: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [tokens and JWT](../04-tokens-and-jwt/basics.en.md), [authorization models](../05-authorization-models/basics.en.md), [ASP.NET Core · authentication](../../../aspnet-core/modules/09-authentication/basics.en.md) · **Time:** ~2 h

## Verifying JWT in an API

Verified by running (ASP.NET Core 11, `TestServer`): an API closed by tokens.

```csharp
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.MapInboundClaims = false;                                  // keep "sub", "role" as they are in the token
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = "https://id.example", ValidAudience = "orders-api", IssuerSigningKey = key,
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            ClockSkew = TimeSpan.FromSeconds(30), RoleClaimType = "role", NameClaimType = "sub",
        };
    });
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("CanWrite", p => p.RequireAuthenticatedUser().RequireClaim("scope", "orders:write"))
    .AddPolicy("AdminOnly", p => p.RequireRole("admin"));
```

- the issuer, audience, key and algorithm (an allow-list) are verified, `ClockSkew` is 30 seconds;
- `MapInboundClaims = false` keeps the claim names as in the token, and `NameClaimType`/`RoleClaimType` say which claims to treat as the name and the role;
- policies describe the requirements: `CanWrite` — the claim `scope=orders:write`, `AdminOnly` — a role.

## The pipeline and endpoints

```csharp
app.UseAuthentication();
app.UseAuthorization();
app.MapGet("/public", () => "public");
app.MapGet("/me", (ClaimsPrincipal u) => $"hello {u.Identity!.Name}").RequireAuthorization();
app.MapPost("/orders", () => "created").RequireAuthorization("CanWrite");
app.MapGet("/admin", () => "admin area").RequireAuthorization("AdminOnly");
```

Requests with different tokens:

```text
public, no token             200 OK
/me, no token                401 Unauthorized
/me, valid token             200 OK
/me, wrong audience          401 Unauthorized
/me, expired                 401 Unauthorized
/orders, no scope            403 Forbidden
/orders, scope orders:write  200 OK
/admin, role user            403 Forbidden
/admin, role admin           200 OK
me body: hello ada
```

- no token or an invalid one (another audience, expired) → **401**;
- a valid token but no rights → **403**;
- an endpoint without requirements is open (`/public`).

## Signing users in through a provider

For a web application with users the OpenID Connect handler and a cookie session are used: after sign-in the application creates its own session ([OpenID Connect](../07-openid-connect/basics.en.md), [sessions](../03-sessions-and-cookies/basics.en.md)).

```csharp
builder.Services.AddAuthentication(o =>
    {
        o.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;          // the app's own session
        o.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;        // sign-in goes to the provider
    })
    .AddCookie(o => { o.Cookie.Name = "__Host-app"; o.Cookie.SecurePolicy = CookieSecurePolicy.Always; })
    .AddOpenIdConnect(o =>
    {
        o.Authority = "https://id.example/realms/learn";     // issuer; discovery is read from it
        o.ClientId = "web-app";
        o.ClientSecret = builder.Configuration["Oidc:ClientSecret"];   // from configuration, not from code
        o.ResponseType = "code";                              // authorization code flow
        o.UsePkce = true;
        o.Scope.Add("profile");                               // "openid" is added by the handler
        o.SaveTokens = false;                                 // do not keep tokens in the cookie unless needed
    });
```

> ⚠️ Verify: the OpenID Connect client snippet was not run (a working provider is needed; there is no Docker in this environment). Check the option names against the ASP.NET Core documentation.

## ASP.NET Core Identity and passwords

Identity stores users, passwords and roles. Hashing is `PasswordHasher`; verified by running:

```csharp
var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<string>();
var hash = hasher.HashPassword("ada", "correct horse battery staple");
var raw = Convert.FromBase64String(hash);
Console.WriteLine($"format marker: {raw[0]} | iterations: {System.Buffers.Binary.BinaryPrimitives.ReadUInt32BigEndian(raw.AsSpan(5, 4))} | bytes: {raw.Length}");
Console.WriteLine("verify ok: " + hasher.VerifyHashedPassword("ada", hash, "correct horse battery staple"));
Console.WriteLine("verify bad: " + hasher.VerifyHashedPassword("ada", hash, "wrong"));
```

```text
format marker: 1 | iterations: 100000 | bytes: 61
verify ok: Success
verify bad: Failed
```

The V3 format: the marker `1`, the iteration count inside the hash (100000), the salt and the key; when parameters change old hashes remain verifiable.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).
- [ASP.NET Core · authentication](../../../aspnet-core/modules/09-authentication/basics.en.md).

## Sources

- [ASP.NET Core: JWT bearer authentication](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/)
- [ASP.NET Core: Policy-based authorization](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/policies)
- [ASP.NET Core: Introduction to Identity](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity)
- [PasswordHasher source (aspnetcore)](https://github.com/dotnet/aspnetcore/blob/main/src/Identity/Extensions.Core/src/PasswordHasher.cs)
