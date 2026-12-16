---
title: "GameObjects and components: advanced theory"
lang: en
track: unity
kind: module
doc: advanced
slug: 02-gameobjects-and-components
part: 1
tags: [unity, gameobject, component, transform, prefab]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# GameObjects and components: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Creating and destroying

```csharp
var bullet = Instantiate(bulletPrefab, muzzle.position, muzzle.rotation);
Destroy(bullet, 3f);          // destroyed later, not immediately
```

`Destroy` postpones destruction: the object is available until the end of the current frame.

## Prefabs

A change of a prefab spreads to its instances, while an instance's **overrides** stay. A **prefab variant** inherits the base one and changes some properties.

## "Fake null"

A destroyed Unity object equals `null` by the `==` operator, but the managed C# object still exists. A model:

```csharp
// A model of Unity's "fake null": the C# object is alive, the native object is destroyed.
var enemy = new EngineObject("enemy");
enemy.Destroy();

Console.WriteLine($"enemy == null        : {enemy == null}");
Console.WriteLine($"enemy is null        : {enemy is null}");
Console.WriteLine($"enemy?.Name          : {enemy?.Name ?? "(null)"}");

class EngineObject(string name)
{
    private bool _destroyed;
    public string Name = name;
    public void Destroy() => _destroyed = true;

    public static bool operator ==(EngineObject? a, EngineObject? b) =>
        ReferenceEquals(b, null) ? ReferenceEquals(a, null) || a._destroyed : ReferenceEquals(a, b);
    public static bool operator !=(EngineObject? a, EngineObject? b) => !(a == b);
    public override bool Equals(object? obj) => ReferenceEquals(this, obj);
    public override int GetHashCode() => base.GetHashCode();
}
```

```text
enemy == null        : True
enemy is null        : False
enemy?.Name          : enemy
```

So `?.` and `??` do not work as expected for engine objects: check `if (enemy != null)`.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Unity: Object](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/object)
- [Unity: Prefabs](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: Transform](https://docs.unity.com/en-us/engine/current/manual)
