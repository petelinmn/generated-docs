---
title: "Авторизация: базовая теория"
lang: ru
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

# Авторизация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [аутентификация](../09-authentication/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Вошедший пользователь не должен получать всё: чужие заказы и администрирование закрыты правилами.

В примерах пользователь задаётся заголовками — это учебная схема аутентификации, в настоящем приложении вместо неё cookie или JWT.

## Роли и политики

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

Анонимный получает `401`, пользователь без роли — `403`.

## Атрибуты

На контроллерах то же задают `[Authorize]`, `[Authorize(Policy = "Admin")]`, `[AllowAnonymous]`. Группа конечных точек принимает `RequireAuthorization()` сразу на все.

## Ошибки новичка

- ❌ Считать конечную точку закрытой без явного правила.
- ❌ `if (user.IsInRole(...))` по всему коду → ✅ именованные политики.
- ❌ Проверять только роль там, где важен владелец объекта.

## Связанные материалы

- [Контроль доступа](../../../application-security/modules/05-access-control/basics.ru.md)

## Источники

- [ASP.NET Core: Introduction to authorization](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/introduction?view=aspnetcore-11.0)
- [ASP.NET Core: Policy-based authorization](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/policies?view=aspnetcore-11.0)
