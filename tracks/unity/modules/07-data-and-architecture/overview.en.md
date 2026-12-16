---
title: "Data and architecture"
lang: en
track: unity
kind: module
doc: overview
slug: 07-data-and-architecture
part: 2
levels: [1, 2, 3, 4]
tags: [unity, scriptableobject, events, architecture, dependencies]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Data and architecture

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A **ScriptableObject** keeps data in an asset apart from a scene. Links between systems are made with **events** and explicit dependencies, not by searching for objects.

## Key ideas

- Data apart from the scene
- State in the instance
- A subscription needs an unsubscription
- Dependencies are explicit
- Rules are plain C#

## Minimal example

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

## When you need this

- **Needed:** as soon as there are more than two systems.
- **Do not overcomplicate:** inspector fields are enough for a prototype.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | ScriptableObject and state |
| [2. Advanced](advanced.en.md) | events and dependencies |
| [3. Expert](expert.en.md) | asset life, event channels, assemblies |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: asynchrony](../08-async/overview.en.md)
- [Testing](../12-testing/overview.en.md)
- [Software design](../../../software-design/overview.en.md)
- [C#: events](../../../csharp/overview.en.md)
- [Track glossary](../../glossary.en.md)
