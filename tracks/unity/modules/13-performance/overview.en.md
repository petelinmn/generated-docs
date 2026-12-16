---
title: "Performance"
lang: en
track: unity
kind: module
doc: overview
slug: 13-performance
part: 3
levels: [1, 2, 3, 4]
tags: [unity, performance, profiler, garbage-collection, object-pool]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Performance

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The frame budget at 60 fps is about 16.7 ms. First one **measures** with the Profiler, then removes extra **memory allocations**, reuses objects and reduces work.

## Key ideas

- Measure first
- A frame has a budget
- Garbage causes pauses
- Reuse
- Measure on the device

## Minimal example

```csharp
// An object pool: create a few, reuse them forever.
var pool = new Pool<Bullet>(() => new Bullet());
var active = new Queue<Bullet>();
for (var shot = 0; shot < 1000; shot++)
{
    active.Enqueue(pool.Get());
    if (active.Count > 5) pool.Return(active.Dequeue());     // a bullet lives for 5 shots
}
Console.WriteLine($"shots: 1000, bullets ever created: {pool.Created}");

class Bullet { }
class Pool<T>(Func<T> create)
{
    private readonly Stack<T> _free = new();
    public int Created;
    public T Get() { if (_free.TryPop(out var item)) return item; Created++; return create(); }
    public void Return(T item) => _free.Push(item);
}
```

```text
shots: 1000, bullets ever created: 6
```

## When you need this

- **Needed:** mobile and VR, frame drops.
- **Not in advance:** do not complicate code without measurements.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | budget and garbage |
| [2. Advanced](advanced.en.md) | pools and sources |
| [3. Expert](expert.en.md) | GC, spreading work, tools |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: DOTS](../14-dots/overview.en.md)
- [Assets and memory](../11-assets-and-addressables/overview.en.md)
- [C#: memory](../../../csharp/overview.en.md)
- [Profiling](../../../observability/overview.en.md)
- [Track glossary](../../glossary.en.md)
