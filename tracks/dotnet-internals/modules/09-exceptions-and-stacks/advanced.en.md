---
title: "09 · Exceptions and the stack: advanced"
lang: en
track: dotnet-internals
kind: module
doc: advanced
slug: 09-exceptions-and-stacks
part: 3
tags: [dotnet, clr, exceptions, stack-trace, crash]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 09 · Exceptions and the stack: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~40 min

## How much an exception costs

`app.cs`:

```csharp
using System.Diagnostics;

string[] texts = ["12", "tea"];
foreach (string text in texts)
{
    Measure($"Parse(\"{text}\")", () => { try { return int.Parse(text); } catch (FormatException) { return 0; } });
    Measure($"TryParse(\"{text}\")", () => int.TryParse(text, out int value) ? value : 0);
}
Measure("20 frames deep", () => { try { return Deep(20); } catch (FormatException) { return 0; } });

static int Deep(int depth) => depth == 0 ? throw new FormatException() : Deep(depth - 1) + 1;

static void Measure(string title, Func<int> action)
{
    for (var i = 0; i < 300; i++) { action(); if (i % 3 == 0) Thread.Sleep(1); }
    double best = double.MaxValue;
    for (var round = 0; round < 300; round++)
    {
        long start = Stopwatch.GetTimestamp();
        for (var i = 0; i < 100; i++) action();
        best = Math.Min(best, Stopwatch.GetElapsedTime(start).TotalNanoseconds / 100);
    }
    Console.WriteLine($"{title,-17} {best,8:0} ns");
}
```

```text
Parse("12")             12 ns
TryParse("12")          11 ns
Parse("tea")          2450 ns
TryParse("tea")          8 ns
20 frames deep       12554 ns
```

The numbers are from one machine. A check without an exception takes nanoseconds, an exception thousands of them, and the deeper the stack the more expensive: every frame has to be found, checked, written to the trace. A rare failure does not notice it. An exception on every tenth input does:

`app.cs`:

```csharp
using System.Diagnostics;

string[] lines = [.. Enumerable.Range(0, 20_000).Select(i => i % 10 == 0 ? "bad" : $"{i}")];
foreach (var (title, sum) in new (string, Func<string[], long>)[] { ("warm-up", WithCatch), ("catch", WithCatch), ("warm-up", WithTry), ("TryParse", WithTry) })
{
    long start = Stopwatch.GetTimestamp();
    long result = sum(lines);
    if (title != "warm-up") Console.WriteLine($"{title}: {result}, {Stopwatch.GetElapsedTime(start).TotalMilliseconds:0.0} ms");
}

static long WithCatch(string[] lines) { long sum = 0; foreach (string line in lines) try { sum += int.Parse(line); } catch (FormatException) { } return sum; }
static long WithTry(string[] lines) { long sum = 0; foreach (string line in lines) if (int.TryParse(line, out int value)) sum += value; return sum; }
```

```text
catch: 180000000, 7.1 ms
TryParse: 180000000, 0.2 ms
```

## Exceptions nobody sees

`app.cs`:

```csharp
int count = 0;
AppDomain.CurrentDomain.FirstChanceException += (_, e) => count++;
string[] lines = ["12", "tea", "7", "-", "30"];
int sum = 0;
foreach (string line in lines)
    try { sum += int.Parse(line); } catch (FormatException) { }
Console.WriteLine($"sum {sum}, hidden exceptions {count}");
```

```text
sum 49, hidden exceptions 2
```

`FirstChanceException` fires on every exception, even a caught one. The counter `dotnet.exceptions` shows the same from outside. Thousands a second during "normal" work are a reason to look for a `catch` without a log: it both slows things down and hides the error.

## An exception from another thread

`app.cs`:

```csharp
using System.Runtime.ExceptionServices;

ExceptionDispatchInfo? saved = null;
var thread = new Thread(() => { try { Shop.Reserve(); } catch (Exception error) { saved = ExceptionDispatchInfo.Capture(error); } });
thread.Start();
thread.Join();
try { saved!.Throw(); }
catch (InvalidOperationException error)
{
    Console.WriteLine($"{error.Message}, source visible: {error.StackTrace!.Contains("Shop.Reserve")}");
}
Task all = Task.WhenAll(Task.FromException(new TimeoutException("bank")), Task.FromException(new IOException("disk")));
try { await all; }
catch (Exception error) { Console.WriteLine($"await: {error.Message}, all: {string.Join(", ", all.Exception!.InnerExceptions.Select(e => e.Message))}"); }

static class Shop { public static void Reserve() => throw new InvalidOperationException("no tea"); }
```

```text
no tea, source visible: True
await: bank, all: bank, disk
```

- `ExceptionDispatchInfo` keeps an exception together with its trace and throws it in another place. `await` works this way.
- `await Task.WhenAll(…)` throws only the **first** exception. The rest are in `all.Exception`.

## A short trace

`app.cs`:

```csharp
using System.Diagnostics;
using System.Runtime.CompilerServices;

try { Reserve(7); }
catch (Exception error)
{
    foreach (string line in error.StackTrace!.Split('\n'))
        Console.WriteLine(line.Trim().Split(" in ")[0]);
}

[MethodImpl(MethodImplOptions.NoInlining)]
static void Reserve(int count) => Check.Positive(count - 10);

static class Check
{
    [StackTraceHidden]
    public static void Positive(int value) { if (value <= 0) Throw(value); }
    [StackTraceHidden]
    private static void Throw(int value) => throw new ArgumentOutOfRangeException(nameof(value), value, null);
}
```

```text
at Program.<<Main>$>g__Reserve|0_0(Int32 count)
at Program.<Main>$(String[] args)
```

`[StackTraceHidden]` removes service check methods from the trace: the reader sees their own one at once. Besides, a `throw` in a separate method helps inlining.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| `catch (Exception e) { log(e.Message); }` | no type, trace, reason | write the whole `e` |
| an exception for control flow | slow and unclear | `if`, a result |
| `catch (OperationCanceledException)` as an error | false alarms | a cancellation is an ordinary outcome |
| catching and returning `null` | a failure far from the reason | let the exception pass |
| `AggregateException` is not unwrapped | "One or more errors" in the log | `await` or `Flatten()` |

## Related materials

- [Diagnostics tools](../10-diagnostics-tools/overview.en.md)
- [How async works](../08-async-internals/overview.en.md)
- [Exceptions in C#](../../../csharp/modules/08-exceptions/overview.en.md)

## Sources

- [ExceptionDispatchInfo](https://learn.microsoft.com/dotnet/api/system.runtime.exceptionservices.exceptiondispatchinfo)
- [StackTraceHiddenAttribute](https://learn.microsoft.com/dotnet/api/system.diagnostics.stacktracehiddenattribute)
- [Best practices for exceptions](https://learn.microsoft.com/dotnet/standard/exceptions/best-practices-for-exceptions)
