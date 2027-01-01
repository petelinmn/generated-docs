---
title: "04 · JIT compilation: basics"
lang: en
track: dotnet-internals
kind: module
doc: basics
slug: 04-jit
part: 1
tags: [dotnet, clr, jit, tiered-compilation, pgo, performance]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 04 · JIT compilation: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [the runtime and IL](../01-runtime-and-il/overview.en.md), [types in memory](../03-type-system-and-layout/overview.en.md) · **Time:** ~1 h

## What this module is about

After a deployment the order service answers five times slower for the first minute. Then all is well although the code is the same. After the module the reader can:

- explain what happens during this minute;
- see which methods are compiled and at which tier;
- measure speed correctly.

## Model: a draft and a clean copy

A translator got a thick book, and it has to be read now. They quickly make a draft of every page when it is reached. If a page is opened again and again, they sit down and translate it properly, already knowing which places are read more often. No time is spent on rare pages.

```mermaid
flowchart LR
  A["first call"] --> B["tier 0<br/>fast, no optimizations"]
  B -->|"30 calls"| C["tier 0 with instruments<br/>gathers a profile"]
  C -->|"30 more calls,<br/>in a background thread"| D["tier 1<br/>optimized"]
```

This is **tiered compilation**. A background thread makes the transition and only when the start of the program has calmed down: about 100 ms without new methods at tier 0.

## Looking at the tiers

`app.cs`:

```csharp
long total = 0;
for (var i = 0; i < 300; i++) { total += Price.Total(120, i); Thread.Sleep(2); }
Console.WriteLine(total);

static class Price
{
    public static int Total(int price, int count) => price * WithGift(count);
    private static int WithGift(int count) => count + 1;
}
```

```bash
dotnet build app.cs -c Release -o out > build.txt
DOTNET_JitStdOutFile=jit.txt DOTNET_JitDisasmSummary=1 dotnet out/app.dll
grep "Price:" jit.txt
```

```text
5418000
   2: JIT compiled Price:Total(int,int) [Tier0, IL size=9, code size=35]
   3: JIT compiled Price:WithGift(int) [Tier0, IL size=4, code size=14]
   8: JIT compiled Price:Total(int,int) [Instrumented Tier0, IL size=9, code size=35]
   9: JIT compiled Price:WithGift(int) [Instrumented Tier0, IL size=4, code size=14]
  16: JIT compiled Price:Total(int,int) [Tier1, IL size=9, code size=7]
  17: JIT compiled Price:WithGift(int) [Tier1, IL size=4, code size=4]
```

The variable `DOTNET_JitDisasmSummary` asks the JIT to write down every compilation; it works in ordinary .NET, nothing has to be installed. In bash a variable is written before the command, in PowerShell it is a separate line `$env:DOTNET_JitDisasmSummary = 1`.

- `Tier0` is the first call: 35 bytes of machine code.
- `Instrumented Tier0` is the same code with instruments.
- `Tier1` is 7 bytes: five times shorter, and there is no call of `WithGift` inside.

## Why the code became shorter

```bash
DOTNET_JitStdOutFile=asm.txt DOTNET_JitDisasm="Total" DOTNET_JitDisasmDiffable=1 dotnet out/app.dll
awk '/Assembly listing/{show = !/Instrumented/} show && !/^$/' asm.txt | grep -vE '^; .*(rsp|rbp|optimized|Emitting|minopt|Synth|inlinees|interruptible)|^G_M000'
```

```text
5418000
; Assembly listing for method Price:Total(int,int):int (Tier0)
; Tier0 code
       push     rbp
       sub      rsp, 32
       lea      rbp, [rsp+0x20]
       mov      dword ptr [rbp+0x10], ecx
       mov      dword ptr [rbp+0x18], edx

       mov      ecx, dword ptr [rbp+0x18]
       call     [Price:WithGift(int):int]
       imul     eax, dword ptr [rbp+0x10]

       add      rsp, 32
       pop      rbp
       ret

; Total bytes of code 35
; Assembly listing for method Price:Total(int,int):int (Tier1)
; Tier1 code
; No PGO data

       lea      eax, [rdx+0x01]
       imul     eax, ecx

       ret

; Total bytes of code 7
```

There is no need to read everything, the main thing is enough.

- **At tier 0** the parameters are first written to memory (`mov dword ptr […]`), then read back, and there is a real `call`.
- **At tier 1** there is only "add one" (`lea`) and "multiply" (`imul`). The numbers did not leave the registers.

