---
title: "Exercises: data and architecture"
lang: en
track: unity
kind: module
doc: exercises
slug: 07-data-and-architecture
part: 2
tags: [unity, scriptableobject, events, architecture, dependencies]
status: draft
updated: 2026-12-16
---

# Exercises: data and architecture

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. A weapon

Describe weapon data with an asset.

<details><summary>Hint</summary>

`CreateAssetMenu`.

</details>

<details><summary>Solution</summary>

```csharp
[CreateAssetMenu(menuName = "Game/Weapon")]
public class Weapon : ScriptableObject
{
    public int damage = 10;
    public float cooldown = 0.5f;
}
```

</details>

## 2. A plain class

Move the cooldown rule out.

<details><summary>Hint</summary>

Without `MonoBehaviour`.

</details>

<details><summary>Solution</summary>

```csharp
public sealed class Cooldown(float duration)
{
    private float _readyAt;
    public bool TryUse(float now)
    {
        if (now < _readyAt) return false;
        _readyAt = now + duration;
        return true;
    }
}
```

</details>

## 3. A reset

Reset a static event at start.

<details><summary>Hint</summary>

An attribute.

</details>

<details><summary>Solution</summary>

```csharp
[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
static void Reset() => Scored = null;
```

</details>
