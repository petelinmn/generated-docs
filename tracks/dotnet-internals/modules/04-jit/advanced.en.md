---
title: "04 · JIT compilation: advanced"
lang: en
track: dotnet-internals
kind: module
doc: advanced
slug: 04-jit
part: 1
tags: [dotnet, clr, jit, tiered-compilation, pgo, performance]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 04 · JIT compilation: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~50 min

## A profile: PGO

Discounts are computed through an interface, and such a call is usually not inlined: the class is unknown. But the instruments noticed that it is always `Winter`.

`app.cs`:

```csharp
using System.Diagnostics;
using System.Runtime.CompilerServices;

IDiscount[] discounts = [.. Enumerable.Repeat(new Winter(), 1000)];
for (var i = 0; i < 400; i++) { Shop.Sum(discounts); Thread.Sleep(1); }
double best = double.MaxValue;
for (var i = 0; i < 2000; i++)
{
    long start = Stopwatch.GetTimestamp();
    Shop.Sum(discounts);
    best = Math.Min(best, Stopwatch.GetElapsedTime(start).TotalNanoseconds);
}
Console.WriteLine($"{best / 1000:0.0} ns per call");

static class Shop
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int Sum(IDiscount[] items) { int sum = 0; foreach (IDiscount item in items) sum += item.Apply(900); return sum; }
}
interface IDiscount { int Apply(int price); }
sealed class Winter : IDiscount { public int Apply(int price) => price - 100; }
sealed class Summer : IDiscount { public int Apply(int price) => price - 50; }
```

```bash
dotnet build app.cs -c Release -o out > build.txt
echo "with PGO:    $(dotnet out/app.dll)"
echo "without PGO: $(DOTNET_TieredPGO=0 dotnet out/app.dll)"
```

```text
with PGO:    0.4 ns per call
without PGO: 3.5 ns per call
```

The times are from one machine, the ratio matters. Tier 1 built roughly this code:

```csharp
if (item.GetType() == typeof(Winter)) sum += 900 - 100;   // inlined body
else sum += item.Apply(900);                              // the honest call
```

This is **guarded devirtualization**, a part of profile-guided optimization (PGO). It is on by default. The conclusions:

- an interface with one frequent implementation costs almost nothing;
- the profile is gathered at the beginning: if a service is warmed up with the wrong requests, the code is optimized for them;
- `sealed` on a class helps even without a profile.

## Bounds checks

Every access `items[i]` first compares `i` with the length. The JIT removes the comparison if it can prove that it is superfluous.

`app.cs`:

```csharp
using System.Runtime.CompilerServices;

int[] prices = [120, 300, 900];
Console.WriteLine(Shop.ByLength(prices) + Shop.ByCount(prices, 3));

static class Shop
{
    [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.NoInlining)]
    public static int ByLength(int[] items)
    {
        int sum = 0;
        for (int i = 0; i < items.Length; i++) sum += items[i];
        return sum;
    }

    [MethodImpl(MethodImplOptions.AggressiveOptimization | MethodImplOptions.NoInlining)]
    public static int ByCount(int[] items, int count)
    {
        int sum = 0;
        for (int i = 0; i != count; i++) sum += items[i];
        return sum;
    }
}
```

```bash
dotnet build app.cs -c Release -o out > build.txt
DOTNET_JitStdOutFile=asm.txt DOTNET_JitDisasm="ByLength ByCount" DOTNET_JitDisasmDiffable=1 dotnet out/app.dll
grep -E 'listing|RNGCHK|cmp|code size' asm.txt
```

```text
2640
; Assembly listing for method Shop:ByLength(int[]):int (FullOpts)
; Assembly listing for method Shop:ByCount(int[],int):int (FullOpts)
       cmp      dword ptr [rcx+0x08], edx
       cmp      r8d, edx
       cmp      r8d, dword ptr [rcx+0x08]
       cmp      r8d, edx
       call     CORINFO_HELP_RNGCHKFAIL
```

- `ByLength` has one comparison, the loop condition. There is no check inside.
- `ByCount` has three comparisons and `RNGCHKFAIL`: `count` may turn out to be greater than the length.

To help: a loop to `items.Length` or `foreach`; the array in a local variable and not in a field; `Span<T>` and a slice of the needed length before the loop.

## What hinders inlining

| Obstacle | What to do |
|---|---|
| the method is big (more than about 100 bytes of IL) | move out the rare part: an error, a slow path |
| `throw` inside a small method | a separate method `Throw…` |
| `try/catch` | keep it outside the hot method |
| a virtual call without a frequent type | `sealed`, a generic struct parameter |
| recursion | a loop |

`AggressiveInlining` raises the threshold but does not oblige. It is set after a measurement.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| `AggressiveOptimization` "for speed" | the method bypasses the tiers: no profile | do not set it; only for experiments |
| a loop with an unused result in a measurement | the JIT throws the work away | return or use the result |
| a measurement inside `Main` | OSR code is compared | a separate method |
| warm-up with one request | tier 1 does not come | hundreds of requests of different kinds |
| counting instructions | the processor executes them in parallel | time |

## Related materials

- [The runtime and IL](../01-runtime-and-il/overview.en.md)
- [Types in memory](../03-type-system-and-layout/overview.en.md)
- [Performance](../../../csharp/modules/19-performance/overview.en.md)
- [Compilers](../../../compilers/overview.en.md)
- [Computer architecture](../../../computer-architecture/overview.en.md)

## Sources

- [Dynamic PGO design](https://github.com/dotnet/runtime/blob/main/docs/design/features/DynamicPgo.md)
- [Viewing JIT dumps and disassembly](https://github.com/dotnet/runtime/blob/main/docs/design/coreclr/jit/viewing-jit-dumps.md)
- [What's new in the .NET 11 runtime](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-11/runtime)
