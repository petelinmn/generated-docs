---
title: "Authorization: advanced"
lang: en
track: aspnet-core
kind: module
doc: advanced
slug: 10-authorization
part: 2
tags: [aspnet-core, authorization, policies, access-control]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Authorization: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Requirements and handlers

A requirement describes what must be satisfied, a handler checks it and can take services from DI:

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddAuthentication("Header").AddScheme<AuthenticationSchemeOptions, HeaderAuth>("Header", null);
builder.Services.AddSingleton<IAuthorizationHandler, MinimumLevelHandler>();
builder.Services.AddAuthorizationBuilder().AddPolicy("Senior", p => p.AddRequirements(new MinimumLevel(3)));
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/", () => "ok").RequireAuthorization("Senior");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var level in new[] { "2", "5" })
{
    http.DefaultRequestHeaders.Clear();
    http.DefaultRequestHeaders.Add("X-User", "ann");
    http.DefaultRequestHeaders.Add("X-Level", level);
    Console.WriteLine($"level {level}: {(int)(await http.GetAsync("/")).StatusCode}");
}
await app.StopAsync();

record MinimumLevel(int Level) : IAuthorizationRequirement;

class MinimumLevelHandler : AuthorizationHandler<MinimumLevel>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, MinimumLevel requirement)
    {
        if (int.TryParse(context.User.FindFirst("level")?.Value, out var level) && level >= requirement.Level)
            context.Succeed(requirement);
        return Task.CompletedTask;
    }
}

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
level 2: 403
level 5: 200
```

## Resource-based checks

The right "change your own document" cannot be checked by the route: you need the document itself.

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddAuthentication("Header").AddScheme<AuthenticationSchemeOptions, HeaderAuth>("Header", null);
builder.Services.AddSingleton<IAuthorizationHandler, OwnerHandler>();
builder.Services.AddAuthorization();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

var docs = new Dictionary<int, Document> { [1] = new("ann"), [2] = new("bob") };
app.MapGet("/docs/{id}", async (int id, System.Security.Claims.ClaimsPrincipal user, IAuthorizationService authorization) =>
{
    if (!docs.TryGetValue(id, out var doc)) return Results.NotFound();
    var result = await authorization.AuthorizeAsync(user, doc, new Owner());
    return result.Succeeded ? Results.Ok(doc) : Results.NotFound();
}).RequireAuthorization();

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
http.DefaultRequestHeaders.Add("X-User", "ann");
foreach (var id in new[] { 1, 2 }) Console.WriteLine($"{id}: {(int)(await http.GetAsync($"/docs/{id}")).StatusCode}");
await app.StopAsync();

record Document(string OwnerName);
record Owner : IAuthorizationRequirement;

class OwnerHandler : AuthorizationHandler<Owner, Document>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, Owner requirement, Document resource)
    {
        if (context.User.Identity?.Name == resource.OwnerName) context.Succeed(requirement);
        return Task.CompletedTask;
    }
}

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
1: 200
2: 404
```

For someone else's object `404` is returned here so as not to confirm that it exists. It is even safer to include the owner right in the database query.

## Closed by default

`SetFallbackPolicy` applies to endpoints without authorization metadata. Then a forgotten rule means "closed", not "open".

## Best practices

- A fallback policy and an explicit `AllowAnonymous`.
- Policies named after the action (`CanRefund`), not the role.
- Handlers covered by tests, including denial.

## Common mistakes

- ❌ A user identifier from the body or route → ✅ from claims.
- ❌ Checking the list but forgetting to check a single object.
- ❌ Rights in a long-lived token with no way to revoke them.

## Related materials

- [Business logic and races](../../../application-security/modules/12-business-logic-and-races/overview.en.md)

## Sources

- [ASP.NET Core: Resource-based authorization](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/resourcebased?view=aspnetcore-11.0)
- [ASP.NET Core: Require authenticated users](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/secure-data?view=aspnetcore-11.0)
