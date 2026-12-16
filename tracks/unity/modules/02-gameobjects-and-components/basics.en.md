---
title: "GameObjects and components: basics"
lang: en
track: unity
kind: module
doc: basics
slug: 02-gameobjects-and-components
part: 1
tags: [unity, gameobject, component, transform, prefab]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# GameObjects and components: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Editor and project](../01-editor-and-project/overview.en.md) · **Time:** ~3 h

The module is about composition, the hierarchy and prefabs. 

> ⚠️ Verify: the fragments using the Unity API were checked against the documentation but were not run in the Unity editor. The plain C# models (the `*.cs` files with output) were run on .NET SDK 11; they show the principle, not the engine code.

## Composition

A character is an object with a `Transform`, a `SpriteRenderer` or `MeshRenderer`, a collider, a `Rigidbody` and your scripts. New behavior is added with a component, not by inheritance.

```csharp
[RequireComponent(typeof(Rigidbody))]
public class Mover : MonoBehaviour
{
    private Rigidbody _body;

    void Awake() => _body = GetComponent<Rigidbody>();   // cache, do not call every frame
}
```

`TryGetComponent(out Health health)` is convenient when the component may be absent.

## The hierarchy

A child's `Transform` is set relative to its parent. A model:

```csharp
// A model of the Transform hierarchy: a child's world position depends on every parent.
using System.Numerics;

var tank = new Node("tank", new Vector2(10, 0), 0, 1);
var turret = new Node("turret", new Vector2(2, 0), 0, 1, tank);
var muzzle = new Node("muzzle", new Vector2(3, 0), 0, 1, turret);

Print("start");
turret.Degrees = 90;
Print("turret rotated 90 degrees");
tank.Scale = 2;
Print("tank scaled twice");

void Print(string title)
{
    var p = muzzle.World(Vector2.Zero);
    Console.WriteLine($"{title,-26} muzzle: ({MathF.Round(p.X, 1) + 0f}, {MathF.Round(p.Y, 1) + 0f})   local stays (3, 0)");
}

class Node(string name, Vector2 position, float degrees, float scale, Node? parent = null)
{
    public string Name = name;
    public float Degrees = degrees;
    public float Scale = scale;

    // scale, then rotate, then translate, then the same for the parent
    public Vector2 World(Vector2 point)
    {
        var p = Vector2.Transform(point * Scale, Matrix3x2.CreateRotation(Degrees * MathF.PI / 180)) + position;
        return parent is null ? p : parent.World(p);
    }
}
```

```text
start                      muzzle: (15, 0)   local stays (3, 0)
turret rotated 90 degrees  muzzle: (12, 3)   local stays (3, 0)
tank scaled twice          muzzle: (14, 6)   local stays (3, 0)
```

The muzzle's local values did not change, but the world ones did.

## What to remember

- An object is a container of components
- The world position is composed from parents
- Component references are cached
- A prefab is a template
- A destroyed object "equals null"

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Unity: Object](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/object)
- [Unity: Prefabs](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: Transform](https://docs.unity.com/en-us/engine/current/manual)
