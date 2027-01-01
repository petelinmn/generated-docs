---
title: "Exercises: 03 · Types in memory"
lang: en
track: dotnet-internals
kind: module
doc: exercises
slug: 03-type-system-and-layout
part: 1
tags: [dotnet, clr, memory-layout, boxing, type-system]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Exercises: 03 · Types in memory

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. An order line

**Task:** make the struct smaller without changing the types of fields: `bool Gift; decimal Price; short Count; long Product; byte Discount`.

<details>
<summary>Hint</summary>


Arrange them by descending alignment.


</details>

<details>
<summary>Solution</summary>


`app.cs`:

```csharp
#:property NoWarn=CS0649
using System.Runtime.CompilerServices;

Console.WriteLine($"before {Unsafe.SizeOf<LineBefore>()}, after {Unsafe.SizeOf<LineAfter>()}");

struct LineBefore { public bool Gift; public decimal Price; public short Count; public long Product; public byte Discount; }
struct LineAfter { public decimal Price; public long Product; public short Count; public byte Discount; public bool Gift; }
```

```text
before 48, after 32
```

48 → 32: 28 useful bytes and 4 empty at the end. On a million lines it is 16 MB.


</details>

## 2. The memory of a collection

**Task:** estimate how much 1,000,000 objects `class Customer { int Id; string Name; }` with names of 10 letters and an array of references to them take.

<details>
<summary>Hint</summary>


Compute the object, the string and the reference separately.


</details>

<details>
<summary>Solution</summary>

- `Customer`: 16 + 8 (a reference) + 4 + 4 empty = 32.
- The string: 16 + 4 + 20 + 2 = 42 → 48.
- The reference in the array: 8.

88 bytes per customer in total, 88 MB per million. More than half is strings: if names repeat, they can be shared.

</details>

## 3. A broken class

**Task:** a service started without a network answered `TypeInitializationException` for a day although the network appeared in a minute. Find the reason and fix it.

```csharp
static class Rates
{
    public static readonly decimal Euro = decimal.Parse(new HttpClient().GetStringAsync("http://rates/eur").Result);
}
```

<details>
<summary>Hint</summary>


How many times does a static initializer run?


</details>

<details>
<summary>Solution</summary>

Once. The error is remembered until the end of the process. Besides, `.Result` holds a thread under the type initialization lock, and the other threads wait. The fix: an ordinary service class with an asynchronous method, a cache for some time and a retry; static fields have only calculations without the outside world.

</details>
