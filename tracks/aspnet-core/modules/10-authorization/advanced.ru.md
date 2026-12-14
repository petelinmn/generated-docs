---
title: "Авторизация: продвинутая теория"
lang: ru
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

# Авторизация: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Требования и обработчики

Требование описывает, что должно быть выполнено, обработчик проверяет это и может брать сервисы из DI:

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

## Проверка по ресурсу

Право «менять свой документ» нельзя проверить по маршруту: нужен сам документ.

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

Для чужого объекта здесь отдают `404`, чтобы не подтверждать, что он существует. Ещё надёжнее включать владельца прямо в запрос к базе.

## Закрыто по умолчанию

`SetFallbackPolicy` применяется к конечным точкам без метаданных авторизации. Тогда забытое правило означает «закрыто», а не «открыто».

## Лучшие практики

- Запасная политика и явный `AllowAnonymous`.
- Политики названы по действию (`CanRefund`), а не по роли.
- Обработчики покрыты тестами, включая отказ.

## Частые ошибки

- ❌ Идентификатор пользователя из тела или маршрута → ✅ из claims.
- ❌ Проверить список, но забыть проверить одиночный объект.
- ❌ Права в долгоживущем токене без возможности отозвать.

## Связанные материалы

- [Бизнес-логика и гонки](../../../application-security/modules/12-business-logic-and-races/overview.ru.md)

## Источники

- [ASP.NET Core: Resource-based authorization](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/resourcebased?view=aspnetcore-11.0)
- [ASP.NET Core: Require authenticated users](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/secure-data?view=aspnetcore-11.0)
