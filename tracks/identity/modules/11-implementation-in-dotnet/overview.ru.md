---
title: "Реализация в .NET"
lang: ru
track: identity
kind: module
doc: overview
slug: 11-implementation-in-dotnet
part: 3
levels: [1, 2, 3, 4]
tags: [aspnet-core, jwt-bearer, authorization-policy, aspnet-core-identity, password-hasher, openid-connect-client, claims]
versions: ".NET 11, ASP.NET Core 11, Microsoft.AspNetCore.Authentication.JwtBearer 11.x"
status: draft
updated: 2026-12-15
---

# Реализация в .NET

🌐 **Русский** · [English](overview.en.md)

## Коротко

В ASP.NET Core аутентификация и авторизация собираются из готовых блоков: обработчик JWT bearer проверяет токены API, обработчик OpenID Connect с cookie-сессией — вход пользователей через провайдера, политики описывают требования к эндпойнтам, ASP.NET Core Identity хранит пользователей и пароли. Главное — правильный порядок middleware, явные параметры проверки токена и закрытость по умолчанию.

## Ключевые идеи

- `AddJwtBearer` + `TokenValidationParameters`: издатель, получатель, ключ, алгоритм, `ClockSkew`.
- Порядок: `UseAuthentication`, затем `UseAuthorization`.
- 401 — не аутентифицирован, 403 — нет прав.
- Политики: `RequireAuthenticatedUser`, `RequireClaim`, `RequireRole` и собственные требования.
- `MapInboundClaims = false` и `NameClaimType`/`RoleClaimType` — согласованные имена утверждений.
- Вход через провайдера: `AddOpenIdConnect` + `AddCookie`.
- ASP.NET Core Identity хэширует пароли PBKDF2 (формат V3).

## Минимальный пример

```csharp
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("AdminOnly", p => p.RequireRole("admin"));
app.MapGet("/admin", () => "admin area").RequireAuthorization("AdminOnly");
```

```text
/admin, role user            403 Forbidden
/admin, role admin           200 OK
```

## Когда применять, а когда нет

- ✅ API, защищаемый токенами провайдера: JWT bearer.
- ✅ Веб-приложение с входом через провайдера: OpenID Connect + cookie.
- ✅ Собственные пользователи и пароли: ASP.NET Core Identity.
- ❌ Писать собственную проверку JWT и хранение паролей.
- ❌ Оставлять эндпойнты без политики в API, закрытом по смыслу.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | конвейер, JWT bearer, политики |
| [2. Продвинутая](advanced.ru.md) | клиент OIDC, ASP.NET Core Identity |
| [3. Экспертная](expert.ru.md) | ошибки конфигурации, чек-лист, вопросы с собеседований |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- - Предыдущий модуль: [Аутентификация API и сервисов](../10-service-authentication/overview.ru.md)
- - Теория: [Токены и JWT](../04-tokens-and-jwt/overview.ru.md), [OpenID Connect](../07-openid-connect/overview.ru.md)
- - ASP.NET Core: [Аутентификация](../../../aspnet-core/modules/09-authentication/overview.ru.md), [Авторизация](../../../aspnet-core/modules/10-authorization/overview.ru.md)
- - Пароли: [Криптография · хранение паролей](../../../cryptography/modules/04-password-storage/overview.ru.md)
- - [Словарь трека](../../glossary.ru.md)
