---
title: "Авторизация"
lang: ru
track: aspnet-core
kind: module
doc: overview
slug: 10-authorization
part: 2
levels: [1, 2, 3, 4]
tags: [aspnet-core, authorization, policies, access-control]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Авторизация

🌐 **Русский** · [English](overview.en.md)

## Коротко

Авторизация решает, можно ли уже опознанному пользователю выполнить действие. В ASP.NET Core это политики из требований, а проверяют их на конечной точке или в коде — когда решение зависит от конкретного объекта.

## Ключевые идеи

- По умолчанию конечная точка открыта всем.
- Роль — простой случай; политика выражает любое правило.
- Право на конкретный объект проверяют после его загрузки.
- Запасная политика закрывает всё, что не открыто явно.
- Анонимному отвечают `401`, недостаточно правомочному — `403`.

## Минимальный пример

```csharp
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("CanRefund", p => p.RequireRole("manager").RequireClaim("department", "sales"));

app.MapPost("/refunds", Refund).RequireAuthorization("CanRefund");
```

## Когда применять, а когда нет

- ✅ Политики на конечных точках и проверка владельца в обработчике.
- ❌ Не прячь кнопку в интерфейсе вместо проверки на сервере.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | RequireAuthorization, роли, политики |
| [2. Продвинутая теория](advanced.ru.md) | требования и обработчики, проверка по ресурсу, политика по умолчанию |
| [3. Экспертная теория](expert.ru.md) | как складываются правила, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn aspnet-core 10-authorization level 5` |
| 6. Тесты | ещё не создан — `/learn aspnet-core 10-authorization level 6` |

## Связанные материалы

- Пререквизиты: [09 · Аутентификация](../09-authentication/overview.ru.md)
- Безопасность: [контроль доступа](../../../application-security/modules/05-access-control/overview.ru.md)
- Следующий шаг: [11 · OpenAPI и версионирование](../11-openapi-and-versioning/overview.ru.md)
- [Идентификация · Аутентификация и авторизация](../../../identity/modules/01-authn-vs-authz/overview.ru.md)
- [Идентификация · Модели авторизации](../../../identity/modules/05-authorization-models/overview.ru.md)
- [Идентификация · Реализация в .NET](../../../identity/modules/11-implementation-in-dotnet/overview.ru.md)
