---
title: "Exercises: 05 · The garbage collector"
lang: en
track: dotnet-internals
kind: module
doc: exercises
slug: 05-gc
part: 2
tags: [dotnet, clr, garbage-collection, memory, performance]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Exercises: 05 · The garbage collector

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. Three ways to build a string

**Task:** compare the memory allocated by `+=`, `StringBuilder` and a stack buffer for 2000 pieces.

<details>
<summary>Hint</summary>


`GC.GetAllocatedBytesForCurrentThread` before and after.


</details>

<details>
<summary>Solution</summary>


`app.cs`:

```csharp
using System.Text;

Measure("plus", () => { var text = ""; for (var i = 0; i < 2000; i++) text += "x,"; return text.Length; });
Measure("builder", () => { var text = new StringBuilder(); for (var i = 0; i < 2000; i++) text.Append("x,"); return text.Length; });
Measure("span", () => { Span<char> text = stackalloc char[4000]; for (var i = 0; i < 2000; i++) "x,".CopyTo(text[(i * 2)..]); return text.Length; });

static void Measure(string title, Func<int> action)
{
    action();
    long before = GC.GetAllocatedBytesForCurrentThread();
    int count = GC.CollectionCount(0);
    for (var i = 0; i < 100; i++) action();
    Console.WriteLine($"{title}: {(GC.GetAllocatedBytesForCurrentThread() - before) / 100} bytes per call, collections {GC.CollectionCount(0) - count}");
}
```

```text
plus: 8055982 bytes per call, collections 64
builder: 8840 bytes per call, collections 0
span: 0 bytes per call, collections 0
```

`+=` copies the whole string at every step: 8 MB for the sake of 8 KB. A stack buffer allocates nothing but fits only small known sizes.


</details>

## 2. Compute the memory

**Task:** a service keeps 200,000 carts of 2 KB and allocates 400 MB/s of short-lived objects. The budget of generation 0 is 64 MB. How many collections a second? What does the pause of each depend on?

<details>
<summary>Hint</summary>


A collection of generation 0 starts when the budget is spent.


</details>

<details>
<summary>Solution</summary>

400 / 64 ≈ 6 collections a second. The pause depends not on the 400 MB but on what is alive at the moment: the data of current requests and young objects referred to by old ones. 400 MB of carts lie in generation 2 and do not take part in these collections, but every full collection walks all of them.

If requests are long (waiting for a database), their data survives two collections and goes to generation 2; then the number of full collections grows.

</details>

## 3. A container

**Task:** a container has a limit of 512 MB and two cores. Once a day the system kills the service, there are no exceptions. The heap by metrics is not more than 350 MB. Suggest checks and a fix.

<details>
<summary>Hint</summary>


How much is 75% of 512? What else takes memory?


</details>

<details>
<summary>Solution</summary>

The heap limit is 384 MB, 128 MB are left for everything else. 350 MB of heap and 170 MB of the rest are already over the limit.

Check: the memory of the process against the heap, the number of threads (each has a stack), native libraries (pictures, compression), network buffers. Fix: a heap limit of 60% (`System.GC.HeapHardLimitPercent`), the workstation mode, find the growth outside the heap, then raise the container's limit if needed.

</details>
