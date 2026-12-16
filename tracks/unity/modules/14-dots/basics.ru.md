---
title: "DOTS: базовая теория"
lang: ru
track: unity
kind: module
doc: basics
slug: 14-dots
part: 3
tags: [unity, dots, ecs, job-system, burst]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# DOTS: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Производительность](../13-performance/overview.ru.md), [Архитектура компьютера: кэш](../../../computer-architecture/overview.ru.md) · **Время:** ~4 ч

Модуль о расположении данных, задачах и сущностях. 

> ⚠️ Проверить: фрагменты с API Unity сверены с документацией, но в редакторе Unity не запускались. Модели на чистом C# (файлы `*.cs` с выводом) запущены на .NET SDK 11; они показывают принцип, а не код движка.

## Почему расположение данных важно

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

Результат одинаковый, но плотные массивы читаются быстрее: процессор грузит память кэш-линиями и предсказывает последовательный доступ.

## Три части

| Часть | Задача |
|---|---|
| Job System | параллельная работа без гонок |
| Burst | компиляция подмножества C# в быстрый машинный код |
| Entities (ECS) | хранение данных и системы |

Первые две можно использовать без ECS.

## Что запомнить

- Данные плотно
- Jobs без гонок
- Burst требует простых типов
- ECS — данные отдельно от логики
- Нужен при большом масштабе

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Unity: Entities](https://docs.unity3d.com/Packages/com.unity.entities@latest)
- [Unity: Job system](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: Burst](https://docs.unity3d.com/Packages/com.unity.burst@latest)
