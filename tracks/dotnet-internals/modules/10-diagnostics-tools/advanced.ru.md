---
title: "10 · Инструменты диагностики: продвинутая теория"
lang: ru
track: dotnet-internals
kind: module
doc: advanced
slug: 10-diagnostics-tools
part: 3
tags: [dotnet, clr, diagnostics, eventpipe, dotnet-trace, dotnet-counters, dotnet-dump]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 10 · Инструменты диагностики: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~50 мин

## Свои события

Метрика говорит «сколько», событие — «что именно». `EventSource` почти ничего не стоит, пока его не слушают.

`app.cs`:

```csharp
#:property PublishAot=false
using System.Diagnostics.Tracing;

for (var i = 1; i <= 3; i++)
{
    ShopEvents.Log.OrderCreated(1000 + i, 900 * i);
    Thread.Sleep(100);
}

[EventSource(Name = "Shop-Orders")]
sealed class ShopEvents : EventSource
{
    public static readonly ShopEvents Log = new();
    [Event(1, Level = EventLevel.Informational)]
    public void OrderCreated(int id, int total) => WriteEvent(1, id, total);
}
```

```bash
dotnet build app.cs -c Release -o out > build.txt
dotnet-trace collect --providers Shop-Orders --format NetTrace -o shop.nettrace -- dotnet out/app.dll | grep -iE "Shop-Orders|completed"
ls -la shop.nettrace | awk '{print ($5 > 1000 ? "the trace is written" : "empty")}'
```

```text
Shop-Orders                             0x0000000000000000  Informational(4)    --providers
Trace completed.
the trace is written
```

Событие из бизнес-кода ложится на ту же шкалу времени, что сборки мусора и стеки: видно, что происходило во время медленного заказа.

Полезные наборы `dotnet-trace collect`:

| Ключ | Что внутри |
|---|---|
| `--profile dotnet-sampled-thread-time` | стеки всех потоков |
| `--profile gc-verbose` | сборки и образцы выделений |
| `--profile gc-collect` | только сборки, почти без нагрузки |
| `--providers Имя:маска:уровень` | любые события |
| `-- dotnet app.dll` | начать с запуска программы |

## Слушать изнутри

Те же события среды может читать сама программа:

`app.cs`:

```csharp
#:property PublishAot=false
using System.Diagnostics.Tracing;

using var listener = new RuntimeListener();
for (var i = 0; i < 3; i++) GC.Collect(i);
Thread.Sleep(200);

sealed class RuntimeListener : EventListener
{
    protected override void OnEventSourceCreated(EventSource source)
    {
        if (source.Name == "Microsoft-Windows-DotNETRuntime")
            EnableEvents(source, EventLevel.Informational, (EventKeywords)0x1);     // 0x1 = GC
    }
    protected override void OnEventWritten(EventWrittenEventArgs e)
    {
        if (e.EventName!.StartsWith("GCStart"))
            Console.WriteLine($"{e.EventName}: generation {e.Payload![1]}, reason {e.Payload[2]}");
    }
}
```

```text
GCStart_V2: generation 0, reason 1
GCStart_V2: generation 1, reason 1
GCStart_V2: generation 2, reason 1
```

`app.cs`:

```csharp
#:property PublishAot=false
using System.Diagnostics.Tracing;

using var watch = new AllocationWatch();
for (var i = 0; i < 20_000; i++) _ = new byte[200];
for (var i = 0; i < 2_000; i++) _ = new string('x', 1000);
Thread.Sleep(300);
foreach (var (type, size) in watch.Sizes.OrderByDescending(pair => pair.Value).Take(2))
    Console.WriteLine($"{type}: about {Math.Round(size / 1_000_000.0)} MB");

sealed class AllocationWatch : EventListener
{
    public System.Collections.Concurrent.ConcurrentDictionary<string, long> Sizes { get; } = new();
    protected override void OnEventSourceCreated(EventSource source)
    {
        if (source.Name == "Microsoft-Windows-DotNETRuntime") EnableEvents(source, EventLevel.Verbose, (EventKeywords)0x1);
    }
    protected override void OnEventWritten(EventWrittenEventArgs e)
    {
        if (e.EventName!.StartsWith("GCAllocationTick"))
            Sizes.AddOrUpdate((string)e.Payload![5]!, Convert.ToInt64(e.Payload[3]), (_, sum) => sum + Convert.ToInt64(e.Payload[3]));
    }
}
```

