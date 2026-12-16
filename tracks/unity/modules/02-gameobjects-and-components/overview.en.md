---
title: "GameObjects and components"
lang: en
track: unity
kind: module
doc: overview
slug: 02-gameobjects-and-components
part: 1
levels: [1, 2, 3, 4]
tags: [unity, gameobject, component, transform, prefab]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# GameObjects and components

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A **GameObject** is an empty container, **components** give it behavior. `Transform` sets the position, and it is inherited down the hierarchy. A template of an object is a **prefab**.

## Key ideas

- An object is a container of components
- The world position is composed from parents
- Component references are cached
- A prefab is a template
- A destroyed object "equals null"

## Minimal example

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

## When you need this

- **Always:** this is Unity's basic object model.
- **Very many objects of one kind:** see [DOTS](../14-dots/overview.en.md).

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | composition and hierarchy |
| [2. Advanced](advanced.en.md) | creation, prefabs, fake null |
| [3. Expert](expert.en.md) | the native side, search, identifiers |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: scripting and the life cycle](../03-scripting-and-lifecycle/overview.en.md)
- [Software design: composition](../../../software-design/overview.en.md)
- [C#](../../../csharp/overview.en.md)
- [Track glossary](../../glossary.en.md)
