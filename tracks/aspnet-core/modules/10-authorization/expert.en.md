---
title: "Authorization: expert"
lang: en
track: aspnet-core
kind: module
doc: expert
slug: 10-authorization
part: 2
tags: [aspnet-core, authorization, policies, access-control]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Authorization: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

`UseAuthorization` takes the metadata of the selected endpoint, combines it into one policy, authenticates with the needed schemes and calls `IAuthorizationService`. That service runs all handlers and checks that every requirement is met and nobody called `Fail`.

```mermaid
flowchart LR
    E[Endpoint metadata] --> C[Combined policy] --> H[All handlers] --> R{all requirements met and no Fail?}
    R -->|yes| OK[Run endpoint]
    R -->|no| D[Challenge or Forbid]
```

## Reference

| Rule | How it combines |
|---|---|
| several `[Authorize]` | AND |
| `Roles = "a,b"` | OR |
| several requirements in a policy | AND |
| several handlers of one requirement | OR |
| `context.Fail()` | always forbids |
| `AllowAnonymous` | cancels all requirements |

`IAuthorizationPolicyProvider` builds policies on the fly by name. `IAuthorizationMiddlewareResultHandler` changes the response on denial. In .NET 11 attributes with `IAuthorizationRequirementData` work on controllers, SignalR hubs and in Blazor `AuthorizeView`, and `AuthorizationPolicy.CombineAsync` for a set of metadata appeared.

## Gotchas

### AllowAnonymous is stronger than Authorize

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddAuthentication("Header").AddScheme<AuthenticationSchemeOptions, HeaderAuth>("Header", null);
builder.Services.AddAuthorization();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

var open = app.MapGroup("/api").AllowAnonymous();
open.MapGet("/secret", [Authorize(Roles = "admin")] () => "secret");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine((int)(await http.GetAsync("/api/secret")).StatusCode);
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
200
```

`AllowAnonymous` on the group opened an endpoint marked `[Authorize]`. An analyzer warns about similar cases in controllers, but do not rely on it.

### One handler allowed, another forbade

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddAuthentication("Header").AddScheme<AuthenticationSchemeOptions, HeaderAuth>("Header", null);
builder.Services.AddSingleton<IAuthorizationHandler, Allow>();
builder.Services.AddSingleton<IAuthorizationHandler, Blocklist>();
builder.Services.AddAuthorizationBuilder().AddPolicy("P", p => p.AddRequirements(new Entry()));
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/", () => "ok").RequireAuthorization("P");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var user in new[] { "ann", "mallory" })
{
    http.DefaultRequestHeaders.Clear();
    http.DefaultRequestHeaders.Add("X-User", user);
    Console.WriteLine($"{user}: {(int)(await http.GetAsync("/")).StatusCode}");
}
await app.StopAsync();

record Entry : IAuthorizationRequirement;

class Allow : AuthorizationHandler<Entry>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, Entry requirement)
    {
        context.Succeed(requirement);
        return Task.CompletedTask;
    }
}

class Blocklist : AuthorizationHandler<Entry>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, Entry requirement)
    {
        if (context.User.Identity?.Name == "mallory") context.Fail();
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
ann: 200
mallory: 403
```

## Trade-offs and alternatives

- Roles are simple but multiply quickly; permissions in claims are more flexible.
- Rights in a token need no database query but are stale until it expires.
- Complex models (ReBAC, ABAC) are moved to an external authorization service.

## Interview questions

**1. Role or policy?**

<details><summary>Answer</summary>

A role is one kind of requirement; a policy combines any of them.

</details>

**2. What do an anonymous user and a signed-in one without rights get?**

<details><summary>Answer</summary>

`401` and `403`.

</details>

**3. How do you check the owner of an object?**

<details><summary>Answer</summary>

Load the object and call `IAuthorizationService` with the resource.

</details>

**4. What is IDOR?**

<details><summary>Answer</summary>

Access to someone else's object by substituting an identifier.

</details>

**5. Why a fallback policy?**

<details><summary>Answer</summary>

To close everything where a rule was forgotten.

</details>

**6. Which is stronger: `Fail` or `Succeed`?**

<details><summary>Answer</summary>

`Fail`.

</details>

**7. `[Authorize(Roles="a")]` twice with different roles?**

<details><summary>Answer</summary>

Both are needed.

</details>

**8. Where are rights checked: in the UI or on the server?**

<details><summary>Answer</summary>

On the server; the UI is only for convenience.

</details>

**9. How do you create policies with a parameter?**

<details><summary>Answer</summary>

With your own `IAuthorizationPolicyProvider` or an attribute with `IAuthorizationRequirementData`.

</details>

**10. Why is `404` sometimes returned instead of `403`?**

<details><summary>Answer</summary>

So as not to disclose that the object exists.

</details>

## Cheat sheet

| Task | Solution |
|---|---|
| signed-in users only | `RequireAuthorization()` |
| a rule with data | requirement + handler |
| owner | resource-based check |
| close everything | `SetFallbackPolicy` |

## Related materials

- [15 · Integration testing](../15-integration-testing/overview.en.md)

## Sources

- [ASP.NET Core: Policy providers](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/iauthorizationpolicyprovider?view=aspnetcore-11.0)
- [ASP.NET Core 11 release notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11?view=aspnetcore-11.0)
