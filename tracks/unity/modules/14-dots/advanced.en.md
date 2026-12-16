---
title: "DOTS: advanced theory"
lang: en
track: unity
kind: module
doc: advanced
slug: 14-dots
part: 3
tags: [unity, dots, ecs, job-system, burst]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# DOTS: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## A job

```csharp
[BurstCompile]
struct MoveJob : IJobParallelFor
{
    public NativeArray<float3> Positions;
    [ReadOnly] public NativeArray<float3> Velocities;
    public float DeltaTime;

    public void Execute(int i) => Positions[i] += Velocities[i] * DeltaTime;
}

var handle = new MoveJob { /* ... */ }.Schedule(positions.Length, 64);
handle.Complete();
```

`NativeArray` lives outside the managed heap and is freed by hand (`Dispose`). The safety system forbids conflicting access.

## ECS

An **entity** is an identifier, a **component** is data (`IComponentData`), a **system** is code over all matching entities.

> ⚠️ Verify: the Entities package API changes quickly; check it against the package version.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Unity: Entities](https://docs.unity3d.com/Packages/com.unity.entities@latest)
- [Unity: Job system](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: Burst](https://docs.unity3d.com/Packages/com.unity.burst@latest)
