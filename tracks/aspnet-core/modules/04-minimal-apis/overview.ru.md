---
title: "Minimal API"
lang: ru
track: aspnet-core
kind: module
doc: overview
slug: 04-minimal-apis
part: 1
levels: [1, 2, 3, 4]
tags: [aspnet-core, minimal-api, parameter-binding, endpoint-filters]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Minimal API

🌐 **Русский** · [English](overview.en.md)

## Коротко

Minimal API — это конечные точки в виде лямбд или методов. Параметры обработчика заполняются из маршрута, строки запроса, тела и контейнера зависимостей, а возвращаемое значение превращается в ответ. Это основной рекомендуемый способ писать новые HTTP API.

## Ключевые идеи

- Источник параметра выводится по его типу и имени, его можно указать атрибутом.
- Объект без атрибута читается из JSON-тела.
- `Results` и `TypedResults` задают код и тело ответа.
- Фильтры конечных точек видят аргументы обработчика.
- Конечные точки группируют в методы расширения по функциям.

## Минимальный пример

```csharp
app.MapPost("/todos", (Todo todo) => TypedResults.Created($"/todos/{todo.Id}", todo));
```

## Когда применять, а когда нет

- ✅ Новые HTTP API, микросервисы, Native AOT.
- ❌ Если нужны представления или уже есть большое приложение на контроллерах, оставайся на MVC.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | обработчики, привязка параметров, результаты |
| [2. Продвинутая теория](advanced.ru.md) | фильтры конечных точек, TypedResults, организация кода |
| [3. Экспертная теория](expert.ru.md) | правила привязки, что нового в .NET 11, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn aspnet-core 04-minimal-apis level 5` |
| 6. Тесты | ещё не создан — `/learn aspnet-core 04-minimal-apis level 6` |

## Связанные материалы

- Пререквизиты: [03 · Маршрутизация](../03-routing/overview.ru.md)
- Кратко: [Minimal API в треке C#](../../../csharp/modules/14-aspnet-core-minimal-api/overview.ru.md)
- Рецепт: [пагинация и фильтрация](../../../csharp/recipes/pagination-filtering/overview.ru.md)
- Следующий шаг: [05 · Контроллеры и MVC](../05-controllers-and-mvc/overview.ru.md)
