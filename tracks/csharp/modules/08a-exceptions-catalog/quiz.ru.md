---
title: "Квиз: справочник исключений .NET"
lang: ru
track: csharp
kind: module
doc: quiz
slug: 08a-exceptions-catalog
part: 1
tags: [exceptions, exception-filters, aggregate-exception, exception-dispatch-info]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Квиз: справочник исключений .NET

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Какое исключение бросит `new List<int> { 1 }[5]`?

- A. `IndexOutOfRangeException`
- B. `ArgumentOutOfRangeException`
- C. `KeyNotFoundException`
- D. `InvalidOperationException`

<details><summary>Ответ</summary>

**B.** Индексатор `List<T>` бросает `ArgumentOutOfRangeException`; `IndexOutOfRangeException` — у массивов. `KeyNotFoundException` — у словаря. → [Базовая теория](basics.ru.md#типичные-причины)

</details>

## 2. 🟢 Поймает ли `catch (ArgumentException)` исключение `ArgumentNullException`?

<details><summary>Ответ</summary>

**Да.** `ArgumentNullException` наследует от `ArgumentException`, поэтому подходит и общий обработчик. → [Базовая теория](basics.ru.md#иерархия)

</details>

## 3. 🟢 Откуда `ArgumentNullException.ThrowIfNull(name)` знает имя параметра для сообщения?

- A. Из рефлексии по стеку вызовов.
- B. Из атрибута `CallerArgumentExpression`: компилятор подставляет текст выражения.
- C. Из имени метода.
- D. Его нужно передать вторым аргументом, иначе имя будет пустым.

<details><summary>Ответ</summary>

**B.** Текст выражения `name` подставляет компилятор. Поэтому для литерала `ThrowIfNullOrEmpty("")` в сообщении окажется `""`, а не имя параметра. → [Базовая теория](basics.ru.md#проверка-аргументов-методами-throwif)

</details>

## 4. 🟢 Что вернёт метод?

```csharp
static int M()
{
    var x = 1;
    try { return x; }
    finally { x = 99; }
}
```

<details><summary>Ответ</summary>

**`1`.** Значение возврата сохраняется до `finally`; присваивание локальной переменной на него не влияет. → [Продвинутая теория](advanced.ru.md#правила-finally)

</details>

## 5. 🟢 Что из перечисленного нельзя перехватить в `catch`?

- A. `OutOfMemoryException`
- B. `StackOverflowException`
- C. `InvalidCastException`
- D. `TypeInitializationException`

<details><summary>Ответ</summary>

**B.** При переполнении стека процесс завершается. `OutOfMemoryException` перехватить можно (в примере — массив слишком большого размера). Заранее защитит `RuntimeHelpers.EnsureSufficientExecutionStack()`. → [Экспертная теория](expert.ru.md#глубокая-рекурсия)

</details>

## 6. 🟡 Чем `throw;` отличается от `throw ex;`?

<details><summary>Ответ</summary>

`throw;` сохраняет исходный стек; `throw ex;` начинает стек заново с точки повторного броска (в замере: `Origin < RethrowKeep` против одного `RethrowEx`). Бросить позже и в другом месте с сохранением стека позволяет `ExceptionDispatchInfo.Capture(ex).Throw()`. → [Продвинутая теория](advanced.ru.md#повторный-бросок)

</details>

## 7. 🟡 В каком порядке выведется текст?

```csharp
try
{
    try
    {
        try { throw new InvalidOperationException(); }
        finally { Console.Write("finally "); }
    }
    catch (InvalidOperationException) when (Log()) { }
}
catch (InvalidOperationException) { Console.Write("catch"); }

static bool Log() { Console.Write("filter "); return false; }
```

<details><summary>Ответ</summary>

**`filter finally catch`.** Сначала фильтр (поиск обработчика), потом `finally` при раскрутке стека, потом внешний `catch`. → [Продвинутая теория](advanced.ru.md#два-прохода-фильтры-до-finally)

</details>

## 8. 🟡 Две задачи упали с разными исключениями. Что получит `catch` после `await Task.WhenAll(a, b)` и где остальные ошибки?

<details><summary>Ответ</summary>

Первое исключение (исходного типа, не `AggregateException`). Все ошибки хранятся в `whenAllTask.Exception.InnerExceptions`. → [Продвинутая теория](advanced.ru.md#whenall)

</details>

## 9. 🟡 Какой тип исключения поймает `catch (InvalidOperationException)` вокруг `FailAsync().Wait()`, если `FailAsync` бросает `InvalidOperationException`?

- A. Поймает исходное.
- B. Не поймает: `Wait()` бросает `AggregateException`.
- C. Поймает только в `Debug`.
- D. Поймает только с `ConfigureAwait(false)`.

<details><summary>Ответ</summary>

**B.** `Wait()` и `Result` оборачивают исключение в `AggregateException`; `await` и `GetAwaiter().GetResult()` бросают исходное. → [Продвинутая теория](advanced.ru.md#wait-и-await)

</details>

## 10. 🟡 В `using var a = …; using var b = …;` тело бросает `ArgumentException`, `Dispose` у `b` — `InvalidOperationException`. Какое исключение дойдёт до `catch` и в каком порядке закроются ресурсы?

<details><summary>Ответ</summary>

Дойдёт `InvalidOperationException` из `Dispose` — оно заменяет исключение тела. Ресурсы закрываются в обратном порядке: сначала `b`, потом `a`. → [Продвинутая теория](advanced.ru.md#using-и-исключение-из-dispose)

</details>

## 11. 🔴 `Lazy<int>` с фабрикой, которая дважды подряд бросает и затем возвращает значение. Сколько раз вызовется фабрика при пяти обращениях к `Value` в режимах `ExecutionAndPublication` и `PublicationOnly` (все обращения оборачиваются в `try`)?

<details><summary>Ответ</summary>

В режиме по умолчанию — **один раз**: исключение кэшируется и бросается при каждом обращении. В `PublicationOnly` — **три раза** (две неудачи и одна успешная), дальше значение закэшировано. → [Экспертная теория](expert.ru.md#lazy-и-сбой-фабрики)

</details>

## 12. 🔴 Сколько раз сработает `FirstChanceException` для кода `try { try { throw new Exception(); } catch { throw; } } catch { }`?

- A. 0, так как исключение перехвачено
- B. 1
- C. 2
- D. 3

<details><summary>Ответ</summary>

**C.** Событие наступает при каждом броске, включая повторный `throw;`, и не зависит от того, будет ли исключение перехвачено. Оборачивание в новое исключение даёт то же число (два). → [Экспертная теория](expert.ru.md#первый-шанс-firstchanceexception)

</details>

## 13. 🔴 `Task.Run(async () => { await Task.Yield(); throw new OperationCanceledException(otherToken); })`. Какой статус у задачи?

- A. `Faulted`, токен не совпадает
- B. `Canceled`
- C. `RanToCompletion`
- D. зависит от того, отменён ли `otherToken`

<details><summary>Ответ</summary>

**B.** Для `async`-делегата любое `OperationCanceledException` даёт `Canceled`. Для `Task.Run(Action)` с чужим токеном было бы `Faulted`. → [Продвинутая теория](advanced.ru.md#отмена-не-является-сбоем)

</details>
