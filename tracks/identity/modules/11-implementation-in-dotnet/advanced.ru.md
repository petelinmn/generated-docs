---
title: "Реализация в .NET: продвинутая теория"
lang: ru
track: identity
kind: module
doc: advanced
slug: 11-implementation-in-dotnet
part: 3
tags: [aspnet-core, jwt-bearer, authorization-policy, aspnet-core-identity, password-hasher, openid-connect-client, claims]
versions: ".NET 11, ASP.NET Core 11, Microsoft.AspNetCore.Authentication.JwtBearer 11.x"
status: draft
updated: 2026-12-15
---

# Реализация в .NET: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Закрыто по умолчанию

Полезная практика: задать `FallbackPolicy`, требующую аутентифицированного пользователя для всех эндпойнтов, а открытые помечать `AllowAnonymous`. Тогда забытый эндпойнт не окажется публичным.

```csharp
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());
```

## Проверка принадлежности объекта

Политика роли отвечает на вопрос «может ли вообще», а не «может ли этот объект». Принадлежность проверяют в запросе к данным (фильтр по владельцу) или ресурсной авторизацией: обработчик получает ресурс и пользователя ([модели авторизации](../05-authorization-models/advanced.ru.md)).

## Собственные требования

Если встроенных `RequireClaim`/`RequireRole` мало, пишут `IAuthorizationRequirement` и `AuthorizationHandler<T>` с логикой (время, атрибуты, принадлежность). Политики тестируются отдельно от эндпойнтов.

## Ключи провайдера

При токенах реального провайдера `Authority` задаёт издателя, ключи подгружаются из его метаданных и обновляются при ротации ([провайдеры](../08-identity-providers/advanced.ru.md)). Статический `IssuerSigningKey` из примера годится для тестов.

## Тестирование

Эндпойнты проверяют `TestServer`/`WebApplicationFactory` с тестовыми токенами, как в примере; не отключайте аутентификацию в тестах — проверяйте 401/403 ([ASP.NET Core · тестирование](../../../aspnet-core/overview.ru.md)).

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).
- [ASP.NET Core · авторизация](../../../aspnet-core/modules/10-authorization/advanced.ru.md).

## Источники

- [ASP.NET Core: JWT bearer authentication](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/)
- [ASP.NET Core: Policy-based authorization](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/policies)
- [ASP.NET Core: Introduction to Identity](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity)
- [PasswordHasher source (aspnetcore)](https://github.com/dotnet/aspnetcore/blob/main/src/Identity/Extensions.Core/src/PasswordHasher.cs)
