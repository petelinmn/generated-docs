---
title: "Authentication: advanced"
lang: en
track: aspnet-core
kind: module
doc: advanced
slug: 09-authentication
part: 2
tags: [aspnet-core, authentication, cookie, jwt, claims]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Authentication: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## JWT bearer

An API usually receives a signed token in the `Authorization: Bearer …` header. The handler checks the signature, issuer, audience and lifetime:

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

app.MapGet("/me", (ClaimsPrincipal user) => $"I am {user.Identity!.Name}").RequireAuthorization();

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine((int)(await http.GetAsync("/me")).StatusCode);
http.DefaultRequestHeaders.Authorization = new("Bearer", Issue("shop-api"));
Console.WriteLine(await http.GetStringAsync("/me"));
http.DefaultRequestHeaders.Authorization = new("Bearer", Issue("other-api"));
Console.WriteLine((int)(await http.GetAsync("/me")).StatusCode);
await app.StopAsync();

string Issue(string audience) => new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
{
    Issuer = "shop-auth",
    Audience = audience,
    Subject = new ClaimsIdentity([new Claim("sub", "42"), new Claim("name", "ann")]),
    Expires = DateTime.UtcNow.AddMinutes(5),
    SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256),
});
```

```text
401
I am ann
401
```

The second `#:package` directive lifts a transitive dependency with a known vulnerability; you do the same in a project when the build warns with `NU1903`.

Here the key is random and lives in memory: the application both issues and checks the token. In a real system a provider issues the tokens, and the API sets only `Authority` and `Audience`; the public keys are downloaded automatically. For development there is `dotnet user-jwts`.

## Your own scheme handler

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddAuthentication("ApiKey").AddScheme<AuthenticationSchemeOptions, ApiKeyHandler>("ApiKey", null);
builder.Services.AddAuthorization();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/me", (ClaimsPrincipal user) => user.Identity!.Name).RequireAuthorization();

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine((int)(await http.GetAsync("/me")).StatusCode);
http.DefaultRequestHeaders.Add("X-Api-Key", "demo-key");
Console.WriteLine(await http.GetStringAsync("/me"));
await app.StopAsync();

class ApiKeyHandler(Microsoft.Extensions.Options.IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, System.Text.Encodings.Web.UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue("X-Api-Key", out var key)) return Task.FromResult(AuthenticateResult.NoResult());
        if (key != "demo-key") return Task.FromResult(AuthenticateResult.Fail("Unknown key"));
        var identity = new ClaimsIdentity([new Claim(ClaimTypes.Name, "service-a")], Scheme.Name);
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme.Name)));
    }
}
```

```text
401
service-a
```

Real keys are stored as hashes and compared in constant time.

## Several schemes

When there are several schemes, set the default one or name the needed one in an authorization policy (`AuthenticationSchemes`). Cookies for pages and JWT for the API in one application is a common situation.

## Best practices

- Cookies: `HttpOnly`, `Secure`, `SameSite`, a limited lifetime.
- Short access tokens, renewal with a refresh token.
- Always check the issuer and the audience.

## Common mistakes

- ❌ A signing secret in `appsettings.json` in the repository.
- ❌ A token in `localStorage`, available to scripts → ✅ a cookie with `HttpOnly` (the BFF pattern).
- ❌ Considering a JWT encrypted: an ordinary JWT can be read by anyone.

## Related materials

- [Recipe: JWT authentication](../../../csharp/recipes/jwt-auth/basics.en.md)

## Sources

- [ASP.NET Core: Configure JWT bearer authentication](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/configure-jwt-bearer-authentication?view=aspnetcore-11.0)
- [ASP.NET Core: dotnet user-jwts](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/jwt-authn?view=aspnetcore-11.0)
