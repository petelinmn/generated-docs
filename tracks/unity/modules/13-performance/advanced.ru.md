---
title: "Производительность: продвинутая теория"
lang: ru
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

# Производительность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Пул объектов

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

В Unity есть готовый `UnityEngine.Pool.ObjectPool<T>`:

```csharp
var pool = new ObjectPool<Bullet>(
    createFunc: () => Instantiate(prefab),
    actionOnGet: b => b.gameObject.SetActive(true),
    actionOnRelease: b => b.gameObject.SetActive(false));
```

Возвращённый объект нужно сбросить в исходное состояние.

## Частые источники

LINQ и замыкания в `Update`, конкатенация строк, `GetComponent` и `Find` в кадре, API, возвращающие новый массив (берите версии с буфером, например `RaycastNonAlloc`).

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Unity: Profiler](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: ObjectPool](https://docs.unity.com/en-us/engine/current/manual)
