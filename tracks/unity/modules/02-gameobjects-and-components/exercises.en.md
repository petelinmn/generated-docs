---
title: "Exercises: gameObjects and components"
lang: en
track: unity
kind: module
doc: exercises
slug: 02-gameobjects-and-components
part: 1
tags: [unity, gameobject, component, transform, prefab]
status: draft
updated: 2026-12-16
---

# Exercises: gameObjects and components

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Health

Write a `Health` component with damage and destruction.

<details><summary>Hint</summary>

A field and a method.

</details>

<details><summary>Solution</summary>

```csharp
public class Health : MonoBehaviour
{
    [SerializeField] private int points = 100;

    public void Damage(int amount)
    {
        points -= amount;
        if (points <= 0) Destroy(gameObject);
    }
}
```

</details>

## 2. Damage on touch

Deal damage if the object has `Health`.

<details><summary>Hint</summary>

`TryGetComponent`.

</details>

<details><summary>Solution</summary>

```csharp
void OnTriggerEnter(Collider other)
{
    if (other.TryGetComponent(out Health health)) health.Damage(10);
}
```

</details>

## 3. Detaching

How to detach an object keeping its world position?

<details><summary>Hint</summary>

`SetParent`.

</details>

<details><summary>Solution</summary>

```csharp
transform.SetParent(null, worldPositionStays: true);
```

</details>
