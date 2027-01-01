---
title: "Exercises: 09 · Exceptions and the stack"
lang: en
track: dotnet-internals
kind: module
doc: exercises
slug: 09-exceptions-and-stacks
part: 3
tags: [dotnet, clr, exceptions, stack-trace, crash]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Exercises: 09 · Exceptions and the stack

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. Parsing a file

**Task:** in a file of 20,000 lines every tenth is damaged. Compare `Parse` with `catch` and `TryParse`.

<details>
<summary>Hint</summary>


Warm up both variants before measuring.


</details>

<details>
<summary>Solution</summary>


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

2000 exceptions took almost all the time. If lines are rarely damaged, the difference is unnoticeable, but `TryParse` is still more honest: a damaged line is expected here.


</details>

## 2. Correct a handler

**Task:** find four problems.

```csharp
try { await bank.PayAsync(order); }
catch (Exception e)
{
    logger.LogError(e.Message);
    throw e;
}
```

<details>
<summary>Hint</summary>


Cancellation, the log, the trace, the sense.


</details>

<details>
<summary>Solution</summary>

1. `OperationCanceledException` gets to the log as an error: `catch (Exception e) when (e is not OperationCanceledException)`.
2. `LogError(e.Message)` loses the type and the trace: `LogError(e, "Payment of order {Order} failed", order.Id)`.
3. `throw e;` erases the place: `throw;`.
4. The one above writes the error down too: either a log here or `throw`, but not both. If the order number is needed, wrap it in your own exception without logging.

</details>

## 3. A service disappears

**Task:** a container restarts once a day, the log is empty, the code is 134. Make a plan.

<details>
<summary>Hint</summary>


What was not in the log and why?


</details>

<details>
<summary>Solution</summary>

134 means that the process aborted itself: an unhandled exception, `FailFast` or a stack overflow. The record could stay only in the error stream (stderr): check the log of the container itself.

Next: turn on `DOTNET_DbgEnableMiniDump=1` with a file on a volume, add `UnhandledException` with an immediate write. After the next crash use `dotnet-dump analyze`, `pe`, `clrstack`. Frequent finds: an exception in `async void`, in your own thread, recursion over nested data.

</details>
