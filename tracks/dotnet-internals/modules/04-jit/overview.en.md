---
title: "04 · JIT compilation"
lang: en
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

# 04 · JIT compilation

🌐 [Русский](overview.ru.md) · **English**

> A method is compiled twice: first quickly and simply, so that the program starts sooner, then well, if it is called often. The second time the compiler already knows how the method is used.

## In brief

The module is about how IL becomes machine code, why the first request to a service is slow and the hundredth is fast, and how to see the result.

## Key ideas

- **Tier 0** is a quick compilation without optimizations on the first call.
- **Tier 1** is optimized code made in the background after 30 calls.
- Between them the runtime gathers a **profile**: which types come, which branch is more frequent (PGO).
- **Inlining**: the body of a small method is put in place of the call; other optimizations open up after it.
- The .NET libraries come compiled beforehand (ReadyToRun).

## Minimal example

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

The same work is much more expensive in the first round: it includes compilation and unoptimized code.

## When to use it and when not

| Situation | What to do |
|---|---|
| a slow first request | warm-up, ReadyToRun |
| measuring speed | BenchmarkDotNet: it waits for tier 1 |
| an instant start is needed | Native AOT |
| ordinary code | nothing: the JIT works by itself |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | when a method becomes machine code and why the second run is faster |
| [2. Advanced](advanced.en.md) | reading assembler, inlining, bounds checks, PGO |
| [3. Expert](expert.en.md) | OSR, escape analysis, ReadyToRun, configuration variables, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn dotnet-internals 04-jit level 5` |
| 6. Tests | not created yet — `/learn dotnet-internals 04-jit level 6` |

## Related materials

- [The runtime and IL](../01-runtime-and-il/overview.en.md)
- [Types in memory](../03-type-system-and-layout/overview.en.md)
- [Performance](../../../csharp/modules/19-performance/overview.en.md)
- [Compilers](../../../compilers/overview.en.md)
- [Computer architecture](../../../computer-architecture/overview.en.md)