The body of `WithGift` was put in place of the call. This is **inlining**, the most important optimization: superfluous checks, allocations and reads disappear with it.

## Only what is needed is compiled

`app.cs`:

```csharp
using System.Runtime;

long compiled = JitInfo.GetCompiledMethodCount();
Price.Total(120, 2);
Console.WriteLine($"the first call compiled methods: {JitInfo.GetCompiledMethodCount() > compiled}");
compiled = JitInfo.GetCompiledMethodCount();
Price.Total(120, 3);
Console.WriteLine($"the second one: {JitInfo.GetCompiledMethodCount() - compiled}");

static class Price
{
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    public static int Total(int price, int count) => price * count;
}
```

```text
the first call compiled methods: True
the second one: 0
```

A method without calls is not compiled at all. The second call works with the ready code.

## Code ready beforehand

`app.cs`:

```csharp
#:property PublishAot=false
using System.Text.Json;
Console.WriteLine(JsonSerializer.Serialize(new { order = 1001, total = 900 }));
Console.WriteLine($"compiled by the JIT: {System.Runtime.JitInfo.GetCompiledMethodCount() / 100 * 100}+");
```

```bash
dotnet build app.cs -c Release -o out > build.txt
dotnet out/app.dll
DOTNET_ReadyToRun=0 dotnet out/app.dll
```

```text
{"order":1001,"total":900}
compiled by the JIT: 100+
{"order":1001,"total":900}
compiled by the JIT: 2800+
```

The .NET libraries are delivered as **ReadyToRun**: ready machine code lies next to IL, roughly of a middle tier. The second command forbids using it, and the JIT compiles dozens of times more methods. Your own service is published the same way: `<PublishReadyToRun>true</PublishReadyToRun>`. The files grow, the start becomes faster; frequent methods still reach tier 1.

## When to use

| Way | Start | Speed at work | Price |
|---|---|---|---|
| the ordinary JIT | slower | the best, with a profile | — |
| ReadyToRun | faster | the same after warm-up | file size |
| Native AOT | instant | good, without a profile | no code generation and no part of reflection |
| warm-up before accepting requests | as it was | good at once | a more complex deployment |

**Does not fit:** turning tiers off (`TieredCompilation=false`) "for speed". The start becomes longer, and there is no profile.

## Try it yourself

<details>
<summary>Remove `Thread.Sleep(2)` in the `Price` example. Does `Tier1` appear?</summary>


Most likely not: 300 calls take microseconds, and the program ends before the background thread wakes up.


</details>

<details>
<summary>Run with `DOTNET_TieredCompilation=0`. What is in the list?</summary>


One line per method marked `FullOpts`: full optimization at once.


</details>

<details>
<summary>Put `[MethodImpl(MethodImplOptions.NoInlining)]` on `WithGift`. What changes at tier 1?</summary>


The `call` returns.


</details>

## Beginner mistakes

- ❌ Measuring speed by one run with `Stopwatch` → ✅ [BenchmarkDotNet](../../../csharp/modules/19-performance/overview.en.md).
- ❌ Measuring a Debug build → ✅ Release: in Debug optimizations are off at all tiers.
- ❌ `AggressiveInlining` on everything → ✅ the JIT decides itself, and superfluous code pushes useful code out of the cache.
- ❌ Drawing conclusions from the first request → ✅ after warm-up.

## Summary

- A method is compiled on the first call and improved if it is called often.
- Tier 1 knows how the method was used.
- Inlining removes calls and opens up the other optimizations.
- ReadyToRun makes the start faster without hindering tier 1.

**Next:** the JIT removes a part of allocations, the rest goes to the garbage collector, see [module 05](../../overview.en.md#roadmap).

## Related materials

- [The runtime and IL](../01-runtime-and-il/overview.en.md)
- [Types in memory](../03-type-system-and-layout/overview.en.md)
- [Performance](../../../csharp/modules/19-performance/overview.en.md)
- [Compilers](../../../compilers/overview.en.md)
- [Computer architecture](../../../computer-architecture/overview.en.md)

## Sources

- [Runtime configuration: compilation](https://learn.microsoft.com/dotnet/core/runtime-config/compilation)
- [ReadyToRun compilation](https://learn.microsoft.com/dotnet/core/deploying/ready-to-run)
- [Tiered compilation design](https://github.com/dotnet/runtime/blob/main/docs/design/features/tiered-compilation.md)
