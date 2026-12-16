---
title: "Упражнения: DOTS"
lang: ru
track: unity
kind: module
doc: exercises
slug: 14-dots
part: 3
tags: [unity, dots, ecs, job-system, burst]
status: draft
updated: 2026-12-16
---

# Упражнения: DOTS

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Job

Напишите job удвоения массива.

<details><summary>Подсказка</summary>

`IJobParallelFor`.

</details>

<details><summary>Решение</summary>

```csharp
struct Twice : IJobParallelFor
{
    public NativeArray<int> Values;
    public void Execute(int i) => Values[i] *= 2;
}
```

</details>

## 2. Зависимость

Запустите вторую задачу после первой.

<details><summary>Подсказка</summary>

`JobHandle`.

</details>

<details><summary>Решение</summary>

```csharp
var a = first.Schedule();
var b = second.Schedule(a);
b.Complete();
```

</details>

## 3. Выбор

Нужен ли ECS для 50 врагов?

<details><summary>Подсказка</summary>

Масштаб.

</details>

<details><summary>Решение</summary>

Обычно нет: достаточно GameObject и пула.

</details>
