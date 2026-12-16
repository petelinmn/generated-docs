---
title: "GameObject и компоненты: базовая теория"
lang: ru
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

# GameObject и компоненты: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Редактор и проект](../01-editor-and-project/overview.ru.md) · **Время:** ~3 ч

Модуль о композиции, иерархии и префабах. 

> ⚠️ Проверить: фрагменты с API Unity сверены с документацией, но в редакторе Unity не запускались. Модели на чистом C# (файлы `*.cs` с выводом) запущены на .NET SDK 11; они показывают принцип, а не код движка.

## Композиция

Персонаж — это объект с `Transform`, `SpriteRenderer` или `MeshRenderer`, коллайдером, `Rigidbody` и вашими скриптами. Новое поведение добавляют компонентом, а не наследованием.

```csharp
[RequireComponent(typeof(Rigidbody))]
public class Mover : MonoBehaviour
{
    private Rigidbody _body;

    void Awake() => _body = GetComponent<Rigidbody>();   // cache, do not call every frame
}
```

`TryGetComponent(out Health health)` удобен, когда компонента может не быть.

## Иерархия

`Transform` дочернего объекта задан относительно родителя. Модель:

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

Локальные значения дула не менялись, а мировые изменились.

## Что запомнить

- Объект — контейнер компонентов
- Мировое положение складывается из родителей
- Ссылки на компоненты кэшируют
- Префаб — шаблон
- Удалённый объект «равен null»

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Unity: Object](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/object)
- [Unity: Prefabs](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: Transform](https://docs.unity.com/en-us/engine/current/manual)
