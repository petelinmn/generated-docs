---
title: "Упражнения: физика"
lang: ru
track: unity
kind: module
doc: exercises
slug: 04-physics
part: 1
tags: [unity, physics, rigidbody, collider, trigger, raycast]
status: draft
updated: 2026-12-16
---

# Упражнения: физика

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Прыжок

Добавьте прыжок импульсом.

<details><summary>Подсказка</summary>

`ForceMode.Impulse`.

</details>

<details><summary>Решение</summary>

```csharp
_body.AddForce(Vector3.up * 5f, ForceMode.Impulse);
```

</details>

## 2. Земля

Проверьте, стоит ли персонаж на земле.

<details><summary>Подсказка</summary>

Луч вниз.

</details>

<details><summary>Решение</summary>

```csharp
bool grounded = Physics.Raycast(transform.position, Vector3.down, 1.1f, groundMask);
```

</details>

## 3. Расчёт

При какой скорости модель начнёт пропускать стену 0,1 м при шаге 0,02?

<details><summary>Подсказка</summary>

Путь за шаг.

</details>

<details><summary>Решение</summary>

Когда путь за шаг больше толщины: выше 5 м/с попадание уже зависит от фазы.

</details>
