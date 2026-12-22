---
title: "BenchmarkDotNet: продвинутый уровень"
lang: ru
track: csharp
kind: library
doc: advanced
slug: benchmarkdotnet
part: 2
tags: [benchmarkdotnet, globalsetup, params, baseline, dead-code-elimination, jobs]
versions: ".NET 11, C# 15; BenchmarkDotNet 0.16.0-preview.2"
status: verified
updated: 2026-12-22
---

# BenchmarkDotNet: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Основы](basics.ru.md) · **2. Продвинутый** · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы](basics.ru.md). **Время:** ~45 мин.

## Подготовка и параметры

Данные для замера готовят в `[GlobalSetup]` — он выполняется один раз и **не входит** в измеряемое время:

```csharp
[MemoryDiagnoser]
public class Bench
{
    private string _text = "";
    [GlobalSetup] public void Setup() => _text = string.Join(",", Enumerable.Range(0, 1000));

    [Benchmark(Baseline = true)] public int SplitCount() => _text.Split(',').Length;
    [Benchmark] public int SpanCount() { var n = 1; foreach (var c in _text.AsSpan()) if (c == ',') n++; return n; }
}
```

Реальный вывод (строка из 1000 чисел через запятую):

| Method | Mean | Ratio | Allocated |
|---|---|---|---|
| `SplitCount` | 6 350,5 нс | 1,00 | 39 944 B |
| `SpanCount` | 1 042,0 нс | 0,16 | **0 B** |

Подсчёт запятых по `Span` в ~6 раз быстрее и не выделяет память (в самом отчёте ноль печатается как `-`): `Split` создаёт массив строк. Это типичный выигрыш от оптимизаций из [12a · Span и память](../../modules/12a-span-and-memory/overview.ru.md). `[Params]` перебирает значения параметров (см. [основы](basics.ru.md#первый-бенчмарк)), давая отдельную строку на каждое.

## Возвращайте результат

BenchmarkDotNet «потребляет» возвращаемое значение метода, поэтому JIT не может выбросить вычисление как мёртвый код (dead code elimination, DCE). Проверка: цикл суммирования `x += i` без возврата и с возвратом дал близкие значения (`239,2 нс` и `279,4 нс`) — в этом случае JIT результат не выбросил, но полагаться на это нельзя: возвращайте значение либо используйте `Consumer`.

Случай, когда JIT вычисление всё-таки удаляет:

```csharp
[SimpleJob(warmupCount: 2, iterationCount: 5, launchCount: 1)]
public class DceBench
{
    private readonly Consumer _consumer = new();
    [Benchmark(Baseline = true)] public void NoReturn() { long x = 0; for (int i = 0; i < 1000; i++) x += i; }
    [Benchmark] public long Return() { long x = 0; for (int i = 0; i < 1000; i++) x += i; return x; }
    [Benchmark] public void Consume() { long x = 0; for (int i = 0; i < 1000; i++) x += i; _consumer.Consume(x); }
    [Benchmark] public double SqrtNoReturn() { double r = 0; for (int i = 0; i < 1000; i++) Math.Sqrt(i); return r; }
    [Benchmark] public double SqrtReturn() { double r = 0; for (int i = 0; i < 1000; i++) r += Math.Sqrt(i); return r; }
}
```

| Method | Mean | Ratio |
|---|---|---|
| `NoReturn` | 474.7 ns | 1.00 |
| `Return` | 668.9 ns | 1.42 |
| `Consume` | 730.3 ns | 1.55 |
| `SqrtNoReturn` | 435.7 ns | 0.92 |
| `SqrtReturn` | 2,639.9 ns | 5.59 |

Проверено (укороченное задание, машина была нагружена другими процессами, поэтому абсолютные числа выше, чем выше по тексту): `Math.Sqrt(i)`, результат которого не используется, выброшен — `SqrtNoReturn` стоит как пустой цикл (`Ratio 0.92`), а накопленная сумма в 5,6 раза медленнее. `Consumer.Consume(x)` (пространство имён `BenchmarkDotNet.Engines`) сохраняет значение без возврата.

## Настройка запуска

`[SimpleJob(warmupCount: 2, iterationCount: 5, launchCount: 1)]` сокращает прогон: так проверялись примеры этого материала (36 секунд на 4 бенчмарка). Для достоверных замеров оставляют значения по умолчанию — BenchmarkDotNet сам подбирает число итераций до стабильного результата.

| Параметр | Что делает |
|---|---|
| `warmupCount` | число прогревочных итераций |
| `iterationCount` | число измеряемых итераций |
| `launchCount` | число запусков процесса |
| `[Params]` | матрица параметров |

В выводе в разделе «Hints» BenchmarkDotNet сообщает о выбросах (`Outliers … 1 outlier was removed`) — шум измерений.

## Когда бенчмарк врёт

- **Debug-сборка** — отказ запуска (проверено).
- **Слишком короткий метод** — шум таймера превышает время метода; BenchmarkDotNet увеличивает число операций на итерацию автоматически.
- **Разный код с разной JIT-оптимизацией** — измеряйте на целевом .NET (tiered compilation, PGO).
- **Кэш процессора и данные** — малые наборы лежат в кэше и не показывают реальную стоимость доступа к памяти.
- **Зависимость от внешнего мира** — сеть/диск дают разброс, не относящийся к вашему коду.

## Окружение (из практики этого материала)

- BenchmarkDotNet **0.15.8** не распознал .NET 11 (`NotImplementedException: GetRuntimeVersion … NotRecognized`); 0.16.0-preview.2 запустился.
- Запуск проекта из глубокой временной папки привёл к ошибке сборки дочернего проекта («Unable to find … in C:\Users\… and its subfolders») — держите проект в обычном каталоге.
- В Debug запуск отклоняется; для проверки примеров на скорую руку использовался `DefaultConfig.Instance.WithOptions(ConfigOptions.DisableOptimizationsValidator)` — **не** для реальных замеров.

## Best practices

| Правило | Почему |
|---|---|
| Release и целевая версия .NET | реальные условия |
| `Baseline = true` и `Ratio` | сравнимость между машинами |
| `MemoryDiagnoser` всегда | выделения — самое стабильное число |
| Подготовка в `[GlobalSetup]` | замеряем только нужное |
| Возвращать результат | защита от DCE |
| Не доверять одному запуску | смотреть `StdDev`, выбросы |

## Связанные материалы

- Назад: [основы](basics.ru.md). Дальше: [эксперт](expert.ru.md).
- [19 · Производительность](../../modules/19-performance/advanced.ru.md) — стратегия и пулы.
- [12a · Span и память](../../modules/12a-span-and-memory/overview.ru.md)
- [Mapperly](../mapperly/overview.ru.md), [Dapper](../dapper/overview.ru.md) — что имеет смысл сравнивать бенчмарками.

## Источники

- [BenchmarkDotNet: Setup and cleanup](https://benchmarkdotnet.org/articles/features/setup-and-cleanup.html)
- [BenchmarkDotNet: Baseline](https://benchmarkdotnet.org/articles/features/baselines.html)
- [BenchmarkDotNet: Good practices](https://benchmarkdotnet.org/articles/guides/good-practices.html)
