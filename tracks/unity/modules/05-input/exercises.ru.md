---
title: "Упражнения: ввод"
lang: ru
track: unity
kind: module
doc: exercises
slug: 05-input
part: 1
tags: [unity, input-system, input-actions, devices]
status: draft
updated: 2026-12-16
---

# Упражнения: ввод

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Движение

Двигайте объект по действию `Move`.

<details><summary>Подсказка</summary>

`ReadValue<Vector2>`.

</details>

<details><summary>Решение</summary>

```csharp
var v = _move.ReadValue<Vector2>();
transform.position += new Vector3(v.x, 0, v.y) * speed * Time.deltaTime;
```

</details>

## 2. Буфер

Сделайте буфер прыжка на 100 мс.

<details><summary>Подсказка</summary>

Время нажатия.

</details>

<details><summary>Решение</summary>

```csharp
if (_jump.WasPressedThisFrame()) _jumpUntil = Time.time + 0.1f;
// in FixedUpdate
if (Time.time <= _jumpUntil && grounded) { Jump(); _jumpUntil = 0f; }
```

</details>

## 3. Интерфейс

Отделите намерение от устройства.

<details><summary>Подсказка</summary>

Интерфейс.

</details>

<details><summary>Решение</summary>

```csharp
public interface IPlayerIntent
{
    Vector2 Move { get; }
    bool ConsumeJump();
}
```

</details>
