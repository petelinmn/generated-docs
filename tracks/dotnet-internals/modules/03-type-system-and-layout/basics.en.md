---
title: "03 · Types in memory: basics"
lang: en
track: dotnet-internals
kind: module
doc: basics
slug: 03-type-system-and-layout
part: 1
tags: [dotnet, clr, memory-layout, boxing, type-system]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 03 · Types in memory: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [structs and records](../../../csharp/modules/05-interfaces-structs-records/overview.en.md), [memory and the GC](../../../csharp/modules/12-memory-and-gc/overview.en.md) · **Time:** ~1 h

## What this module is about

The order service keeps a million delivery points in memory: two numbers of 8 bytes each, 16 MB in total. The task manager shows 40. Where does the rest come from? After the module the reader can:

- compute the size of an object and of a struct;
- explain what alignment and boxing are;
- measure memory allocation in a program.

## Model: parcels and cells

An object is a parcel: besides the things there is a box and a label. The label says what is inside (the type), and the box has a place for warehouse marks. Even an empty parcel takes space on a shelf, and shelves are cut in steps of 8 bytes.

A struct is the thing itself without a box. It is put directly into a cell. But if the thing is asked to be "made a parcel", it is copied into a box: this is **boxing**.

```mermaid
flowchart LR
  R["variable<br/>a reference, 8 bytes"] --> O
  subgraph O["an Order object on the heap: 24 bytes"]
    direction TB
    H["header — 8"] --- T["type pointer — 8"] --- F["Number: int — 4"] --- P["empty — 4"]
  end
```

- **The header** (object header) is needed by `lock` and `GetHashCode`; four of its eight bytes are used, the rest is alignment.
- **The type pointer** leads to the **method table**: from it the runtime knows the type, the size and the methods of an object.

## Computing sizes

Let us look at the output of the [example from the overview](overview.en.md). It measures how many bytes the thread allocated: `GC.GetAllocatedBytesForCurrentThread` before and after.

| What | Calculation | Total |
|---|---|---|
| `new object()` | 8 + 8 + 0, but at least 24 | 24 |
| a class with `int` | 8 + 8 + 4 + 4 empty | 24 |
| a class with `int` and `long` | 8 + 8 + 8 + 4 + 4 empty | 32 |
| `byte[1]` | 8 + 8 + 8 (length) + 1 + 7 empty | 32 |
| `int[10]` | 24 + 40 | 64 |
| `string[10]` | 24 + 10 references of 8 | 104, and this is without the strings |
| a string of 3 letters | 8 + 8 + 4 (length) + 3·2 + 2 (the zero at the end) = 28 | 32 |

The general rule: add up and round up to 8.

Now back to the million points. An object is 16 service bytes and 16 useful ones, and there is also a reference in the array:

`app.cs`:

```csharp
#:property NoWarn=CS0649
using System.Diagnostics;

var points = new PointClass[1_000_000];
var values = new PointStruct[1_000_000];
long before = GC.GetTotalMemory(true);
for (var i = 0; i < points.Length; i++) points[i] = new() { X = i };
Console.WriteLine($"classes: {Math.Round((double)(GC.GetTotalMemory(true) - before) / points.Length) + 8} bytes per item");
Console.WriteLine($"structs: 16 bytes per item");
var random = new Random(1);
random.Shuffle(points);                 // as in a program that works for a long time
for (var pass = 0; pass < 3; pass++) { Sum1(points); Sum2(values); }
Console.WriteLine($"walking is slower with classes: {Time(() => Sum1(points)) > 3 * Time(() => Sum2(values))}");

static long Sum1(PointClass[] items) { long sum = 0; foreach (var item in items) sum += item.X; return sum; }
static long Sum2(PointStruct[] items) { long sum = 0; foreach (var item in items) sum += item.X; return sum; }
static double Time(Func<long> action)
{
    var best = double.MaxValue;
    for (var i = 0; i < 20; i++) { var start = Stopwatch.GetTimestamp(); action(); best = Math.Min(best, Stopwatch.GetElapsedTime(start).TotalMilliseconds); }
    return best;
}
class PointClass { public long X; public long Y; }
struct PointStruct { public long X; public long Y; }
```

```text
classes: 40 bytes per item
structs: 16 bytes per item
walking is slower with classes: True
```

Structs in an array take exactly 16 bytes per point. The sum over objects takes longer: they are scattered, and the processor goes to memory for each of them separately.

## Alignment

It is convenient for a processor to read an 8-byte number at an address divisible by eight. So gaps are left between the fields of a struct.

`app.cs`:

```csharp
#:property NoWarn=CS0649
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

Console.WriteLine($"Bad:    {Unsafe.SizeOf<Bad>()} bytes");
Console.WriteLine($"Good:   {Unsafe.SizeOf<Good>()} bytes");
Console.WriteLine($"Auto:   {Unsafe.SizeOf<Auto>()} bytes");
Console.WriteLine($"Packed: {Unsafe.SizeOf<Packed>()} bytes");
Bad bad = default;
Console.WriteLine($"Bad: Gift at {Offset(ref bad, ref bad.Gift)}, Price at {Offset(ref bad, ref bad.Price)}, Paid at {Offset(ref bad, ref bad.Paid)}");

static long Offset<T>(ref Bad start, ref T field) => Unsafe.ByteOffset(ref Unsafe.As<Bad, byte>(ref start), ref Unsafe.As<T, byte>(ref field));

struct Bad { public bool Gift; public long Price; public bool Paid; }
struct Good { public long Price; public bool Gift; public bool Paid; }
[StructLayout(LayoutKind.Auto)] struct Auto { public bool Gift; public long Price; public bool Paid; }
[StructLayout(LayoutKind.Sequential, Pack = 1)] struct Packed { public bool Gift; public long Price; public bool Paid; }
```

