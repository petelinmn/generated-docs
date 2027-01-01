---
title: "Исключения"
lang: ru
track: csharp
kind: module
doc: overview
slug: 08-exceptions
part: 1
levels: [1, 2, 3, 4, 5, 6]
tags: [exceptions, try-catch-finally, throw, custom-exceptions, exception-hierarchy, argument-validation, exception-filters, rethrow, inner-exception]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-30
---

# Исключения

🌐 **Русский** · [English](overview.en.md)

## Коротко

Исключение — объект, описывающий ошибку, который прерывает обычное выполнение и передаётся ближайшему обработчику вверх по стеку. Блок `try` защищает код, `catch` обрабатывает исключения нужного типа, `finally` выполняется всегда. Исключения нужны для нарушений контракта и непредвиденных сбоев, а для ожидаемых ситуаций лучше шаблон `TryXxx`: бросок дорог.

## Ключевые идеи

- **`try`/`catch`/`finally`:** выполняется первый подходящий `catch` (конкретные типы — выше общих), `finally` — всегда.
- **Иерархия:** все наследуют от `Exception`; ловите конкретные типы, а не `Exception`.
- **`throw;` сохраняет стек, `throw ex;` теряет:** разные инструкции IL (`rethrow` и `throw`).
- **Фильтры `when`** выполняются до `finally` внутренних блоков (двухпроходная обработка) и позволяют логировать без перехвата.
- **Подвохи `finally`:** значение возврата фиксируется до него, исключение в нём заменяет исходное, `return` в нём запрещён.
- **`InnerException`:** оборачивая исключение, передавайте причину.
- **Стоимость:** бросок на порядки дороже обычного возврата; для ожидаемых сбоев — `TryParse`, `TryGetValue`.

## Минимальный пример

```csharp
try
{
    Console.WriteLine("try");
    throw new InvalidOperationException("boom");
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"catch: {ex.Message}");
}
finally
{
    Console.WriteLine("finally");
}
// try, catch: boom, finally
```

## Когда применять, а когда нет

- ✅ Нарушен контракт метода: неверный аргумент, недопустимое состояние.
- ✅ Операция не может выполнить своё назначение (файла нет, сеть недоступна).
- ✅ `using` для освобождения ресурсов; `ArgumentNullException.ThrowIfNull` для проверки аргументов.
- ❌ Исключения для обычного потока выполнения и ожидаемых результатов.
- ❌ Пустой `catch`; `throw ex;`; исключения из `finally` и `Dispose`.
- ❌ `catch (Exception)` там, где неизвестно, что делать.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `try`/`catch`/`finally`, иерархия, типичные исключения, свойства, проверка аргументов, `using`, свои исключения, обёртывание, когда бросать |
| [2. Продвинутая теория](advanced.ru.md) | фильтры `when`, `throw` и `throw ex`, обёртывание и `InnerException`, подвохи `finally`, `AggregateException`, проектирование исключений, производительность, шаблон Try |
| [3. Экспертная теория](expert.ru.md) | области обработки в IL, двухпроходная обработка, содержимое исключения, неперехватываемые сбои, справочник, подвохи, 17 вопросов с собеседований |
| [4. Самопроверка](quiz.ru.md) | 11 вопросов и [5 упражнений](exercises.ru.md) с решениями |
| [5. Запускаемые примеры](code/) | `code/Examples/` и `code/Solutions/` — решение `Code.slnx` |
| [6. Тесты](code/) | `code/Tests/` — `dotnet test` в папке `code/` |

## Связанные материалы

- Пререквизиты: [03 · Управляющие конструкции и методы](../03-control-flow-and-methods/overview.ru.md), [04 · ООП: классы и объекты](../04-oop-basics/overview.ru.md)
- Освобождение ресурсов: [12 · Память и GC](../12-memory-and-gc/overview.ru.md)
- Исключения в многопоточном коде: [18 · Многопоточность](../18-concurrency/overview.ru.md)
- Исключения в асинхронном коде, `AggregateException`: [10 · Async/await](../10-async-await/overview.ru.md)
- То же в других треках: [Python](../../../python/overview.ru.md) — `try`/`except`, `raise from`
- Рецепты и библиотеки: [Polly](../../libraries/polly/overview.ru.md)
- Аналог в Python: [Исключения и контекстные менеджеры](../../../python/modules/06-exceptions-and-context-managers/overview.ru.md)
- [Ошибки в Go](../../../golang/modules/05-errors/overview.ru.md)
- [Обработка ошибок в Rust](../../../rust/modules/05-error-handling/overview.ru.md)
- [Ошибки в интерфейсе Blazor](../../../blazor/modules/13-error-handling-and-logging/overview.ru.md)
- ASP.NET Core: [Обработка ошибок](../../../aspnet-core/modules/08-error-handling/overview.ru.md)
- Справочник: [08a · Справочник исключений и обработки ошибок .NET](../08a-exceptions-catalog/overview.ru.md)
- [.NET изнутри: исключения и стек](../../../dotnet-internals/modules/09-exceptions-and-stacks/overview.ru.md)
