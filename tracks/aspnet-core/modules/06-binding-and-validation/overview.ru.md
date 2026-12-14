---
title: "Привязка и валидация"
lang: ru
track: aspnet-core
kind: module
doc: overview
slug: 06-binding-and-validation
part: 1
levels: [1, 2, 3, 4]
tags: [aspnet-core, model-binding, validation, problem-details]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Привязка и валидация

🌐 **Русский** · [English](overview.en.md)

## Коротко

Привязка превращает части запроса в объекты C#, валидация проверяет, что значения допустимы. С .NET 10 Minimal API умеет проверять параметры сам после `AddValidation()`; MVC делает это давно через `ModelState`.

## Ключевые идеи

- Привязка отвечает «что прислали», валидация — «можно ли это принять».
- Правила задаются атрибутами DataAnnotations или кодом.
- Ошибки возвращают в формате ProblemDetails с кодом `400`.
- Проверка на клиенте не заменяет проверку на сервере.
- Модель запроса содержит только те поля, которые клиент вправе менять.

## Минимальный пример

```csharp
builder.Services.AddValidation();
app.MapPost("/users", (NewUser user) => TypedResults.Ok(user));

public record NewUser([Required] string Name, [Range(1, 150)] int Age);
```

## Когда применять, а когда нет

- ✅ Для формата, диапазонов, обязательности — декларативная валидация.
- ❌ Бизнес-правила, которые зависят от состояния системы, проверяют в прикладном слое.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | источники данных, DataAnnotations |
| [2. Продвинутая теория](advanced.ru.md) | ProblemDetails, свои и асинхронные проверки |
| [3. Экспертная теория](expert.ru.md) | как работает валидация, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn aspnet-core 06-binding-and-validation level 5` |
| 6. Тесты | ещё не создан — `/learn aspnet-core 06-binding-and-validation level 6` |

## Связанные материалы

- Пререквизиты: [04 · Minimal API](../04-minimal-apis/overview.ru.md), [05 · Контроллеры и MVC](../05-controllers-and-mvc/overview.ru.md)
- Библиотека: [FluentValidation](../../../csharp/libraries/fluentvalidation/overview.ru.md)
- Следующий шаг: [07 · Конфигурация, DI и options](../07-configuration-and-di/overview.ru.md)
