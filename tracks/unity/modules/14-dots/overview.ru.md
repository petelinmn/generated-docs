---
title: "DOTS"
lang: ru
track: unity
kind: module
doc: overview
slug: 14-dots
part: 3
levels: [1, 2, 3, 4]
tags: [unity, dots, ecs, job-system, burst]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# DOTS

🌐 **Русский** · [English](overview.en.md)

## Коротко

**DOTS** — это **ECS** (данные в компонентах, логика в системах), **Job System** (параллельные задачи) и компилятор **Burst**. Выигрыш — в обработке большого числа однотипных объектов.

## Ключевые идеи

- Данные плотно
- Jobs без гонок
- Burst требует простых типов
- ECS — данные отдельно от логики
- Нужен при большом масштабе

## Минимальный пример

```csharp
// A model of why data layout matters: summing one field over objects versus over an array.
using System.Diagnostics;
#pragma warning disable CS0649   // the padding fields are never assigned

const int Count = 2_000_000;
var objects = Enumerable.Range(0, Count).Select(i => new Enemy { X = 1, Speed = 2 }).ToArray();
Random.Shared.Shuffle(objects);                       // objects are scattered in memory
var xs = Enumerable.Repeat(1f, Count).ToArray();
var speeds = Enumerable.Repeat(2f, Count).ToArray();

var scattered = Time(() => { foreach (var e in objects) e.X += e.Speed; });
var packed = Time(() => { for (var i = 0; i < xs.Length; i++) xs[i] += speeds[i]; });

Console.WriteLine($"same result: {objects[0].X == xs[0]}");
Console.WriteLine($"contiguous arrays are faster: {packed < scattered}");

static double Time(Action update)
{
    update();                                         // warm up
    var watch = Stopwatch.StartNew();
    for (var i = 0; i < 9; i++) update();
    return watch.Elapsed.TotalMilliseconds;
}

class Enemy { public float X, Speed; public string Name = "enemy"; public double A, B, C, D; }
```

```text
same result: True
contiguous arrays are faster: True
```

## Когда это нужно

- **Нужно:** толпы, симуляции, большие миры.
- **Не нужно:** небольшая игра с десятками объектов.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | расположение данных, три части |
| [2. Продвинутая](advanced.ru.md) | jobs и ECS |
| [3. Экспертная](expert.ru.md) | архетипы, Burst, гибрид |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: шейдеры](../15-shaders/overview.ru.md)
- [Сетевая игра](../16-multiplayer/overview.ru.md)
- [Архитектура компьютера](../../../computer-architecture/overview.ru.md)
- [Потоки](../../../operating-systems/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
