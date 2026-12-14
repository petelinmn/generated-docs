---
title: "Упражнения: авторизации"
lang: ru
track: aspnet-core
kind: module
doc: exercises
slug: 10-authorization
part: 2
tags: [aspnet-core, authorization, policies, access-control]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Упражнения: авторизации

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Закрыто по умолчанию

**Задача:** закрой всё приложение, оставив открытым `/health`.

**Ожидаемый результат:**

```text
health 200
data 401
```

<details><summary>Подсказка</summary>

`SetFallbackPolicy`.

</details>

<details><summary>Решение</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddAuthentication("Header").AddScheme<AuthenticationSchemeOptions, HeaderAuth>("Header", null);
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/health", () => "ok").AllowAnonymous();
app.MapGet("/data", () => "data");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine($"health {(int)(await http.GetAsync("/health")).StatusCode}");
Console.WriteLine($"data {(int)(await http.GetAsync("/data")).StatusCode}");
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

</details>

## 2. 🟡 Роли или владелец

**Задача:** удалить комментарий может автор или модератор — одно требование, два обработчика.

**Ожидаемый результат:**

```text
ann: 204
bob: 403
eve: 204
```

<details><summary>Подсказка</summary>

Обработчики одного требования складываются по «ИЛИ».

</details>

<details><summary>Решение</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddAuthentication("Header").AddScheme<AuthenticationSchemeOptions, HeaderAuth>("Header", null);
builder.Services.AddSingleton<IAuthorizationHandler, Author>();
builder.Services.AddSingleton<IAuthorizationHandler, Moderator>();
builder.Services.AddAuthorization();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapDelete("/comments/1", async (System.Security.Claims.ClaimsPrincipal user, IAuthorizationService auth) =>
    (await auth.AuthorizeAsync(user, new Comment("ann"), new CanDelete())).Succeeded ? Results.NoContent() : Results.Forbid())
    .RequireAuthorization();

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var (user, role) in new[] { ("ann", ""), ("bob", ""), ("eve", "moderator") })
{
    http.DefaultRequestHeaders.Clear();
    http.DefaultRequestHeaders.Add("X-User", user);
    http.DefaultRequestHeaders.Add("X-Roles", role);
    Console.WriteLine($"{user}: {(int)(await http.DeleteAsync("/comments/1")).StatusCode}");
}
await app.StopAsync();

record Comment(string AuthorName);
record CanDelete : IAuthorizationRequirement;

class Author : AuthorizationHandler<CanDelete, Comment>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext c, CanDelete r, Comment comment)
    {
        if (c.User.Identity?.Name == comment.AuthorName) c.Succeed(r);
        return Task.CompletedTask;
    }
}

class Moderator : AuthorizationHandler<CanDelete, Comment>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext c, CanDelete r, Comment comment)
    {
        if (c.User.IsInRole("moderator")) c.Succeed(r);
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

</details>

## 3. 🟡 Политика по claim

**Задача:** доступ только сотрудникам отдела `sales`.

**Ожидаемый результат:**

```text
sales: 200
it: 403
```

<details><summary>Подсказка</summary>

`RequireClaim("department", "sales")`.

</details>

<details><summary>Решение</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using Microsoft.AspNetCore.Authentication;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddAuthentication("Header").AddScheme<AuthenticationSchemeOptions, HeaderAuth>("Header", null);
builder.Services.AddAuthorizationBuilder().AddPolicy("Sales", p => p.RequireClaim("department", "sales"));
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/", () => "ok").RequireAuthorization("Sales");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var department in new[] { "sales", "it" })
{
    http.DefaultRequestHeaders.Clear();
    http.DefaultRequestHeaders.Add("X-User", "ann");
    http.DefaultRequestHeaders.Add("X-Department", department);
    Console.WriteLine($"{department}: {(int)(await http.GetAsync("/")).StatusCode}");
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

</details>
