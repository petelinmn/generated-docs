---
title: "04 · JIT compilation: expert"
lang: en
track: dotnet-internals
kind: module
doc: expert
slug: 04-jit
part: 1
tags: [dotnet, clr, jit, tiered-compilation, pgo, performance]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 04 · JIT compilation: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~50 min

## A long loop: OSR

A method was called once but runs a loop for a minute. By the number of calls it never reaches tier 1. So there is a counter in the loop too, and the code is replaced on the fly: **on-stack replacement** (OSR).

`app.cs`:

```csharp
long sum = 0;
for (long i = 0; i < 300_000_000; i++) sum += i % 7;
Console.WriteLine(sum);
```

```bash
dotnet build app.cs -c Release -o out > build.txt
DOTNET_JitStdOutFile=jit.txt DOTNET_JitDisasmSummary=1 dotnet out/app.dll
grep "Main" jit.txt
```

```text
899999997
   1: JIT compiled Program:<Main>$(System.String[]) [Instrumented Tier0, IL size=36, code size=196]
   2: JIT compiled Program:<Main>$(System.String[]) [Tier1-OSR @0x14 with Synthesized PGO, IL size=36, code size=112]
```

`@0x14` is the place in IL from which the new code continued. It is adapted to the middle of the loop and may be worse than ordinary tier 1.

## Escape analysis

If an object does not leave a method, it need not be created on the heap.

`app.cs`:

```csharp
using System.Runtime.CompilerServices;

long used = 0;
for (var i = 0; i < 200; i++)
{
    long before = GC.GetAllocatedBytesForCurrentThread();
    Run(i);
    used = GC.GetAllocatedBytesForCurrentThread() - before;
    if (i == 10) Console.WriteLine($"before optimization: {used} bytes");
    Thread.Sleep(2);
}
Console.WriteLine($"after: {used} bytes");

[MethodImpl(MethodImplOptions.NoInlining)]
static int Run(int x)
{
    var point = new Point(x, 1);
    return point.X + point.Y;
}

class Point(int x, int y) { public int X => x; public int Y => y; }
```

```text
before optimization: 24 bytes
after: 0 bytes
```

Before optimization 24 bytes, after it zero: the fields of `Point` became registers. It works when the JIT sees the whole life of the object: the constructor and methods are inlined, the reference is written nowhere and is not passed to a call that is not inlined. One write to a log, and the object is on the heap again. In new versions of .NET there are more such cases, but memory estimates should not rest on it.

## Reference: variables

| Variable | What it does |
|---|---|
| `DOTNET_TieredCompilation=0` | full optimization at once |
| `DOTNET_TieredPGO=0` | without a profile |
| `DOTNET_TC_QuickJitForLoops=0` | methods with loops bypass tier 0 |
| `DOTNET_ReadyToRun=0` | do not use ready code |
| `DOTNET_JitDisasmSummary=1` | the list of compilations |
| `DOTNET_JitDisasm="Name Class:*"` | the assembler of methods |
| `DOTNET_JitStdOutFile=path` | where to write |
| `DOTNET_JitDisasmDiffable=1` | without addresses, convenient to compare |
| `DOTNET_EnableAVX2=0` | check the code for weak processors |

The first ones also exist as project properties (`TieredCompilation`, `TieredPGO`, `TieredCompilationQuickJitForLoops`). The others are for diagnostics.

## Reference: what the JIT can do

| Optimization | The point |
|---|---|
| inlining | the body instead of a call |
| devirtualization | a virtual call → a direct one |
| constant folding | computed at compile time; `static readonly` at tier 1 is a constant too |
| loop hoisting | the unchanging is computed once |
| loop cloning | a fast version without checks and a fallback |
| dead code removal | `if (typeof(T) == typeof(int))` disappears |
| register allocation | variables without memory |

Folding of `static readonly` is the reason why setting flags are kept in such fields: after warm-up the check disappears.

## Gotchas

- **The first measurement lies** even if the loop is big: it is OSR.
- **A debugger** turns off optimizations of loaded modules: speed is not measured under it.
- **Release before the end of a method.** In optimized code a variable stops holding an object after its last use and not at the end of the block.
- **A race is visible only at tier 1:** the loop `while (!stop)` may become endless because the field was read once. `Volatile` or a `CancellationToken` is needed.
- **Different processors, different code:** on a server without AVX-512 the path is another.

## Interview questions

<details>
<summary>What is tiered compilation?</summary>


Quick code on the first call and optimized code for frequent methods, in the background.


</details>

<details>
<summary>What is a profile for?</summary>


To inline the frequent type behind a check, to lay out branches by frequency, to prepare a fast path.


</details>

<details>
<summary>Why does a method with a long loop not get stuck at tier 0?</summary>


OSR replaces the code in the middle of the loop.


</details>

<details>
<summary>How does ReadyToRun differ from Native AOT?</summary>


In the first IL and the JIT remain, and the code is improved; in the second there is no JIT.


</details>

<details>
<summary>Why does the JIT remove an `if` on a `static readonly` field?</summary>


After initialization the field does not change, at tier 1 it is a constant.


</details>

<details>
<summary>When does `new` not allocate memory on the heap?</summary>


When escape analysis proved that the object does not leave the method.


</details>

<details>
<summary>Does `sealed` help?</summary>


Yes: the call becomes direct and is inlined without guesses; a type check is cheaper.


</details>

<details>
<summary>Why is the loop `for (i < items.Length)` better than `for (i != count)`?</summary>


It follows from the first that the index is within bounds, and no check is needed.


</details>

<details>
<summary>How to see machine code in ordinary .NET?</summary>


The variable `DOTNET_JitDisasm`, no special build of the runtime is needed.


</details>

<details>
<summary>A service is slow for the first minute. What to suggest?</summary>


ReadyToRun, a warm-up with real requests before joining the load balancer, less work at the start.


</details>

## Code review checklist

- `AggressiveInlining` and `AggressiveOptimization` are confirmed by a measurement.
- Measurements are made with BenchmarkDotNet in Release.
- Hot classes are `sealed`.
- Rare and error paths are moved out of hot methods.
- Stop flags are read through `Volatile` or a token.
- The warm-up is similar to the real load.

## Related materials

- [The runtime and IL](../01-runtime-and-il/overview.en.md)
- [Types in memory](../03-type-system-and-layout/overview.en.md)
- [Performance](../../../csharp/modules/19-performance/overview.en.md)
- [Compilers](../../../compilers/overview.en.md)
- [Computer architecture](../../../computer-architecture/overview.en.md)

## Sources

- [On-stack replacement design](https://github.com/dotnet/runtime/blob/main/docs/design/features/OnStackReplacement.md)
- [RyuJIT overview](https://github.com/dotnet/runtime/blob/main/docs/design/coreclr/jit/ryujit-overview.md)
- [What's new in the .NET 10 runtime](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-10/runtime)
