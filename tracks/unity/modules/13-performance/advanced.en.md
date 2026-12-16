---
title: "Performance: advanced theory"
lang: en
track: unity
kind: module
doc: advanced
slug: 13-performance
part: 3
tags: [unity, performance, profiler, garbage-collection, object-pool]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Performance: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## An object pool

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

Unity has a ready `UnityEngine.Pool.ObjectPool<T>`:

```csharp
var pool = new ObjectPool<Bullet>(
    createFunc: () => Instantiate(prefab),
    actionOnGet: b => b.gameObject.SetActive(true),
    actionOnRelease: b => b.gameObject.SetActive(false));
```

A returned object must be reset to its initial state.

## Frequent sources

LINQ and closures in `Update`, string concatenation, `GetComponent` and `Find` in a frame, APIs returning a new array (take the versions with a buffer, for example `RaycastNonAlloc`).

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Unity: Profiler](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: ObjectPool](https://docs.unity.com/en-us/engine/current/manual)
