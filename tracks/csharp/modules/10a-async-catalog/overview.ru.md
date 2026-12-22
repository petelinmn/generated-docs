---
title: "Справочник асинхронности .NET"
lang: ru
track: csharp
kind: module
doc: overview
slug: 10a-async-catalog
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [async-await, task, valuetask, ivaluetasksource, task-combinators, synchronization-context, configureawait, cancellation-token, timers, periodic-timer, time-provider, async-streams, iasyncenumerable, async-disposable]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Справочник асинхронности .NET

🌐 **Русский** · [English](overview.en.md)

## Коротко

Вокруг `async`/`await` в .NET — десятки инструментов: `Task`, `ValueTask` и `IValueTaskSource`, готовые задачи, `Task.Run` и `StartNew`, комбинаторы `WhenAll`, `WhenAny`, `WhenEach`, `WaitAsync`, контекст синхронизации и `ConfigureAwaitOptions`, токены отмены, пять таймеров и `TimeProvider`, асинхронные потоки с LINQ, `await using`, `Parallel.ForEachAsync`. Этот модуль — справочник по всем им: что это, когда брать, как устроено внутри, сколько стоит и где подвохи. Как работает сам `await`, объясняет [модуль 10](../10-async-await/overview.ru.md), примитивы координации — [справочник синхронизации](../18b-synchronization-catalog/overview.ru.md).

## Ключевые идеи

- `Task` по умолчанию; `ValueTask` — для горячих методов с частым синхронным завершением, и её ждут ровно один раз.
- `Task.Run` — для вычислений, а не для ввода-вывода. `StartNew` с async-лямбдой возвращает `Task<Task>`.
- `WhenAll` бросает одно исключение, все — в `task.Exception`; `WaitAsync` прекращает ожидание, но не работу.
- `ConfigureAwait(false)` в библиотеках; `.Result` в UI-контексте — взаимоблокировка.
- Для периодической async-работы — `PeriodicTimer`; таймер без ссылки собирается сборщиком мусора, а `async`-лямбда в `Timer` — это `async void`.
- `TimeProvider` делает время подменяемым: `FakeTimeProvider` проверяет задержки и таймауты за миллисекунды.
- Синхронный путь async-метода почти бесплатен (36 нс, 0 байт), асинхронный — одна коробка машины состояний и около микросекунды.

## Минимальный пример

```csharp
using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
Task<string>[] pages = [Load("a", cts.Token), Load("b", cts.Token)];
await foreach (Task<string> t in Task.WhenEach(pages))
    Console.WriteLine(await t);                     // b, then a: in completion order

using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(100));
for (int i = 0; i < 3 && await timer.WaitForNextTickAsync(cts.Token); i++)
    Console.WriteLine($"tick {i}");

static async Task<string> Load(string name, CancellationToken ct)
{
    await Task.Delay(name == "a" ? 200 : 50, ct);
    return name;
}
```

Вывод: `b`, `a`, `tick 0`, `tick 1`, `tick 2`.

## Когда применять, а когда нет

- ✅ Выбор инструмента для асинхронного кода, фоновые и периодические задачи, таймауты и отмена, тестирование кода со временем, разбор взаимоблокировок и утечек задач, ревью, подготовка к собеседованию.
- ❌ Первое знакомство с `async`/`await` — начните с [модуля 10](../10-async-await/basics.ru.md). Блокировки и сигналы между потоками — в [справочнике синхронизации](../18b-synchronization-catalog/overview.ru.md).

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | карта инструментов, типы задач и статусы, запуск, комбинаторы, отмена, пять таймеров, асинхронные потоки, `await using`, ограничение параллелизма |
| [2. Продвинутая теория](advanced.ru.md) | правила `ValueTask`, `StartNew` и `LongRunning`, `Task.Yield`, ошибки `WhenAll`, гонки, `WaitAsync`, контекст и взаимоблокировка, `ConfigureAwaitOptions`, таймаут против отмены, `TimeProvider` и `FakeTimeProvider`, асинхронный LINQ |
| [3. Экспертная теория](expert.ru.md) | машина состояний и builder, кешированные задачи, шаблон awaiter, `IValueTaskSource`, пуловый builder, таймеры внутри, замеры, справочник, подвохи, code review, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md): повтор с задержкой, debounce, один запрос на ключ, хеджирование, слияние потоков, асинхронное событие |
| 5. Запускаемые примеры | [code/Examples](code/Examples/Ex01_TaskTypes.cs) |
| 6. Тесты | [code/Tests](code/Tests/Tests.cs): `dotnet test` в `code/` |

## Связанные материалы

- Пререквизиты: [10 · Async/await](../10-async-await/overview.ru.md)
- Рядом: [18b · Справочник механизмов синхронизации](../18b-synchronization-catalog/overview.ru.md), [18a · Примитивы синхронизации](../18a-synchronization-primitives/overview.ru.md), [09a · Дата и время](../09a-date-and-time/overview.ru.md) — `TimeProvider`
- Дальше: [18 · Многопоточность](../18-concurrency/overview.ru.md), [19 · Производительность](../19-performance/overview.ru.md)
- Аналоги: [JavaScript](../../../javascript/modules/12-promises-and-async-await/overview.ru.md), [Python](../../../python/modules/14-asyncio/overview.ru.md), [Rust](../../../rust/modules/13-async-and-tokio/overview.ru.md), [Go](../../../golang/modules/09-goroutines-and-channels/overview.ru.md)
- Все операторы: [07a · Каталог операторов LINQ](../07a-linq-operators-catalog/overview.ru.md) — поведение, выполнение и стоимость
- Справочник: [08a · Справочник исключений и обработки ошибок .NET](../08a-exceptions-catalog/overview.ru.md)
