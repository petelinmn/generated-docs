---
title: "03 · Types in memory: advanced"
lang: en
track: dotnet-internals
kind: module
doc: advanced
slug: 03-type-system-and-layout
part: 1
tags: [dotnet, clr, memory-layout, boxing, type-system]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 03 · Types in memory: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## A cache line

A processor reads memory not in bytes but in **cache lines** of 64 bytes. Taking the first point from an array of structs, it gets three more for free. Objects scattered over the heap give no such gain: each is a new line. More in [memory and cache](../../../computer-architecture/overview.en.md).

Two techniques follow:

- **hot apart from cold:** if a loop reads only the price, and a record also has a description and a photo, move the price to an array of its own;
- **fields read together stand together.** For a class the runtime chooses the order, for a struct you do.

The opposite trouble is **false sharing**: two threads write to different counters that got into one cache line, and the cores take it away from each other. The counters are placed 64 bytes apart, or each thread gets its own and they are added at the end.

## An array inside a struct

Several values of one type without allocating an array:

`app.cs`:

```csharp
using System.Runtime.CompilerServices;

var week = new Week();
week[0] = 12;
week[6] = 30;
int total = 0;
foreach (int orders in week) total += orders;
Console.WriteLine($"{total} orders, {Unsafe.SizeOf<Week>()} bytes, no array");

[InlineArray(7)]
struct Week { private int _first; }
```

```text
42 orders, 28 bytes, no array
```

Seven `int` lie in a row directly in the struct. The runtime checks the bounds as for an array. The compiler uses the same technique for `params ReadOnlySpan<T>` and literals `[a, b, c]`.

## Static fields and when they are ready

`app.cs`:

```csharp
Console.WriteLine("start");
Console.WriteLine(Eager.Name);
Console.WriteLine(Lazy.Name);
try { Broken.Touch(); } catch (Exception error) { Console.WriteLine($"{error.GetType().Name} <- {error.InnerException!.GetType().Name}"); }
try { Broken.Touch(); } catch (Exception error) { Console.WriteLine($"again: {error.GetType().Name}"); }

static class Eager { public static readonly string Name = Say("field initializer"); static string Say(string text) { Console.WriteLine($"  {text}"); return "eager"; } }
static class Lazy { public static readonly string Name; static Lazy() { Console.WriteLine("  static constructor"); Name = "lazy"; } }
static class Broken { private static readonly int Limit = int.Parse("ten"); public static void Touch() => Console.WriteLine(Limit); }
```

```text
start
  field initializer
eager
  static constructor
lazy
TypeInitializationException <- FormatException
again: TypeInitializationException
```

- `Eager` with initializers and without a static constructor: the runtime may prepare the fields at any moment before the first read.
- `Lazy` with an explicit `static Lazy()`: the constructor runs exactly before the first access.
- `Broken`: an error in an initializer is wrapped in `TypeInitializationException`, and the type is broken **until the end of the work**: there is no second attempt. So reading settings and the network in static fields are dangerous.

A static constructor runs once and under a lock. Two types waiting for each other in two threads may see a field still empty.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| a struct in a `Dictionary` without `IEquatable<T>` | boxing and reflection in `Equals` | `readonly record struct` |
| an `enum` or a struct in `string.Format` | boxing | interpolation |
| a `readonly` field with a mutable struct | a method changes a copy | `readonly struct` |
| `foreach` over `IEnumerable<T>` instead of `List<T>` | the enumerator is boxed | a concrete type in hot code |
| "alphabetical" order of fields in a big struct | gaps | by descending size or `LayoutKind.Auto` |

## Related materials

- [Assembly loading](../02-assembly-loading/overview.en.md)
- [JIT compilation](../04-jit/overview.en.md)
- [Memory and the garbage collector](../../../csharp/modules/12-memory-and-gc/overview.en.md)
- [Interop and unsafe](../../../csharp/modules/20a-interop-and-unsafe/overview.en.md)
- [Computer architecture](../../../computer-architecture/overview.en.md)

## Sources

- [InlineArrayAttribute](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.inlinearrayattribute)
- [Static constructors](https://learn.microsoft.com/dotnet/csharp/programming-guide/classes-and-structs/static-constructors)
- [Unsafe.SizeOf](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.unsafe.sizeof)