```text
Bad:    24 bytes
Good:   16 bytes
Auto:   16 bytes
Packed: 10 bytes
Bad: Gift at 0, Price at 8, Paid at 16
```

- `Bad`: 7 bytes are skipped after `Gift` and 7 more after `Paid`.
- `Good`: the big field is first, and two `bool` stand next to each other.
- `Auto`: the runtime itself reordered the fields. For **classes** it always does so, for structs only on request: structs are often passed to C, where the order matters.
- `Packed` has no gaps, but access to an unaligned field may be slower.

## Boxing

`app.cs`:

```csharp
int count = 42;
object box = count;            // a copy in a new object
count++;
Console.WriteLine($"variable {count}, box {box}, back {(int)box}");
try { Console.WriteLine((long)box); } catch (InvalidCastException error) { Console.WriteLine(error.Message); }

Measure("interface", () => { IPrice price = new Price(900); return price.Value; });
Measure("list of objects", () => { var list = new List<object>(4) { 1, 2, 3 }; return list.Count; });
Measure("list of int", () => { var list = new List<int>(4) { 1, 2, 3 }; return list.Count; });

static void Measure(string title, Func<int> action)
{
    for (var i = 0; i < 300; i++) { action(); Thread.Sleep(1); }       // give the JIT time to optimize
    long before = GC.GetAllocatedBytesForCurrentThread();
    for (var i = 0; i < 1000; i++) action();
    Console.WriteLine($"{title}: {(GC.GetAllocatedBytesForCurrentThread() - before) / 1000} bytes");
}

interface IPrice { int Value { get; } }
readonly record struct Price(int Value) : IPrice;
```

```text
variable 43, box 42, back 42
Unable to cast object of type 'System.Int32' to type 'System.Int64'.
interface: 0 bytes
list of objects: 160 bytes
list of int: 72 bytes
```

- After `count++` the box still has 42: it is a copy.
- Only the same type can be taken out. `(long)box` is an error, `(long)(int)box` is needed.
- A list of `object` cost 160 bytes against 72: three boxes were added to the array of references.
- The line `interface: 0` is a surprise: the JIT saw that the box does not leave the method and removed it. This is covered in [module 04](../04-jit/overview.en.md). It cannot be relied on in general.

## When to use

| Variant | Memory per point | Fits | Does not fit |
|---|---|---|---|
| a class | 40 bytes with the reference | an object with behaviour, shared by many | millions of small values |
| a struct | 16 | small immutable data, arrays | more than 16–24 bytes when passed often |
| two arrays `long[]` | 16 | a loop reads one field of many | code that needs the whole point |

First choose by meaning, and change the layout when a measurement has shown a problem.

## Try it yourself

<details>
<summary>Add a field `public byte B` to `WithInt`. Does the object grow?</summary>


No: the byte goes into the empty 4. It stays 24.


</details>

<details>
<summary>How much do `bool[1000]` and `new List<bool>(1000)` take?</summary>


A `bool` is a whole byte: 24 + 1000 = 1024. A list has 32 more bytes for the object itself.


</details>

<details>
<summary>What does `(int)box == count` print in the boxing example?</summary>


`False`: 42 and 43.


</details>

## Beginner mistakes

- ❌ "Structs lie on the stack" → ✅ where they are declared: a field of a class lies on the heap together with the object.
- ❌ A list of `object` or an `ArrayList` for numbers → ✅ `List<int>`.
- ❌ A big mutable struct → ✅ a class or a small `readonly struct`.
- ❌ `Marshal.SizeOf` for a size in .NET → ✅ `Unsafe.SizeOf<T>()`: the first answers for the world of C, where a `bool` is 4 bytes.

## Summary

- Add 16 bytes to the fields of an object and round up to 8; the minimum is 24.
- A struct takes its fields and the gaps between them.
- Boxing is a new object and a copy.
- An array of structs is more compact and closer to the processor.

**Next:** who decided to remove the box and when methods become fast is in [module 04](../04-jit/overview.en.md).

## Related materials

- [Assembly loading](../02-assembly-loading/overview.en.md)
- [JIT compilation](../04-jit/overview.en.md)
- [Memory and the garbage collector](../../../csharp/modules/12-memory-and-gc/overview.en.md)
- [Interop and unsafe](../../../csharp/modules/20a-interop-and-unsafe/overview.en.md)
- [Computer architecture](../../../computer-architecture/overview.en.md)

## Sources

- [Boxing and unboxing](https://learn.microsoft.com/dotnet/csharp/programming-guide/types/boxing-and-unboxing)
- [StructLayoutAttribute](https://learn.microsoft.com/dotnet/api/system.runtime.interopservices.structlayoutattribute)
- [Choosing between class and struct](https://learn.microsoft.com/dotnet/standard/design-guidelines/choosing-between-class-and-struct)
