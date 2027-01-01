---
title: "06 · Проблемы с памятью: продвинутая теория"
lang: ru
track: dotnet-internals
kind: module
doc: advanced
slug: 06-memory-problems
part: 2
tags: [dotnet, clr, memory-leaks, diagnostics, finalizers, garbage-collection]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 06 · Проблемы с памятью: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~50 мин

## Финализатор: объект живёт дважды

`app.cs`:

```csharp
using System.Runtime.CompilerServices;

Report.Main = Environment.CurrentManagedThreadId;
WeakReference body = Create();
GC.Collect();
Console.WriteLine($"after the first collection: alive {body.IsAlive}");
GC.WaitForPendingFinalizers();
Console.WriteLine($"finalizer done: alive {body.IsAlive}");
GC.Collect();
Console.WriteLine($"after the second collection: alive {body.IsAlive}");

[MethodImpl(MethodImplOptions.NoInlining)]
static WeakReference Create() => new(new Report(), trackResurrection: true);

class Report
{
    public static int Main;
    ~Report() => Console.WriteLine($"  finalizer works on another thread: {Environment.CurrentManagedThreadId != Main}");
}
```

```text
  finalizer works on another thread: True
after the first collection: alive True
finalizer done: alive True
after the second collection: alive False
```

Объект с финализатором стоит в особой очереди. Первая сборка находит его ненужным, но выбросить не может: сначала должен сработать финализатор. Поэтому объект **оживает** вместе со всем, на что ссылается, переходит в старшее поколение и исчезает только при следующей сборке.

Финализаторы выполняет **один поток** на всю программу. Один медленный задерживает остальные:

`app.cs`:

```csharp
for (var i = 0; i < 5; i++) _ = new Slow();
GC.Collect();
Thread.Sleep(700);
Console.WriteLine($"finalized after 700 ms: {Slow.Done} of 5");

class Slow
{
    public static int Done;
    ~Slow() { Thread.Sleep(300); Done++; }
}
```

```text
finalized after 700 ms: 2 of 5
```

Если финализатор ждёт блокировку, которую никто не отпустит, очередь стоит вечно, и память растёт. В дампе это видно по команде `finalizequeue`.

Правила:

- финализатор пишут почти никогда: для родных ресурсов есть `SafeHandle`;
- `Dispose` вызывает `GC.SuppressFinalize(this)` — тогда второго круга не будет;
- в финализаторе нельзя обращаться к другим объектам с финализаторами: порядок не определён.

## Пул массивов

`app.cs`:

```csharp
using System.Buffers;

Measure("new", () => { var buffer = new byte[100_000]; buffer[0] = 1; });
Measure("pool", () => { byte[] buffer = ArrayPool<byte>.Shared.Rent(100_000); try { buffer[0] = 1; } finally { ArrayPool<byte>.Shared.Return(buffer); } });
Measure("not returned", () => { byte[] buffer = ArrayPool<byte>.Shared.Rent(100_000); buffer[0] = 1; });
byte[] rented = ArrayPool<byte>.Shared.Rent(100_000);
Console.WriteLine($"asked for 100000, got {rented.Length}");

static void Measure(string title, Action action)
{
    action();
    long before = GC.GetAllocatedBytesForCurrentThread();
    int gen2 = GC.CollectionCount(2);
    for (var i = 0; i < 1000; i++) action();
    Console.WriteLine($"{title}: {(GC.GetAllocatedBytesForCurrentThread() - before) / 1000} bytes, gen2 collections {GC.CollectionCount(2) - gen2}");
}
```

```text
new: 100025 bytes, gen2 collections 31
pool: 0 bytes, gen2 collections 0
not returned: 131096 bytes, gen2 collections 41
asked for 100000, got 131072
```

- Новый массив на 100 КБ ложится в LOH, отсюда десятки полных сборок.
- Из пула пришёл массив **больше** просимого: 131 072. Работать нужно с `AsSpan(0, size)`.
- Невозвращённый массив — не утечка, его уберёт сборщик, но выигрыша нет.

Опасность пула другая: вернуть массив и продолжить им пользоваться. Тогда два запроса пишут в один буфер, и покупатель видит чужой заказ. После `Return` ссылку забывают; для личных данных — `clearArray: true`.

## Дыры в куче больших объектов

`app.cs`:

```csharp
var buffers = new List<byte[]?>();
for (var i = 0; i < 2000; i++) buffers.Add(new byte[100_000]);
for (var i = 0; i < buffers.Count; i += 2) buffers[i] = null;        // every second one is free
Report("holes");
System.Runtime.GCSettings.LargeObjectHeapCompactionMode = System.Runtime.GCLargeObjectHeapCompactionMode.CompactOnce;
Report("compacted");
GC.KeepAlive(buffers);

static void Report(string title)
{
    GC.Collect();
    var large = GC.GetGCMemoryInfo(GCKind.FullBlocking).GenerationInfo[3];
    Console.WriteLine($"{title}: LOH {large.SizeAfterBytes / 1_000_000} MB, holes {large.FragmentationAfterBytes / 1_000_000} MB");
}
```

```text
holes: LOH 199 MB, holes 99 MB
compacted: LOH 100 MB, holes 0 MB
```

Занято 100 МБ, а куча — 200: свободное место есть, но кусками. Если понадобится массив больше любой дыры, куча вырастет. Уплотнение просят явно, один раз и в тихий час. Лучше лечить причину: пул одинаковых буферов или куски меньше 85 000 байт.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `HttpClient` на каждый запрос | порты и соединения | `IHttpClientFactory` или один общий |
| `DbContext` на всё время работы | отслеживает все прочитанные строки | на один запрос |
| служба Scoped внутри Singleton | живёт вечно | `IServiceScopeFactory` |
| `async`-метод без предела ожидания | незавершённая задача держит всё | тайм-аут |
| `Timer` в локальной переменной | либо исчезнет, либо останется навсегда | поле и `Dispose` |

## Связанные материалы

- [Сборщик мусора](../05-gc/overview.ru.md)
- [Потоки и пул потоков](../07-threads-and-thread-pool/overview.ru.md)
- [Делегаты и события](../../../csharp/modules/09-delegates-events-lambdas/overview.ru.md)
- [Наблюдаемость](../../../observability/overview.ru.md)

## Источники

- [Implement a Dispose method](https://learn.microsoft.com/dotnet/standard/garbage-collection/implementing-dispose)
- [ArrayPool](https://learn.microsoft.com/dotnet/api/system.buffers.arraypool-1)
- [The large object heap](https://learn.microsoft.com/dotnet/standard/garbage-collection/large-object-heap)
