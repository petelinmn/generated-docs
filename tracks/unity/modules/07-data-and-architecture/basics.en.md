---
title: "Data and architecture: basics"
lang: en
track: unity
kind: module
doc: basics
slug: 07-data-and-architecture
part: 2
tags: [unity, scriptableobject, events, architecture, dependencies]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Data and architecture: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Scripting and the life cycle](../03-scripting-and-lifecycle/overview.en.md), [Software design](../../../software-design/overview.en.md) · **Time:** ~3 h

The module is about data, events and dependencies between parts of a game. 

> ⚠️ Verify: the fragments using the Unity API were checked against the documentation but were not run in the Unity editor. The plain C# models (the `*.cs` files with output) were run on .NET SDK 11; they show the principle, not the engine code.

## ScriptableObject

```csharp
[CreateAssetMenu(menuName = "Game/Enemy data")]
public class EnemyData : ScriptableObject
{
    public int maxHealth = 30;
    public float speed = 2f;
}

public class Enemy : MonoBehaviour
{
    [SerializeField] private EnemyData data;
    private int _health;

    void Awake() => _health = data.maxHealth;
}
```

A thousand enemies refer to one asset, and a designer changes numbers without code.

## The shared asset and state

```csharp
// A model of ScriptableObject: many objects share one asset, so writes are visible to everyone.
var goblinData = new EnemyData { MaxHealth = 30 };
var first = new Enemy(goblinData);
var second = new Enemy(goblinData);

first.Health -= 10;                                   // runtime state lives in the instance
Console.WriteLine($"instance state:  first {first.Health}, second {second.Health}, asset {goblinData.MaxHealth}");

first.Data.MaxHealth -= 10;                           // writing into the shared asset
Console.WriteLine($"asset changed:   second sees max {second.Data.MaxHealth}, new enemy starts with {new Enemy(goblinData).Health}");

class EnemyData { public int MaxHealth; }
class Enemy(EnemyData data)
{
    public EnemyData Data = data;
    public int Health = data.MaxHealth;
}
```

```text
instance state:  first 20, second 30, asset 30
asset changed:   second sees max 20, new enemy starts with 20
```

Changing state belongs to the instance. A write into the asset is visible to everyone, and in the editor it also survives Play.

## What to remember

- Data apart from the scene
- State in the instance
- A subscription needs an unsubscription
- Dependencies are explicit
- Rules are plain C#

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Unity: ScriptableObject](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: Object](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/object)
