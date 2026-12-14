---
title: "Обработка ошибок"
lang: ru
track: aspnet-core
kind: module
doc: overview
slug: 08-error-handling
part: 2
levels: [1, 2, 3, 4]
tags: [aspnet-core, error-handling, problem-details, exception-handler]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Обработка ошибок

🌐 **Русский** · [English](overview.en.md)

## Коротко

Ошибка в веб-приложении должна превращаться в предсказуемый ответ: правильный код, понятное тело и запись в логе. Внутренние подробности клиенту не отдают. Для этого есть middleware обработки исключений, страницы кодов ответа и сервис ProblemDetails.

## Ключевые идеи

- Ожидаемые исходы (не найдено, конфликт) — это результат, а не исключение.
- Непредвиденные исключения ловит один обработчик в начале конвейера.
- `IExceptionHandler` переводит известные исключения в коды.
- Формат ошибок — ProblemDetails.
- После начала ответа код изменить уже нельзя.

## Минимальный пример

```csharp
builder.Services.AddProblemDetails();
var app = builder.Build();
app.UseExceptionHandler();
app.UseStatusCodePages();
```

## Когда применять, а когда нет

- ✅ Один обработчик на всё приложение.
- ❌ Не оборачивай каждый обработчик в `try/catch`, который всё превращает в `200` с текстом ошибки.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | исключения, коды ответа, ProblemDetails |
| [2. Продвинутая теория](advanced.ru.md) | IExceptionHandler, отмена запроса, логирование |
| [3. Экспертная теория](expert.ru.md) | что происходит после начала ответа, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn aspnet-core 08-error-handling level 5` |
| 6. Тесты | ещё не создан — `/learn aspnet-core 08-error-handling level 6` |

## Связанные материалы

- Пререквизиты: [02 · Middleware](../02-middleware/overview.ru.md), [исключения в C#](../../../csharp/modules/08-exceptions/overview.ru.md)
- Безопасность: [логи и ошибки](../../../application-security/modules/13-logging-and-errors/overview.ru.md)
- Следующий шаг: [09 · Аутентификация](../09-authentication/overview.ru.md)
