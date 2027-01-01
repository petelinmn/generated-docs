---
title: "Exercises: 04 · JIT compilation"
lang: en
track: dotnet-internals
kind: module
doc: exercises
slug: 04-jit
part: 1
tags: [dotnet, clr, jit, tiered-compilation, pgo, performance]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Exercises: 04 · JIT compilation

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. See the warm-up

**Task:** measure the average time of a call of a small method in five rounds with pauses. Explain the first round.

<details>
<summary>Hint</summary>


The pause is needed for the background thread to have time.


</details>

<details>
<summary>Solution</summary>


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

The first round includes the compilation of `Number`, tier 0 code and a replacement in the loop. Fluctuations in the others are noise: for a real comparison BenchmarkDotNet is taken.


</details>

## 2. Read assembler

**Task:** in the bounds example replace the condition `i != count` with `i < count` and add `items = items.AsSpan(0, count).ToArray();` before the loop. Which of the two steps removes the check and what is bad about the second?

<details>
<summary>Hint</summary>


What does the JIT know about the length after each step?


</details>

<details>
<summary>Solution</summary>

`i < count` by itself does not relate `count` to the length but allows two versions of the loop: check `count <= items.Length` once and choose the fast one. The second step allocates a new array, and the condition still refers to `count`.

The right way: `var span = items.AsSpan(0, count); foreach (int x in span) …`: the slice checks the length once and copies nothing.

</details>

## 3. A warm-up plan

**Task:** after a deployment the order service answers in 400 ms instead of 80 for the first 40 seconds. Suggest a plan of three steps and a way to check each.

<details>
<summary>Hint</summary>


What happens before the first request, during it and after it?


</details>

<details>
<summary>Solution</summary>

1. ReadyToRun for your own assemblies. The check: `JitInfo.GetCompiledMethodCount()` at the start and the time of the first answer.
2. A warm-up before readiness: the service itself calls the main requests of different kinds 200–300 times and only then answers "ready" to the load balancer. The check: the 95th percentile in the first minute.
3. Remove the superfluous: database connections, reading settings, loading a cache happen before readiness and not in the first request. The check: a trace of the first request.

Turning the tiers off is not needed: compiling everything at once makes the start longer.

</details>
