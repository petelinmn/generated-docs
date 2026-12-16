---
title: "Performance: expert theory"
lang: en
track: unity
kind: module
doc: expert
slug: 13-performance
part: 3
tags: [unity, performance, profiler, garbage-collection, object-pool]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Performance: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## The garbage collector in Unity

At present (Mono and IL2CPP) the conservative Boehm collector with an incremental mode is used: the work is spread over frames. The move to CoreCLR changes the collector, see [module 18](../18-coreclr-migration/overview.en.md).

> ⚠️ Verify: GC behavior depends on the version and platform.

## Spreading work

Do not update everything every frame: in turns, by distance, by event.

## Tools

Profiler, Profile Analyzer, Memory Profiler, Frame Debugger; your own sections are marked with `ProfilerMarker`.

## Reference

| Problem | Technique |
|---|---|
| frequent object creation | a pool |
| many `Update` methods | a manager, events |
| strings in the UI | update on change |
| many draw calls | batching, instancing |
| heavy computations | jobs and Burst |

## Gotchas

### Gotcha 1. Optimizing by the editor

The editor adds overhead: measure a build.

### Gotcha 2. A pool without resetting state

A bullet flies with the old velocity.

### Gotcha 3. `GC.Collect` "just in case"

A long pause at a bad moment; fitting only on a loading screen.

## Code review checklist

- [ ] A profile first
- [ ] No allocations in a hot loop
- [ ] Frequent objects are pooled
- [ ] Measurements on the device
- [ ] Buffers are reused
- [ ] A frame budget is set

## Code review example 1: Shooting

**Before:**

```csharp
void Update()
{
    var hits = Physics.OverlapSphere(transform.position, radius);
    var target = hits.Where(h => h.CompareTag("Enemy"))
                     .OrderBy(h => (h.transform.position - transform.position).magnitude)
                     .FirstOrDefault();
    if (target != null) Instantiate(bulletPrefab, transform.position, Quaternion.identity);
}
```

**Comments:**

1. A new array and LINQ every frame.
2. `magnitude` takes a root although only a comparison is needed.
3. A bullet is created every frame with no cooldown and no pool.

**After:**

```csharp
private readonly Collider[] _hits = new Collider[32];

void Update()
{
    if (!_cooldown.TryUse(Time.time)) return;
    int count = Physics.OverlapSphereNonAlloc(transform.position, radius, _hits, enemyMask);
    Collider target = null;
    var best = float.MaxValue;
    for (var i = 0; i < count; i++)
    {
        var d = (_hits[i].transform.position - transform.position).sqrMagnitude;
        if (d < best) { best = d; target = _hits[i]; }
    }
    if (target != null) _pool.Get().Launch(transform.position, target.transform);
}
```

## Interview questions

**1. The frame budget at 60 fps?**

<details><summary>Answer</summary>

About 16.7 ms.

</details>

**2. Where to start?**

<details><summary>Answer</summary>

With a profile.

</details>

**3. What is a GC spike?**

<details><summary>Answer</summary>

A pause because of garbage collection.

</details>

**4. Why a pool?**

<details><summary>Answer</summary>

Not to create and destroy constantly.

</details>

**5. Trick: slow in the editor means slow in the game?**

<details><summary>Answer</summary>

Not necessarily.

</details>

**6. Why `sqrMagnitude`?**

<details><summary>Answer</summary>

A comparison without a root.

</details>

**7. Where to look for allocations?**

<details><summary>Answer</summary>

The GC Alloc column in the Profiler.

</details>

**8. What is incremental GC?**

<details><summary>Answer</summary>

Collection in parts.

</details>

**9. CPU or GPU?**

<details><summary>Answer</summary>

Compare the times in the Profiler.

</details>

**10. How to cut the cost of thousands of `Update`?**

<details><summary>Answer</summary>

One manager.

</details>

## Cheat sheet

```text
budget 16.7 ms at 60 fps
profile first, on device
no allocations in hot loops; pool frequent objects
NonAlloc APIs, sqrMagnitude
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Unity: Profiler](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: ObjectPool](https://docs.unity.com/en-us/engine/current/manual)
