---
title: "Справочник исключений и обработки ошибок .NET"
lang: ru
track: csharp
kind: module
doc: overview
slug: 08a-exceptions-catalog
part: 1
levels: [1, 2, 3, 4, 5, 6]
tags: [exceptions, exception-hierarchy, exception-filters, exception-dispatch-info, aggregate-exception, first-chance-exception, result-pattern, try-pattern]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Справочник исключений и обработки ошибок .NET

🌐 **Русский** · [English](overview.en.md)

## Коротко

Справочник по ошибкам в .NET 11: какое исключение бросает стандартная библиотека и почему, как устроено само исключение (стек, `Data`, `InnerException`), чем различаются формы повторного броска, что происходит с исключениями в `async`-коде, `Lazy`, статических конструкторах и многоадресных делегатах, сколько стоит бросок и чем его заменить. Введение в `try`/`catch`/`finally` — в [модуле 08](../08-exceptions/overview.ru.md).

## Ключевые идеи

- Тип исключения следует из ошибки: `list[5]` даёт `ArgumentOutOfRangeException`, `array[5]` — `IndexOutOfRangeException`, `dict["x"]` — `KeyNotFoundException`.
- Проверяйте аргументы методами `ThrowIf…`: они подставляют имя параметра сами.
- `throw;` сохраняет стек, `throw ex;` его обрезает, `ExceptionDispatchInfo` переносит его во времени.
- Исключение из `finally` и `Dispose` замещает исходное; `await` бросает исходное исключение, `Wait()` — `AggregateException`; `WhenAll` показывает только первое.
- Бросок стоит микросекунды против наносекунд у `TryParse`, а `FirstChanceException` срабатывает и на перехваченные исключения.
- Для ожидаемых исходов — шаблон `Try…` или тип результата.

## Минимальный пример

```csharp
try { ArgumentNullException.ThrowIfNull((string?)null, "name"); }
catch (ArgumentNullException e) { Console.WriteLine(e.Message); }
// Value cannot be null. (Parameter 'name')
```

## Когда применять, а когда нет

- ✅ Выбрать правильный тип исключения, разобраться в чужом стеке, подготовиться к ревью и собеседованию.
- ✅ Понять, почему ошибка пропала или потеряла стек (`finally`, `Dispose`, `async`, `Lazy`).
- ❌ Первое знакомство с `try`/`catch` — начните с [модуля 08](../08-exceptions/basics.ru.md).
- ❌ Ошибки в веб-API (ответы `ProblemDetails`, `IExceptionHandler`) — [ASP.NET Core](../../../aspnet-core/modules/08-error-handling/overview.ru.md).

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | иерархия, типичные причины, ошибки ввода-вывода, методы `ThrowIf…`, свой `Require`, throw-выражение |
| [2. Продвинутая теория](advanced.ru.md) | порядок `catch` и фильтры, правила `finally`, устройство исключения, повторный бросок, `async` и `AggregateException`, свои типы, альтернативы |
| [3. Экспертная теория](expert.ru.md) | `FirstChanceException`, необработанные и забытые исключения, особые случаи, цена броска, справочник типов и хуков, подвохи, code review, 15 вопросов |
| [4. Самопроверка](quiz.ru.md) | 13 вопросов и [6 упражнений](exercises.ru.md) |
| 5. Запускаемые примеры | [code/Examples](code/Examples/Ex01_Catalog.cs) |
| 6. Тесты | [code/Tests](code/Tests/Tests.cs): `dotnet test` в `code/` |

## Связанные материалы

- Пререквизиты: [08 · Исключения](../08-exceptions/overview.ru.md)
- Рядом: [10a · Справочник асинхронности](../10a-async-catalog/overview.ru.md), [18b · Механизмы синхронизации](../18b-synchronization-catalog/overview.ru.md), [12 · Память и GC](../12-memory-and-gc/overview.ru.md), [19 · Производительность](../19-performance/overview.ru.md)
- ASP.NET Core: [Обработка ошибок](../../../aspnet-core/modules/08-error-handling/overview.ru.md)
- В других языках: [Ошибки в Go](../../../golang/modules/05-errors/overview.ru.md), [Обработка ошибок в Rust](../../../rust/modules/05-error-handling/overview.ru.md)
