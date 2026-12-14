---
title: "Authorization: basics"
lang: en
track: aspnet-core
kind: module
doc: basics
slug: 10-authorization
part: 2
tags: [aspnet-core, authorization, policies, access-control]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Authorization: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [authentication](../09-authentication/basics.en.md) · **Time:** ~1 h

## Why you need this

A signed-in user must not get everything: other people's orders and administration are closed by rules.

In the examples the user is set by headers. This is a teaching authentication scheme; in a real application a cookie or JWT takes its place.

## Roles and policies

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using Microsoft.AspNetCore.Authentication;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddAuthentication("Header").AddScheme<AuthenticationSchemeOptions, HeaderAuth>("Header", null);
builder.Services.AddAuthorizationBuilder().AddPolicy("Admin", p => p.RequireRole("admin"));
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/public", () => "public");
app.MapGet("/private", () => "private").RequireAuthorization();
app.MapGet("/admin", () => "admin").RequireAuthorization("Admin");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var (user, roles) in new[] { ((string?)null, ""), ("ann", ""), ("bob", "admin") })
{
    http.DefaultRequestHeaders.Clear();
    if (user is not null) { http.DefaultRequestHeaders.Add("X-User", user); http.DefaultRequestHeaders.Add("X-Roles", roles); }
    var codes = new List<int>();
    foreach (var path in new[] { "/public", "/private", "/admin" }) codes.Add((int)(await http.GetAsync(path)).StatusCode);
    Console.WriteLine($"{user ?? "anonymous"}: {string.Join(" ", codes)}");
}
await app.StopAsync();

// Teaching only: trusts headers. A real application validates a cookie or a token.
class HeaderAuth(Microsoft.Extensions.Options.IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, System.Text.Encodings.Web.UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue("X-User", out var user)) return Task.FromResult(AuthenticateResult.NoResult());
        var claims = new List<System.Security.Claims.Claim> { new(System.Security.Claims.ClaimTypes.Name, user.ToString()) };
        foreach (var role in Request.Headers["X-Roles"].ToString().Split(',', StringSplitOptions.RemoveEmptyEntries))
            claims.Add(new(System.Security.Claims.ClaimTypes.Role, role));
        foreach (var name in new[] { "level", "department" })
            if (Request.Headers.TryGetValue("X-" + name, out var value)) claims.Add(new(name, value.ToString()));
        var principal = new System.Security.Claims.ClaimsPrincipal(new System.Security.Claims.ClaimsIdentity(claims, Scheme.Name));
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(principal, Scheme.Name)));
    }
}
```

```text
anonymous: 200 401 401
ann: 200 200 403
bob: 200 200 200
```

An anonymous user gets `401`, a user without the role `403`.

## Attributes

On controllers the same is set by `[Authorize]`, `[Authorize(Policy = "Admin")]`, `[AllowAnonymous]`. An endpoint group accepts `RequireAuthorization()` for all of them at once.

## Beginner mistakes

- ❌ Considering an endpoint closed without an explicit rule.
- ❌ `if (user.IsInRole(...))` all over the code → ✅ named policies.
- ❌ Checking only a role where the owner of the object matters.

## Related materials

- [Access control](../../../application-security/modules/05-access-control/basics.en.md)

## Sources

- [ASP.NET Core: Introduction to authorization](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/introduction?view=aspnetcore-11.0)
- [ASP.NET Core: Policy-based authorization](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/policies?view=aspnetcore-11.0)
