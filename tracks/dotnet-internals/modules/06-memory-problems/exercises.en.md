---
title: "Exercises: 06 · Memory problems"
lang: en
track: dotnet-internals
kind: module
doc: exercises
slug: 06-memory-problems
part: 2
tags: [dotnet, clr, memory-leaks, diagnostics, finalizers, garbage-collection]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Exercises: 06 · Memory problems

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. A cancellation that does not let go

**Task:** explain the output and find what holds the buffers.

<details>
<summary>Hint</summary>


How long does the `CancellationTokenSource` of the service stop live?


</details>

<details>
<summary>Solution</summary>


`app.cs`:

```csharp
using var stop = new CancellationTokenSource();
Console.WriteLine($"before: {Megabytes()} MB");
for (var i = 0; i < 1000; i++) Handle(stop.Token, dispose: false);
Console.WriteLine($"without Dispose: {Megabytes()} MB");
for (var i = 0; i < 1000; i++) Handle(stop.Token, dispose: true);
Console.WriteLine($"with Dispose: {Megabytes()} MB");

static void Handle(CancellationToken stop, bool dispose)
{
    var buffer = new byte[50_000];
    CancellationTokenRegistration registration = stop.Register(() => buffer[0] = 0);
    if (dispose) registration.Dispose();
}
static long Megabytes() => GC.GetTotalMemory(true) / 1024 / 1024;
```

```text
before: 0 MB
without Dispose: 47 MB
with Dispose: 47 MB
```

The cancellation source keeps a list of registrations, a registration keeps a lambda, the lambda keeps the buffer. The token of the service stop lives until the end, so every registration is removed through `using`.


</details>

## 2. Read the path

**Task:** `gcroot` showed (the root on top): `static RateCache.Instance` → `Timer` → `TimerCallback` → `RateCache` → `List<Order>` → `Order`. Where is the mistake, in the timer?

<details>
<summary>Hint</summary>


Who had to forget about the order?


</details>

<details>
<summary>Solution</summary>

The timer holds the `RateCache`, and it is normal: both are needed all the time. Another thing is strange: why a cache of rates keeps a list of orders. Most likely orders are put into it "for recalculation" and not removed. The fix is at the place of adding: keep the numbers, limit the list or clear it after the recalculation.

</details>

## 3. A test for a leak

**Task:** write the order of a test that fails if a closed page stays in memory. Why is creating the page moved to a separate method?

<details>
<summary>Hint</summary>


Use `WeakReference`.


</details>

<details>
<summary>Solution</summary>

1. In a separate method with `NoInlining` create a page, show it, close it, return a `WeakReference`.
2. `GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect();`
3. Check `IsAlive == false`.

The separate method is needed so that neither a variable nor a temporary value in a register of the test is a root. Run it in Release. An example of such a method is `Create` in the [advanced part](advanced.en.md).

</details>
