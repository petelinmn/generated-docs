---
title: "Авторизация: экспертная теория"
lang: ru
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

# Авторизация: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

`UseAuthorization` берёт метаданные выбранной конечной точки, объединяет их в одну политику, аутентифицирует нужными схемами и вызывает `IAuthorizationService`. Тот запускает все обработчики и проверяет, что каждое требование выполнено и никто не вызвал `Fail`.

```mermaid
flowchart LR
    E[Endpoint metadata] --> C[Combined policy] --> H[All handlers] --> R{all requirements met and no Fail?}
    R -->|yes| OK[Run endpoint]
    R -->|no| D[Challenge or Forbid]
```

## Справочник

| Правило | Как складывается |
|---|---|
| несколько `[Authorize]` | И |
| `Roles = "a,b"` | ИЛИ |
| несколько требований в политике | И |
| несколько обработчиков одного требования | ИЛИ |
| `context.Fail()` | запрещает всегда |
| `AllowAnonymous` | отменяет все требования |

`IAuthorizationPolicyProvider` строит политики на лету по имени. `IAuthorizationMiddlewareResultHandler` меняет ответ при отказе. В .NET 11 атрибуты с `IAuthorizationRequirementData` действуют на контроллерах, хабах SignalR и в `AuthorizeView` Blazor, появился `AuthorizationPolicy.CombineAsync` для набора метаданных.

## Подвохи

### AllowAnonymous сильнее Authorize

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

`AllowAnonymous` на группе открыл конечную точку, помеченную `[Authorize]`. Анализатор предупреждает о похожих случаях в контроллерах, но не стоит на это полагаться.

### Один обработчик разрешил, другой запретил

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

## Компромиссы и альтернативы

- Роли просты, но быстро разрастаются; разрешения в claims гибче.
- Права в токене не требуют запроса к базе, но устаревают до его истечения.
- Сложные модели (ReBAC, ABAC) выносят во внешний сервис авторизации.

## Вопросы с собеседований

**1. Роль или политика?**

<details><summary>Ответ</summary>

Роль — один из видов требований; политика объединяет любые.

</details>

**2. Что вернётся анонимному и вошедшему без прав?**

<details><summary>Ответ</summary>

`401` и `403`.

</details>

**3. Как проверить владельца объекта?**

<details><summary>Ответ</summary>

Загрузить объект и вызвать `IAuthorizationService` с ресурсом.

</details>

**4. Что такое IDOR?**

<details><summary>Ответ</summary>

Доступ к чужому объекту подменой идентификатора.

</details>

**5. Зачем fallback policy?**

<details><summary>Ответ</summary>

Закрыть всё, где забыли правило.

</details>

**6. Что сильнее: `Fail` или `Succeed`?**

<details><summary>Ответ</summary>

`Fail`.

</details>

**7. `[Authorize(Roles="a")]` дважды с разными ролями?**

<details><summary>Ответ</summary>

Нужны обе.

</details>

**8. Где проверять права: в интерфейсе или на сервере?**

<details><summary>Ответ</summary>

На сервере; интерфейс лишь для удобства.

</details>

**9. Как создать политики с параметром?**

<details><summary>Ответ</summary>

Своим `IAuthorizationPolicyProvider` или атрибутом с `IAuthorizationRequirementData`.

</details>

**10. Почему иногда отвечают `404` вместо `403`?**

<details><summary>Ответ</summary>

Чтобы не раскрывать существование объекта.

</details>

## Шпаргалка

| Задача | Решение |
|---|---|
| только вошедшим | `RequireAuthorization()` |
| правило с данными | требование + обработчик |
| владелец | проверка по ресурсу |
| закрыть всё | `SetFallbackPolicy` |

## Связанные материалы

- [15 · Интеграционные тесты](../15-integration-testing/overview.ru.md)

## Источники

- [ASP.NET Core: Policy providers](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/iauthorizationpolicyprovider?view=aspnetcore-11.0)
- [ASP.NET Core 11 release notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11?view=aspnetcore-11.0)
