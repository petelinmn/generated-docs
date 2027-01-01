---
title: "09 · Исключения и стек"
lang: ru
track: dotnet-internals
kind: module
doc: overview
slug: 09-exceptions-and-stacks
part: 3
levels: [1, 2, 3, 4]
tags: [dotnet, clr, exceptions, stack-trace, crash]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 09 · Исключения и стек

🌐 **Русский** · [English](overview.en.md)

> Исключение проходит по стеку дважды: сначала среда ищет, кто его поймает, и только потом сворачивает методы и выполняет `finally`.

## Коротко

Модуль о том, что происходит между `throw` и `catch`, сколько это стоит и какие сбои поймать нельзя.

## Ключевые идеи

- Два прохода: поиск обработчика (с фильтрами `when`), затем раскрутка стека.
- `throw;` сохраняет место ошибки, `throw error;` — стирает.
- Исключение стоит микросекунды, обычная проверка — наносекунды.
- Переполнение стека и `FailFast` завершают процесс без `catch` и `finally`.
- Необработанное исключение в любом потоке завершает программу; дамп можно получить автоматически.

## Минимальный пример

`app.cs`:

```csharp
try { Outer(); }
catch (Exception error) when (Log($"filter: {error.Message}")) { Console.WriteLine("catch"); }

static void Outer()
{
    try { Inner(); }
    finally { Console.WriteLine("finally of Outer"); }
}
static void Inner()
{
    try { throw new InvalidOperationException("no tea"); }
    finally { Console.WriteLine("finally of Inner"); }
}
static bool Log(string text) { Console.WriteLine(text); return true; }
```

```text
filter: no tea
finally of Inner
finally of Outer
catch
```

Фильтр сработал раньше, чем оба `finally`: в этот момент стек ещё цел.

## Когда применять и когда нет

| Ситуация | Что выбрать |
|---|---|
| сбой, которого не ждали | исключение |
| неверный ввод покупателя | `TryParse`, результат |
| ошибка в аргументе от программиста | `ArgumentException` |
| продолжать опасно | `Environment.FailFast` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | путь исключения, `finally`, `throw` и `throw error` |
| [2. Продвинутая теория](advanced.ru.md) | цена исключения, фильтры, исключения между потоками |
| [3. Экспертная теория](expert.ru.md) | переполнение стека, аварийный дамп, что поймать нельзя, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn dotnet-internals 09-exceptions-and-stacks level 5` |
| 6. Тесты | пока не создан — `/learn dotnet-internals 09-exceptions-and-stacks level 6` |

## Связанные материалы

- [Инструменты диагностики](../10-diagnostics-tools/overview.ru.md)
- [Устройство async](../08-async-internals/overview.ru.md)
- [Исключения в C#](../../../csharp/modules/08-exceptions/overview.ru.md)
