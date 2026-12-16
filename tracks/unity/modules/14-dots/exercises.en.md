---
title: "Exercises: DOTS"
lang: en
track: unity
kind: module
doc: exercises
slug: 14-dots
part: 3
tags: [unity, dots, ecs, job-system, burst]
status: draft
updated: 2026-12-16
---

# Exercises: DOTS

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. A job

Write a job doubling an array.

<details><summary>Hint</summary>

`IJobParallelFor`.

</details>

<details><summary>Solution</summary>

```csharp
struct Twice : IJobParallelFor
{
    public NativeArray<int> Values;
    public void Execute(int i) => Values[i] *= 2;
}
```

</details>

## 2. A dependency

Run a second job after the first.

<details><summary>Hint</summary>

`JobHandle`.

</details>

<details><summary>Solution</summary>

```csharp
var a = first.Schedule();
var b = second.Schedule(a);
b.Complete();
```

</details>

## 3. A choice

Is ECS needed for 50 enemies?

<details><summary>Hint</summary>

Scale.

</details>

<details><summary>Solution</summary>

Usually not: GameObjects and a pool are enough.

</details>
