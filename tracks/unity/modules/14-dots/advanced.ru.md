---
title: "DOTS: продвинутая теория"
lang: ru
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

# DOTS: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Job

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

`NativeArray` живёт вне управляемой кучи и освобождается вручную (`Dispose`). Система безопасности запрещает конфликтующий доступ.

## ECS

**Сущность** — идентификатор, **компонент** — данные (`IComponentData`), **система** — код над всеми подходящими сущностями.

> ⚠️ Проверить: API пакета Entities быстро меняется; сверяйтесь с версией пакета.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Unity: Entities](https://docs.unity3d.com/Packages/com.unity.entities@latest)
- [Unity: Job system](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: Burst](https://docs.unity3d.com/Packages/com.unity.burst@latest)
