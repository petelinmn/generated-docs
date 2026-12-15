---
title: "Реализация в .NET: базовая теория"
lang: ru
track: identity
kind: module
doc: basics
slug: 11-implementation-in-dotnet
part: 3
tags: [aspnet-core, jwt-bearer, authorization-policy, aspnet-core-identity, password-hasher, openid-connect-client, claims]
versions: ".NET 11, ASP.NET Core 11, Microsoft.AspNetCore.Authentication.JwtBearer 11.x"
status: draft
updated: 2026-12-15
---

# Реализация в .NET: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [токены и JWT](../04-tokens-and-jwt/basics.ru.md), [модели авторизации](../05-authorization-models/basics.ru.md), [ASP.NET Core · аутентификация](../../../aspnet-core/modules/09-authentication/basics.ru.md) · **Время:** ~2 ч

## Проверка JWT в API

Проверено запуском (ASP.NET Core 11, `TestServer`): API, закрытый токенами.

```csharp
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.MapInboundClaims = false;                                  // keep "sub", "role" as they are in the token
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = "https://id.example", ValidAudience = "orders-api", IssuerSigningKey = key,
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            ClockSkew = TimeSpan.FromSeconds(30), RoleClaimType = "role", NameClaimType = "sub",
        };
    });
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("CanWrite", p => p.RequireAuthenticatedUser().RequireClaim("scope", "orders:write"))
    .AddPolicy("AdminOnly", p => p.RequireRole("admin"));
```

- проверяются издатель, получатель, ключ и алгоритм (белый список), `ClockSkew` — 30 секунд;
- `MapInboundClaims = false` оставляет имена утверждений как в токене, а `NameClaimType`/`RoleClaimType` сообщают, какие утверждения считать именем и ролью;
- политики описывают требования: `CanWrite` — утверждение `scope=orders:write`, `AdminOnly` — роль.

## Конвейер и эндпойнты

```csharp
app.UseAuthentication();
app.UseAuthorization();
app.MapGet("/public", () => "public");
app.MapGet("/me", (ClaimsPrincipal u) => $"hello {u.Identity!.Name}").RequireAuthorization();
app.MapPost("/orders", () => "created").RequireAuthorization("CanWrite");
app.MapGet("/admin", () => "admin area").RequireAuthorization("AdminOnly");
```

Запросы с разными токенами:

```text
public, no token             200 OK
/me, no token                401 Unauthorized
/me, valid token             200 OK
/me, wrong audience          401 Unauthorized
/me, expired                 401 Unauthorized
/orders, no scope            403 Forbidden
/orders, scope orders:write  200 OK
/admin, role user            403 Forbidden
/admin, role admin           200 OK
me body: hello ada
```

- нет токена или токен неверен (чужой получатель, истёк) → **401**;
- токен верен, но прав нет → **403**;
- эндпойнт без требований открыт (`/public`).

## Вход пользователей через провайдера

Для веб-приложения с пользователями используют обработчик OpenID Connect и cookie-сессию: после входа приложение создаёт свою сессию ([OpenID Connect](../07-openid-connect/basics.ru.md), [сессии](../03-sessions-and-cookies/basics.ru.md)).

```csharp
builder.Services.AddAuthentication(o =>
    {
        o.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;          // the app's own session
        o.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;        // sign-in goes to the provider
    })
    .AddCookie(o => { o.Cookie.Name = "__Host-app"; o.Cookie.SecurePolicy = CookieSecurePolicy.Always; })
    .AddOpenIdConnect(o =>
    {
        o.Authority = "https://id.example/realms/learn";     // issuer; discovery is read from it
        o.ClientId = "web-app";
        o.ClientSecret = builder.Configuration["Oidc:ClientSecret"];   // from configuration, not from code
        o.ResponseType = "code";                              // authorization code flow
        o.UsePkce = true;
        o.Scope.Add("profile");                               // "openid" is added by the handler
        o.SaveTokens = false;                                 // do not keep tokens in the cookie unless needed
    });
```

> ⚠️ Проверить: фрагмент клиента OpenID Connect не запускался (нужен работающий провайдер; в этой среде нет Docker). Имена параметров сверьте с документацией ASP.NET Core.

## ASP.NET Core Identity и пароли

Identity хранит пользователей, пароли и роли. Хэширование — `PasswordHasher`; проверено запуском:

```csharp
var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<string>();
var hash = hasher.HashPassword("ada", "correct horse battery staple");
var raw = Convert.FromBase64String(hash);
Console.WriteLine($"format marker: {raw[0]} | iterations: {System.Buffers.Binary.BinaryPrimitives.ReadUInt32BigEndian(raw.AsSpan(5, 4))} | bytes: {raw.Length}");
Console.WriteLine("verify ok: " + hasher.VerifyHashedPassword("ada", hash, "correct horse battery staple"));
Console.WriteLine("verify bad: " + hasher.VerifyHashedPassword("ada", hash, "wrong"));
```

```text
format marker: 1 | iterations: 100000 | bytes: 61
verify ok: Success
verify bad: Failed
```

Формат V3: маркер `1`, число итераций внутри хэша (100000), соль и ключ; при смене параметров старые хэши остаются проверяемыми.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).
- [ASP.NET Core · аутентификация](../../../aspnet-core/modules/09-authentication/basics.ru.md).

## Источники

- [ASP.NET Core: JWT bearer authentication](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/)
- [ASP.NET Core: Policy-based authorization](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/policies)
- [ASP.NET Core: Introduction to Identity](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity)
- [PasswordHasher source (aspnetcore)](https://github.com/dotnet/aspnetcore/blob/main/src/Identity/Extensions.Core/src/PasswordHasher.cs)
