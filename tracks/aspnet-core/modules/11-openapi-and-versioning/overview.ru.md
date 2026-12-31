---
title: "OpenAPI и версионирование"
lang: ru
track: aspnet-core
kind: module
doc: overview
slug: 11-openapi-and-versioning
part: 2
levels: [1, 2, 3, 4]
tags: [aspnet-core, openapi, api-versioning, rest]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# OpenAPI и версионирование

🌐 **Русский** · [English](overview.en.md)

## Коротко

OpenAPI — стандартное описание HTTP API: пути, параметры, ответы, схемы. ASP.NET Core строит его из кода пакетом `Microsoft.AspNetCore.OpenApi`. Версионирование позволяет менять контракт, не ломая существующих клиентов.

## Ключевые идеи

- Документ строится из конечных точек и их метаданных.
- Чем точнее типы в коде (`TypedResults`), тем точнее описание.
- Интерфейс для просмотра документа подключают отдельно.
- Добавлять поля можно без новой версии, удалять и переименовывать — нет.
- Версию задают путём, строкой запроса или заголовком.

## Минимальный пример

```csharp
builder.Services.AddOpenApi();
app.MapOpenApi(); // /openapi/v1.json
```

## Когда применять, а когда нет

- ✅ Любой API, у которого есть потребители помимо автора.
- ❌ Не публикуй описание внутреннего API наружу без необходимости.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | генерация документа, базовые метаданные |
| [2. Продвинутая теория](advanced.ru.md) | описание ответов, преобразователи, версии API |
| [3. Экспертная теория](expert.ru.md) | что меняется в .NET 11, совместимость, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn aspnet-core 11-openapi-and-versioning level 5` |
| 6. Тесты | ещё не создан — `/learn aspnet-core 11-openapi-and-versioning level 6` |

## Связанные материалы

- Пререквизиты: [04 · Minimal API](../04-minimal-apis/overview.ru.md)
- Клиенты по контракту: [Refit](../../../csharp/libraries/refit/overview.ru.md)
- Следующий шаг: [12 · Кэширование](../12-caching/overview.ru.md)
- [07 · OpenAPI (Rust web)](../../../rust-web/modules/07-openapi/overview.ru.md)
- Без привязки к платформе: [REST API · OpenAPI и контракт](../../../rest/modules/11-openapi-and-contracts/overview.ru.md)
