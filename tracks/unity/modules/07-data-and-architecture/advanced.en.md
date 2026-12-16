---
title: "Data and architecture: advanced theory"
lang: en
track: unity
kind: module
doc: advanced
slug: 07-data-and-architecture
part: 2
tags: [unity, scriptableobject, events, architecture, dependencies]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Data and architecture: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Events

```csharp
public class Health : MonoBehaviour
{
    public event Action<int> Changed;
    public void Damage(int amount) => Changed?.Invoke(_points -= amount);
    private int _points = 100;
}
```

```csharp
// A subscription that is never removed keeps a "destroyed" object alive and called.
var score = new Score();
for (var level = 1; level <= 3; level++)
{
    var hud = new Hud(level);
    score.Changed += hud.Show;          // no matching -= when the level is unloaded
}
score.Add(10);
Console.WriteLine($"handlers still attached: {score.HandlerCount}");

class Score
{
    public event Action<int>? Changed;
    private int _value;
    public int HandlerCount => Changed?.GetInvocationList().Length ?? 0;
    public void Add(int points) => Changed?.Invoke(_value += points);
}
class Hud(int level)
{
    public void Show(int value) => Console.WriteLine($"HUD of level {level}: {value}");
}
```

```text
HUD of level 1: 10
HUD of level 2: 10
HUD of level 3: 10
handlers still attached: 3
```

Unsubscribe where you subscribed: `OnEnable` and `OnDisable`.

## Dependencies

| Way | When |
|---|---|
| an inspector field | links inside a prefab or a scene |
| passing at creation (`Init`) | objects created by code |
| a service from the scene root | shared systems |
| a singleton | rarely: a hidden dependency and order |

## Separation

Game rules are written as plain C# classes, and `MonoBehaviour` stays a thin layer: then they can be tested without a scene.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Unity: ScriptableObject](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: Object](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/object)
