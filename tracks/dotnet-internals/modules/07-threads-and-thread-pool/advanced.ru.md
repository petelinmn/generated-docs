---
title: "07 · Потоки и пул потоков: продвинутая теория"
lang: ru
track: dotnet-internals
kind: module
doc: advanced
slug: 07-threads-and-thread-pool
part: 2
tags: [dotnet, clr, threads, thread-pool, concurrency, locks]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 07 · Потоки и пул потоков: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~50 мин

## Очереди пула

У пула есть одна общая очередь и своя маленькая у каждого потока.

`app.cs`:

```csharp
ThreadPool.SetMinThreads(1, 1);
ThreadPool.SetMaxThreads(1, 1);
using var done = new CountdownEvent(6);
ThreadPool.QueueUserWorkItem(_ =>
{
    for (var i = 1; i <= 3; i++) { int n = i; ThreadPool.QueueUserWorkItem(_ => Say($"global {n}"), null); }
    for (var i = 1; i <= 3; i++) { int n = i; ThreadPool.QueueUserWorkItem<object?>(_ => Say($"local {n}"), null, preferLocal: true); }
});
done.Wait();

void Say(string text) { Console.WriteLine(text); done.Signal(); }
```

```text
local 3
local 2
local 1
global 1
global 2
global 3
```

- Дела из **своей** очереди поток берёт с конца: последнее положенное, скорее всего, ещё в кэше процессора.
- Из **общей** — по порядку.
- Без своих и общих дел поток **крадёт** с начала чужой очереди.

`Task.Run` внутри задачи пула кладёт в свою очередь, снаружи — в общую. Отсюда правило: порядок выполнения задач не определён, и полагаться на него нельзя.

## Сколько потоков

До минимума потоки создаются сразу. Выше решает алгоритм, который пробует прибавить или убавить поток и смотрит, выросла ли скорость (hill climbing). Если все стоят, раз в полсекунды добавляется один. Когда поток ждёт именно задачу (`.Result`, `.Wait`), пул это видит и добавляет быстрее; про `Thread.Sleep` и блокирующий драйвер он не знает.

## Взаимная блокировка

Одна операция берёт склад, потом деньги; другая — наоборот.

`app.cs`:

```csharp
#:property PublishAot=false
Lock stock = new(), money = new();
var first = new Thread(Reserve) { Name = "reserve" };
var second = new Thread(Refund) { Name = "refund" };
first.Start(); second.Start();
Console.WriteLine($"ready {Environment.ProcessId}");
if (!first.Join(TimeSpan.FromSeconds(20))) Environment.Exit(1);

void Reserve() { lock (stock) { Thread.Sleep(100); lock (money) { } } }
void Refund() { lock (money) { Thread.Sleep(100); lock (stock) { } } }
```

Программа молчит. Стеки потоков снимает `dotnet-stack`:

```bash
dotnet build app.cs -c Release -o out > build.txt
dotnet out/app.dll > log.txt &
until grep -q ready log.txt; do sleep 0.3; done
sleep 1
dotnet-stack report -p $(grep -oE '[0-9]+' log.txt) | grep -B8 -E 'Reserve|Refund' | sed 's/^ *//' | cut -c1-110
kill %1
```

```text
Thread (0x9458):
[Native Frames]
System.Private.CoreLib!System.Threading.WaitHandle.WaitForMultipleObjectsIgnoringSyncContext(int*,int32,bool,i
System.Private.CoreLib!System.Threading.WaitHandle.WaitOneNoCheck(int32,bool,class System.Object,value class W
System.Private.CoreLib!System.Threading.Lock.TryEnterSlow(int32,int32)
System.Private.CoreLib!System.Threading.Lock.EnterAndGetCurrentThreadId()
System.Private.CoreLib!System.Threading.Lock.EnterScope()
app!Program+<>c__DisplayClass0_0.<<Main>$>g__Reserve|0()
--

Thread (0x9500):
[Native Frames]
System.Private.CoreLib!System.Threading.WaitHandle.WaitForMultipleObjectsIgnoringSyncContext(int*,int32,bool,i
System.Private.CoreLib!System.Threading.WaitHandle.WaitOneNoCheck(int32,bool,class System.Object,value class W
System.Private.CoreLib!System.Threading.Lock.TryEnterSlow(int32,int32)
System.Private.CoreLib!System.Threading.Lock.EnterAndGetCurrentThreadId()
System.Private.CoreLib!System.Threading.Lock.EnterScope()
app!Program+<>c__DisplayClass0_0.<<Main>$>g__Refund|1()
```

Читаем: `Reserve` стоит в `Lock.EnterScope`, и `Refund` тоже. Оба ждут вторую блокировку и держат первую.

Исправления по порядку предпочтения:

1. одна блокировка вместо двух;
2. **всегда один порядок**: сначала склад, потом деньги;
3. `TryEnter` с временем ожидания и повтором;
4. под блокировкой не вызывать чужой код и события.

## Данные потока

`app.cs`:

```csharp
var number = new ThreadLocal<int>(() => 0, trackAllValues: true);
Parallel.For(0, 1000, new ParallelOptions { MaxDegreeOfParallelism = 4 }, _ => number.Value++);
Console.WriteLine($"sum of own counters: {number.Values.Sum()}");

Cart.Current = "anna";
await Task.Run(() => Console.WriteLine($"another thread sees: {Cart.Current ?? "nothing"}"));

static class Cart { [ThreadStatic] public static string? Current; }
```

```text
sum of own counters: 1000
another thread sees: nothing
```

`ThreadLocal<T>` даёт каждому потоку свой счётчик — без блокировок, сумма в конце. Но «данные запроса» в `[ThreadStatic]` хранить нельзя: после `await` запрос продолжит другой поток, а этот займётся чужим. Для запроса есть [`AsyncLocal`](../08-async-internals/overview.ru.md).

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `SetMinThreads(1000)` навсегда | тысяча потоков, переключения | временно, пока убирают блокировки |
| `Parallel.ForEach` с `async`-лямбдой | не ждёт окончания | `Parallel.ForEachAsync` |
| блокировка на время запроса к сети | все ждут сеть | скопировать данные, выйти, затем запрос |
| `ConcurrentDictionary` и «проверить, потом добавить» | гонка между шагами | `GetOrAdd`, `AddOrUpdate` |
| исключение в своём потоке | завершает процесс | `try/catch` внутри |

## Связанные материалы

- [Устройство async](../08-async-internals/overview.ru.md)
- [Проблемы с памятью](../06-memory-problems/overview.ru.md)
- [Примитивы синхронизации](../../../csharp/modules/18a-synchronization-primitives/overview.ru.md)
- [Операционные системы](../../../operating-systems/overview.ru.md)
- [Параллельность в Go](../../../go-concurrency/overview.ru.md)

## Источники

- [Debug a deadlock](https://learn.microsoft.com/dotnet/core/diagnostics/debug-deadlock)
- [dotnet-stack](https://learn.microsoft.com/dotnet/core/diagnostics/dotnet-stack)
- [Threading configuration](https://learn.microsoft.com/dotnet/core/runtime-config/threading)
