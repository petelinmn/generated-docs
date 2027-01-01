---
title: "08 · Устройство async"
lang: ru
track: dotnet-internals
kind: module
doc: overview
slug: 08-async-internals
part: 2
levels: [1, 2, 3, 4]
tags: [dotnet, clr, async-await, task, value-task, execution-context]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 08 · Устройство async

🌐 **Русский** · [English](overview.en.md)

> Метод с `await` — это метод, который умеет прерваться, запомнить место и переменные и продолжить потом, возможно, в другом потоке. Вся хитрость в том, где хранится закладка.

## Коротко

Модуль о том, что компилятор и среда делают из `async`, когда `await` ничего не стоит, а когда выделяет память, и что изменилось в .NET 11.

## Ключевые идеи

- До первого настоящего ожидания `async`-метод выполняется как обычный, в том же потоке.
- Компилятор превращает метод в **конечный автомат**: номер шага и переменные в полях.
- Если ждать нечего, остановки нет.
- Вместе с продолжением едет **ExecutionContext** — с ним `AsyncLocal`.
- В .NET 11 работу автомата может взять на себя сама среда (runtime async).

## Минимальный пример

`app.cs`:

```csharp
Console.WriteLine($"1 {Where()}");
int total = await Load();
Console.WriteLine($"4 {Where()}, total {total}");

static async Task<int> Load()
{
    Console.WriteLine($"2 {Where()}");
    await Task.Delay(50);
    Console.WriteLine($"3 {Where()}");
    return 900;
}

static string Where() => Thread.CurrentThread.IsThreadPoolThread ? "pool thread" : "main thread";
```

```text
1 main thread
2 main thread
3 pool thread
4 pool thread, total 900
```

Строки 1 и 2 — в главном потоке: вызов `async`-метода сам по себе поток не меняет. Меняет его ожидание.

## Когда применять и когда нет

| Вопрос | Ответ |
|---|---|
| обычный код | `async Task`, `await`, ничего больше |
| метод почти всегда отвечает сразу | `ValueTask<T>` |
| библиотека | `ConfigureAwait(false)` |
| вычисление без ожидания | `async` не нужен |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | что происходит на `await`, конечный автомат |
| [2. Продвинутая теория](advanced.ru.md) | выделения, `ValueTask`, контексты |
| [3. Экспертная теория](expert.ru.md) | async внутри среды в .NET 11, источники задач, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn dotnet-internals 08-async-internals level 5` |
| 6. Тесты | пока не создан — `/learn dotnet-internals 08-async-internals level 6` |

## Связанные материалы

- [Потоки и пул потоков](../07-threads-and-thread-pool/overview.ru.md)
- [Среда выполнения и IL](../01-runtime-and-il/overview.ru.md)
- [async/await в C#](../../../csharp/modules/10-async-await/overview.ru.md)
- [Python: asyncio](../../../python/overview.ru.md)
- [Параллельность в Go](../../../go-concurrency/overview.ru.md)
