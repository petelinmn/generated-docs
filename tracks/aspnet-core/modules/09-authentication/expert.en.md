---
title: "Authentication: expert"
lang: en
track: aspnet-core
kind: module
doc: expert
slug: 09-authentication
part: 2
tags: [aspnet-core, authentication, cookie, jwt, claims]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Authentication: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

The authentication middleware calls `AuthenticateAsync` of the default scheme and puts the result into `HttpContext.User`. A later denial turns into `ChallengeAsync` or `ForbidAsync` of the same scheme.

```mermaid
flowchart LR
    R[Request] --> A[AuthenticateAsync] --> U[HttpContext.User] --> Z{Authorization}
    Z -->|anonymous| C[Challenge 401 / redirect]
    Z -->|not allowed| F[Forbid 403]
    Z -->|ok| H[Handler]
```

## Reference

| Operation | What it does |
|---|---|
| Authenticate | restores the user from the request |
| Challenge | asks to identify |
| Forbid | reports a prohibition |
| SignIn / SignOut | issues or revokes the evidence (cookie) |

In .NET 11: Identity uses `TimeProvider`; `dotnet user-jwts create --file app.cs` works with single-file applications; an experimental package for binding a session to a device appeared; OpenID Connect checks `auth_time` when `max_age` is set.

## Gotchas

### The sub claim "disappeared"

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
#:package Microsoft.AspNetCore.Authentication.JwtBearer@11.0.1
// Direct reference lifts a vulnerable transitive version (NU1903).
#:package Microsoft.Bcl.Cryptography@11.0.1
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var key = new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(32));
builder.Services.AddAuthentication().AddJwtBearer(o => o.TokenValidationParameters = new TokenValidationParameters
{
    ValidIssuer = "shop-auth",
    ValidAudience = "shop-api",
    IssuerSigningKey = key,
    NameClaimType = "name",
});
builder.Services.AddAuthorization();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/sub", (ClaimsPrincipal user) =>
    $"sub={user.FindFirstValue("sub") ?? "null"} nameid={user.FindFirstValue(ClaimTypes.NameIdentifier) ?? "null"}").RequireAuthorization();

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
{
    Issuer = "shop-auth",
    Audience = "shop-api",
    Claims = new Dictionary<string, object> { ["sub"] = "42" },
    SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256),
});
http.DefaultRequestHeaders.Authorization = new("Bearer", token);
Console.WriteLine(await http.GetStringAsync("/sub"));
await app.StopAsync();
```

```text
sub=null nameid=42
```

By default short JWT names are renamed to the long .NET types. Turn it off with `MapInboundClaims = false`.

### An expired token is accepted

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
#:package Microsoft.AspNetCore.Authentication.JwtBearer@11.0.1
// Direct reference lifts a vulnerable transitive version (NU1903).
#:package Microsoft.Bcl.Cryptography@11.0.1
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var key = new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(32));
builder.Services.AddAuthentication().AddJwtBearer(o => o.TokenValidationParameters = new TokenValidationParameters
{
    ValidIssuer = "shop-auth",
    ValidAudience = "shop-api",
    IssuerSigningKey = key,
    NameClaimType = "name",
});
builder.Services.AddAuthorization();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/", () => "ok").RequireAuthorization();

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var minutes in new[] { 1, 10 })
{
    var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
    {
        Issuer = "shop-auth",
        Audience = "shop-api",
        NotBefore = DateTime.UtcNow.AddHours(-1),
        IssuedAt = DateTime.UtcNow.AddHours(-1),
        Expires = DateTime.UtcNow.AddMinutes(-minutes),
        SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256),
    });
    http.DefaultRequestHeaders.Authorization = new("Bearer", token);
    Console.WriteLine($"expired {minutes} min ago -> {(int)(await http.GetAsync("/")).StatusCode}");
}
await app.StopAsync();
```

```text
expired 1 min ago -> 200
expired 10 min ago -> 401
```

`ClockSkew` is 5 minutes by default: a tolerance for clocks that differ.

## Trade-offs and alternatives

- A cookie is easy to revoke together with a server session, a self-contained JWT is valid until it expires.
- Reference tokens need a request to the provider on every call, but are revoked immediately.
- ASP.NET Core Identity gives accounts and MFA, an external provider also takes away password storage.

## Interview questions

**1. Authentication and authorization?**

<details><summary>Answer</summary>

Who you are and what you may do.

</details>

**2. `401` and `403`?**

<details><summary>Answer</summary>

Not identified, and identified without rights.

</details>

**3. What is a claim?**

<details><summary>Answer</summary>

A statement about a subject: a type and a value.

</details>

**4. Is a JWT encrypted?**

<details><summary>Answer</summary>

An ordinary one (JWS) is only signed.

</details>

**5. What does an API check in a token?**

<details><summary>Answer</summary>

The signature, issuer, audience, lifetime.

</details>

**6. How do you revoke a JWT?**

<details><summary>Answer</summary>

A short lifetime, a revocation list or a key change; by itself it is not revoked.

</details>

**7. What is `ClockSkew`?**

<details><summary>Answer</summary>

A time tolerance, 5 minutes by default.

</details>

**8. Why `HttpOnly`?**

<details><summary>Answer</summary>

Scripts cannot read the cookie.

</details>

**9. Is CSRF protection needed with a bearer token in a header?**

<details><summary>Answer</summary>

A browser does not add such a header by itself, so classic CSRF does not work; with cookies protection is needed.

</details>

**10. Why did `FindFirstValue("sub")` return `null`?**

<details><summary>Answer</summary>

The claim names are renamed on receipt.

</details>

## Cheat sheet

| Task | Solution |
|---|---|
| web with a UI | `AddCookie` |
| API | `AddJwtBearer` |
| your own scheme | `AuthenticationHandler<T>` |
| sign in and out | `SignInAsync`, `SignOutAsync` |

## Related materials

- [API security](../../../application-security/modules/11-api-security/overview.en.md)

## Sources

- [ASP.NET Core: Policy schemes](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/policyschemes?view=aspnetcore-11.0)
- [RFC 8725: JWT Best Current Practices](https://www.rfc-editor.org/rfc/rfc8725)
