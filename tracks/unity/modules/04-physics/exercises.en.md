---
title: "Exercises: physics"
lang: en
track: unity
kind: module
doc: exercises
slug: 04-physics
part: 1
tags: [unity, physics, rigidbody, collider, trigger, raycast]
status: draft
updated: 2026-12-16
---

# Exercises: physics

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. A jump

Add a jump by impulse.

<details><summary>Hint</summary>

`ForceMode.Impulse`.

</details>

<details><summary>Solution</summary>

```csharp
_body.AddForce(Vector3.up * 5f, ForceMode.Impulse);
```

</details>

## 2. Ground

Check whether the character stands on the ground.

<details><summary>Hint</summary>

A ray downwards.

</details>

<details><summary>Solution</summary>

```csharp
bool grounded = Physics.Raycast(transform.position, Vector3.down, 1.1f, groundMask);
```

</details>

## 3. A calculation

At what speed does the model begin to miss a 0.1 m wall with a 0.02 step?

<details><summary>Hint</summary>

The distance per step.

</details>

<details><summary>Solution</summary>

When the distance per step exceeds the thickness: above 5 m/s a hit already depends on the phase.

</details>
