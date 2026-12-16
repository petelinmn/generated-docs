---
title: "Exercises: input"
lang: en
track: unity
kind: module
doc: exercises
slug: 05-input
part: 1
tags: [unity, input-system, input-actions, devices]
status: draft
updated: 2026-12-16
---

# Exercises: input

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Movement

Move an object by the `Move` action.

<details><summary>Hint</summary>

`ReadValue<Vector2>`.

</details>

<details><summary>Solution</summary>

```csharp
var v = _move.ReadValue<Vector2>();
transform.position += new Vector3(v.x, 0, v.y) * speed * Time.deltaTime;
```

</details>

## 2. A buffer

Make a 100 ms jump buffer.

<details><summary>Hint</summary>

The time of the press.

</details>

<details><summary>Solution</summary>

```csharp
if (_jump.WasPressedThisFrame()) _jumpUntil = Time.time + 0.1f;
// in FixedUpdate
if (Time.time <= _jumpUntil && grounded) { Jump(); _jumpUntil = 0f; }
```

</details>

## 3. An interface

Separate intent from device.

<details><summary>Hint</summary>

An interface.

</details>

<details><summary>Solution</summary>

```csharp
public interface IPlayerIntent
{
    Vector2 Move { get; }
    bool ConsumeJump();
}
```

</details>
