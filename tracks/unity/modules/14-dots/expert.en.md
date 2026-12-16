---
title: "DOTS: expert theory"
lang: en
track: unity
kind: module
doc: expert
slug: 14-dots
part: 3
tags: [unity, dots, ecs, job-system, burst]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# DOTS: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Archetypes and chunks

Entities with the same set of components form an **archetype** and lie in blocks (chunks). Adding or removing a component moves an entity into another archetype: a "structural change", which is deferred through a command buffer.

## Burst limits

Unmanaged types only: no classes, strings or virtual calls in a job.

## The hybrid

Scene objects are turned into entities by baking; UI and much else stays on GameObjects.

## Reference

| Type | Purpose |
|---|---|
| `IJob`, `IJobParallelFor` | jobs |
| `NativeArray<T>` | an unmanaged array |
| `JobHandle` | job dependencies |
| `IComponentData` | entity data |
| `ISystem` | a system |
| `EntityCommandBuffer` | deferred changes |

## Gotchas

### Gotcha 1. `Complete()` right after `Schedule`

The main thread waits, there is almost no parallelism.

### Gotcha 2. No `Dispose`

A native memory leak.

### Gotcha 3. ECS for the sake of ECS

For a hundred objects the complexity does not pay off.

## Code review checklist

- [ ] There is a measurement of where the bottleneck is
- [ ] Jobs without managed objects
- [ ] `NativeArray` is freed
- [ ] Dependencies are set through `JobHandle`
- [ ] Structural changes are deferred
- [ ] Burst is on

## Interview questions

**1. What is DOTS?**

<details><summary>Answer</summary>

ECS, the Job System, Burst.

</details>

**2. Why are arrays faster than objects?**

<details><summary>Answer</summary>

Memory locality.

</details>

**3. What is an archetype?**

<details><summary>Answer</summary>

An entity's set of components.

</details>

**4. Trick: is ECS needed for jobs?**

<details><summary>Answer</summary>

No.

</details>

**5. Burst limits?**

<details><summary>Answer</summary>

No managed objects.

</details>

**6. Why `ReadOnly`?**

<details><summary>Answer</summary>

To allow parallel reading.

</details>

**7. What is a structural change?**

<details><summary>Answer</summary>

A change of the component set.

</details>

**8. Who frees `NativeArray`?**

<details><summary>Answer</summary>

You.

</details>

**9. When is DOTS justified?**

<details><summary>Answer</summary>

Thousands of objects of one kind.

</details>

**10. How is `IJobParallelFor` different?**

<details><summary>Answer</summary>

It splits indices between threads.

</details>

## Cheat sheet

```text
contiguous data -> cache friendly
Job System + Burst, ECS optional
NativeArray: Dispose
schedule early, Complete late
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Unity: Entities](https://docs.unity3d.com/Packages/com.unity.entities@latest)
- [Unity: Job system](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: Burst](https://docs.unity3d.com/Packages/com.unity.burst@latest)