```text
System.Byte[]: about 5 MB
System.String: about 4 MB
```

Событие `GCAllocationTick` приходит примерно на каждые 100 КБ выделений: это образец, а не полный список, поэтому в тексте «около». Так можно узнать, какой тип выделяют чаще, прямо в рабочей системе.

## Читать дамп

`app.cs`:

```csharp
#:property PublishAot=false
var gate = new SemaphoreSlim(0);
Task[] waiting = [.. Enumerable.Range(0, 3).Select(_ => Orders.Save(gate))];
Console.WriteLine($"ready {Environment.ProcessId}");
await Task.WhenAny(Task.WhenAll(waiting), Task.Delay(20_000));

static class Orders
{
    public static async Task Save(SemaphoreSlim gate)
    {
        await gate.WaitAsync();
        Console.WriteLine("saved");
    }
}
```

```bash
dotnet build app.cs -c Release -o out > build.txt
dotnet out/app.dll > log.txt 2>&1 & echo $! > job.txt
sleep 3
dotnet-dump collect -p $(grep -oE '[0-9]+' log.txt) --type Heap -o app.dmp > dump.txt
dotnet-dump analyze app.dmp -c "dumpasync" -c exit | grep -v '^$' | tail -12 | cut -c1-120
dotnet-dump analyze app.dmp -c "eeheap -gc" -c exit | grep -E "GC Heap Size|GC Allocated" | cut -c1-80
kill $(cat job.txt)
```

```text
STACK 3
00000225a2096318 00007ffb70997dc0 ( ) System.Threading.SemaphoreSlim+TaskNode
  00000225a2096370 00007ffb7099fd90 (0) Orders+<Save>d__0
    00000225a2097038 00007ffb709c5478 ( ) System.Threading.Tasks.Task+WhenAllPromise
      00000225a2098868 00007ffb709cf648 ( ) System.Threading.Tasks.Task+TwoTaskWhenAnyPromise<System.Threading.Tasks.Tas
        00000225a20988c0 00007ffb709cfc80 (0) Program+<<Main>$>d__0
          00000225a2098940 00007ffb709d0928 () System.Threading.Tasks.Task+SetOnInvokeMres
STACK 4
00000225a2097098 00007ffb709c5a58 ( ) System.Threading.Tasks.Task+DelayPromise
  00000225a2098868 00007ffb709cf648 ( ) System.Threading.Tasks.Task+TwoTaskWhenAnyPromise<System.Threading.Tasks.Task>
    00000225a20988c0 00007ffb709cfc80 (0) Program+<<Main>$>d__0
      00000225a2098940 00007ffb709d0928 () System.Threading.Tasks.Task+SetOnInvokeMres
GC Allocated Heap Size:    Size: 0xa80b0 (688304) bytes.
```

`dumpasync` показывает то, чего нет в стеках потоков: методы, которые **ждут**. Читаем: `Save` ждёт семафор, его ждёт `WhenAll`, того — главный метод. Потоков при этом ни одного.

| Команда | Вопрос |
|---|---|
| `clrthreads`, `clrstack -all` | что делают потоки |
| `pe` | какое исключение |
| `syncblk` | кто держит `lock` на объекте |
| `dumpasync` | какие async-методы не закончились |
| `eeheap -gc`, `dumpheap -stat` | чем занята куча |

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| трасса на час | гигабайты | 10–30 секунд в нужный момент |
| метка с номером покупателя в метрике | миллионы рядов | метка с малым числом значений |
| дамп с другой версии среды | не читается | тот же SDK, `setsymbolserver` |
| два снимка без нагрузки между ними | разницы нет | нагрузить между снимками |
| сравнение с «обычным» по памяти | спор о числах | хранить графики за недели |

## Связанные материалы

- [Проблемы с памятью](../06-memory-problems/overview.ru.md)
- [Разбор инцидентов](../12-investigations/overview.ru.md)
- [Наблюдаемость](../../../observability/overview.ru.md)
- [Наблюдаемость в .NET](../../../csharp/modules/22-observability/overview.ru.md)
- [Kubernetes](../../../kubernetes/overview.ru.md)

## Источники

- [EventPipe](https://learn.microsoft.com/dotnet/core/diagnostics/eventpipe)
- [Getting started with EventSource](https://learn.microsoft.com/dotnet/core/diagnostics/eventsource-getting-started)
- [dotnet-dump](https://learn.microsoft.com/dotnet/core/diagnostics/dotnet-dump)
