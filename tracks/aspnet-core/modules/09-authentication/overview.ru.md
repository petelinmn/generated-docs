---
title: "Аутентификация"
lang: ru
track: aspnet-core
kind: module
doc: overview
slug: 09-authentication
part: 2
levels: [1, 2, 3, 4]
tags: [aspnet-core, authentication, cookie, jwt, claims]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Аутентификация

🌐 **Русский** · [English](overview.en.md)

## Коротко

Аутентификация отвечает на вопрос «кто ты». Обработчик схемы читает из запроса доказательство (cookie, токен, ключ) и создаёт `ClaimsPrincipal` — набор утверждений о пользователе. Что ему разрешено, решает [авторизация](../10-authorization/overview.ru.md).

## Ключевые идеи

- Схема — это имя плюс обработчик плюс настройки.
- Результат — `HttpContext.User` с claims.
- Cookie — для браузера, bearer-токен — для API.
- Challenge означает «представься» (`401`), forbid — «нельзя» (`403`).
- Свою криптографию и хранение паролей не пишут: берут Identity или внешний провайдер.

## Минимальный пример

```csharp
builder.Services.AddAuthentication().AddCookie();
builder.Services.AddAuthorization();
app.MapGet("/me", (ClaimsPrincipal user) => user.Identity!.Name).RequireAuthorization();
```

## Когда применять, а когда нет

- ✅ Cookie для веб-приложения со своим интерфейсом, JWT для API с отдельным сервером выдачи токенов.
- ❌ Не выпускай токены своим самописным сервером там, где подходит готовый провайдер OpenID Connect.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | схемы, cookie, claims |
| [2. Продвинутая теория](advanced.ru.md) | JWT bearer, свой обработчик, несколько схем |
| [3. Экспертная теория](expert.ru.md) | пять операций схемы, подвохи JWT, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn aspnet-core 09-authentication level 5` |
| 6. Тесты | ещё не создан — `/learn aspnet-core 09-authentication level 6` |

## Связанные материалы

- Пререквизиты: [02 · Middleware](../02-middleware/overview.ru.md)
- Рецепт: [JWT-аутентификация](../../../csharp/recipes/jwt-auth/overview.ru.md)
- Безопасность: [основы](../../../application-security/modules/01-security-basics/overview.ru.md), [CSRF и cookie](../../../application-security/modules/04-cross-site-requests/overview.ru.md)
- Следующий шаг: [10 · Авторизация](../10-authorization/overview.ru.md)
- [Идентификация · Сессии и cookie](../../../identity/modules/03-sessions-and-cookies/overview.ru.md)
- [Идентификация · Пароли и MFA](../../../identity/modules/02-passwords-and-mfa/overview.ru.md)
- [Идентификация · Токены и JWT](../../../identity/modules/04-tokens-and-jwt/overview.ru.md)
- [Идентификация · OAuth 2.0](../../../identity/modules/06-oauth2/overview.ru.md)
- [Идентификация · OpenID Connect](../../../identity/modules/07-openid-connect/overview.ru.md)
- [Идентификация · Реализация в .NET](../../../identity/modules/11-implementation-in-dotnet/overview.ru.md)
