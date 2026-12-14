---
title: "Аутентификация: продвинутая теория"
lang: ru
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

# Аутентификация: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## JWT bearer

API обычно получает подписанный токен в заголовке `Authorization: Bearer …`. Обработчик проверяет подпись, издателя, получателя и срок:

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

Вторая директива `#:package` поднимает транзитивную зависимость с известной уязвимостью — так же поступают в проекте, когда сборка предупреждает `NU1903`.

Здесь ключ случайный и живёт в памяти: приложение само выдаёт и проверяет токен. В настоящей системе токены выдаёт провайдер, а API задаёт только `Authority` и `Audience`; открытые ключи скачиваются автоматически. Для разработки есть `dotnet user-jwts`.

## Свой обработчик схемы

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

Настоящие ключи хранят в виде хешей и сравнивают за постоянное время.

## Несколько схем

Когда схем несколько, задай схему по умолчанию или укажи нужную в политике авторизации (`AuthenticationSchemes`). Cookie для страниц и JWT для API в одном приложении — обычная ситуация.

## Лучшие практики

- Cookie: `HttpOnly`, `Secure`, `SameSite`, ограниченный срок.
- Короткие access-токены, обновление через refresh-токен.
- Всегда проверяй издателя и получателя.

## Частые ошибки

- ❌ Секрет подписи в `appsettings.json` в репозитории.
- ❌ Токен в `localStorage`, доступный скриптам → ✅ cookie с `HttpOnly` (схема BFF).
- ❌ Считать JWT зашифрованным: обычный JWT читается кем угодно.

## Связанные материалы

- [Рецепт: JWT-аутентификация](../../../csharp/recipes/jwt-auth/basics.ru.md)

## Источники

- [ASP.NET Core: Configure JWT bearer authentication](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/configure-jwt-bearer-authentication?view=aspnetcore-11.0)
- [ASP.NET Core: dotnet user-jwts](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/jwt-authn?view=aspnetcore-11.0)
