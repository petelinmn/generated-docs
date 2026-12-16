---
title: "GameObject и компоненты"
lang: ru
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

# GameObject и компоненты

🌐 **Русский** · [English](overview.en.md)

## Коротко

**GameObject** — пустой контейнер, поведение ему дают **компоненты**. Положение задаёт `Transform`, и оно наследуется по иерархии. Шаблон объекта — **префаб**.

## Ключевые идеи

- Объект — контейнер компонентов
- Мировое положение складывается из родителей
- Ссылки на компоненты кэшируют
- Префаб — шаблон
- Удалённый объект «равен null»

## Минимальный пример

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

## Когда это нужно

- **Всегда:** это базовая модель объектов Unity.
- **Очень много однотипных объектов:** смотрите [DOTS](../14-dots/overview.ru.md).

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | композиция и иерархия |
| [2. Продвинутая](advanced.ru.md) | создание, префабы, ложный null |
| [3. Экспертная](expert.ru.md) | нативная сторона, поиск, идентификаторы |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: скрипты и жизненный цикл](../03-scripting-and-lifecycle/overview.ru.md)
- [Проектирование ПО: композиция](../../../software-design/overview.ru.md)
- [C#](../../../csharp/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
