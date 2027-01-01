---
title: "04 · JIT-компиляция"
lang: ru
track: dotnet-internals
kind: module
doc: overview
slug: 04-jit
part: 1
levels: [1, 2, 3, 4]
tags: [dotnet, clr, jit, tiered-compilation, pgo, performance]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 04 · JIT-компиляция

🌐 **Русский** · [English](overview.en.md)

> Метод компилируется дважды: сначала быстро и просто, чтобы программа скорее запустилась, потом — хорошо, если его вызывают часто. Второй раз компилятор уже знает, как метод используют.

## Коротко

Модуль о том, как IL превращается в машинный код, почему первый запрос к сервису медленный, а сотый быстрый, и как увидеть, что получилось.

## Ключевые идеи

- **Уровень 0** — быстрая компиляция без оптимизаций при первом вызове.
- **Уровень 1** — оптимизированный код в фоне после 30 вызовов.
- Между ними среда собирает **профиль**: какие типы приходят, какая ветка чаще (PGO).
- **Встраивание** — тело маленького метода подставляется на место вызова; за ним открываются остальные оптимизации.
- Библиотеки .NET приходят заранее скомпилированными (ReadyToRun).

## Минимальный пример

`app.cs`:

```csharp
using System.Diagnostics;

for (var round = 1; round <= 5; round++)
{
    long start = Stopwatch.GetTimestamp();
    for (var i = 0; i < 20_000; i++) Parser.Number("1001");
    Console.WriteLine($"round {round}: {Stopwatch.GetElapsedTime(start).TotalNanoseconds / 20_000:0} ns per call");
    Thread.Sleep(200);
}

static class Parser
{
    public static int Number(ReadOnlySpan<char> text)
    {
        int value = 0;
        foreach (char c in text) value = value * 10 + (c - '0');
        return value;
    }
}
```

```text
round 1: 377 ns per call
round 2: 7 ns per call
round 3: 8 ns per call
round 4: 2 ns per call
round 5: 3 ns per call
```

Одинаковая работа в первом круге намного дороже: он включает компиляцию и неоптимизированный код.

## Когда применять и когда нет

| Ситуация | Что делать |
|---|---|
| медленный первый запрос | прогрев, ReadyToRun |
| измерение скорости | BenchmarkDotNet: он ждёт уровня 1 |
| нужен мгновенный запуск | Native AOT |
| обычный код | ничего: JIT работает сам |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | когда метод становится машинным кодом и почему второй запуск быстрее |
| [2. Продвинутая теория](advanced.ru.md) | чтение ассемблера, встраивание, проверки границ, PGO |
| [3. Экспертная теория](expert.ru.md) | OSR, анализ убегания, ReadyToRun, переменные настройки, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn dotnet-internals 04-jit level 5` |
| 6. Тесты | пока не создан — `/learn dotnet-internals 04-jit level 6` |

## Связанные материалы

- [Среда выполнения и IL](../01-runtime-and-il/overview.ru.md)
- [Типы в памяти](../03-type-system-and-layout/overview.ru.md)
- [Производительность](../../../csharp/modules/19-performance/overview.ru.md)
- [Компиляторы](../../../compilers/overview.ru.md)
- [Архитектура компьютера](../../../computer-architecture/overview.ru.md)
