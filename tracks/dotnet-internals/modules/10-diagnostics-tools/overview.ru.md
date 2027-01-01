---
title: "10 · Инструменты диагностики"
lang: ru
track: dotnet-internals
kind: module
doc: overview
slug: 10-diagnostics-tools
part: 3
levels: [1, 2, 3, 4]
tags: [dotnet, clr, diagnostics, eventpipe, dotnet-trace, dotnet-counters, dotnet-dump]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 10 · Инструменты диагностики

🌐 **Русский** · [English](overview.en.md)

> Среда сама рассказывает о себе: метрики, события, стеки, память. Ничего добавлять в программу не нужно — нужно знать, какой инструмент на какой вопрос отвечает.

## Коротко

Модуль о наборе `dotnet-*`: счётчики, трассы, стеки, снимки кучи и дампы, и о том, как пользоваться ими в контейнере.

## Ключевые идеи

- Инструменты подключаются к работающей программе через канал диагностики; перезапуск не нужен.
- От дешёвого к дорогому: счётчики → стеки → трасса → снимок кучи → дамп.
- Счётчики отвечают «что не так», трасса — «где время», дамп — «что в памяти».
- Свои метрики и события видны теми же инструментами.

## Минимальный пример

Программа, за которой наблюдают:

`app.cs`:

```csharp
#:property PublishAot=false
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Runtime.CompilerServices;

Console.WriteLine($"ready {Environment.ProcessId}");
var meter = new Meter("Shop.Orders");
Counter<int> orders = meter.CreateCounter<int>("shop.orders.created");
var time = Stopwatch.StartNew();
while (time.Elapsed < TimeSpan.FromSeconds(30))
{
    Shop.Price(1001);
    Shop.Report();
    orders.Add(1);
}

static class Shop
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static double Price(int id)
    {
        double price = 0;
        for (var i = 1; i < 200_000; i++) price += Math.Sqrt(id * i);
        return price;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static string Report() => string.Join(",", Enumerable.Range(0, 2000));
}
```

```bash
dotnet build app.cs -c Release -o out > build.txt
dotnet out/app.dll > log.txt 2>&1 & echo $! > job.txt
sleep 2
cat log.txt
```

```text
ready 33656
```

```bash
pid=$(grep -oE '[0-9]+' log.txt)
dotnet-counters collect -p $pid --counters "System.Runtime,Shop.Orders" --duration 00:00:05 --format csv -o counters.csv > log1.txt
grep -E 'orders|total_allocated|collections.*gen0|user' counters.csv | tail -4 | cut -d, -f3-
```

```text
dotnet.gc.heap.total_allocated (By / 1 sec),Rate,35241544
dotnet.gc.collections ({collection} / 1 sec)[gc.heap.generation=gen0],Rate,3
dotnet.process.cpu.time (s / 1 sec)[cpu.mode=user],Rate,0.96875
shop.orders.created (Count / 1 sec),Rate,1974
```

За секунду: 1 процессор занят, 36 МБ выделений, 2000 заказов. Последняя строка — метрика самой программы.

## Когда применять и когда нет

| Вопрос | Инструмент |
|---|---|
| всё ли в порядке | `dotnet-counters`, [метрики в системе наблюдения](../../../observability/overview.ru.md) |
| на что уходит процессор | `dotnet-trace` |
| почему зависло | `dotnet-stack` |
| что занимает память | `dotnet-gcdump`, `dotnet-dump` |
| сравнить два алгоритма | не сюда: BenchmarkDotNet |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | какой инструмент на какой вопрос отвечает |
| [2. Продвинутая теория](advanced.ru.md) | трассы, свои события и метрики, чтение дампа |
| [3. Экспертная теория](expert.ru.md) | порт диагностики, контейнеры, `dotnet-monitor`, справочник, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn dotnet-internals 10-diagnostics-tools level 5` |
| 6. Тесты | пока не создан — `/learn dotnet-internals 10-diagnostics-tools level 6` |

## Связанные материалы

- [Проблемы с памятью](../06-memory-problems/overview.ru.md)
- [Разбор инцидентов](../12-investigations/overview.ru.md)
- [Наблюдаемость](../../../observability/overview.ru.md)
- [Наблюдаемость в .NET](../../../csharp/modules/22-observability/overview.ru.md)
- [Kubernetes](../../../kubernetes/overview.ru.md)
