---
title: "Физика: продвинутая теория"
lang: ru
track: unity
kind: module
doc: advanced
slug: 04-physics
part: 1
tags: [unity, physics, rigidbody, collider, trigger, raycast]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Физика: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Кто получает сообщения

| Пара | `OnCollision` |
|---|---|
| динамичное с любым | да |
| статичное и статичное | нет |
| статичное и кинематическое | нет |
| кинематическое и кинематическое | нет |

Триггер сообщает, если сам триггер динамический или кинематический, либо статический триггер пересекает динамическое или кинематическое тело.

## Туннелирование

```csharp
// A model of tunneling: a fast body jumps over a thin wall between two physics steps.
const double Step = 0.02, WallAt = 5.0, WallThickness = 0.1;

foreach (var speed in new[] { 4.0, 100.0 })
{
    Console.WriteLine($"speed {speed,3} m/s: discrete {Discrete(speed)}, swept {Swept(speed)}");
}

string Discrete(double speed)        // look only at the position after each step
{
    for (double x = 0, i = 0; i < 1000; i++)
    {
        x += speed * Step;
        if (x >= WallAt && x <= WallAt + WallThickness) return "HIT ";
        if (x > WallAt + WallThickness) return "MISS";
    }
    return "none";
}

string Swept(double speed)           // test the whole segment travelled during the step
{
    for (double x = 0, i = 0; i < 1000; i++)
    {
        var next = x + speed * Step;
        if (x <= WallAt + WallThickness && next >= WallAt) return "HIT ";
        x = next;
    }
    return "none";
}
```

```text
speed   4 m/s: discrete HIT , swept HIT
speed 100 m/s: discrete MISS, swept HIT
```

Быстрое тело перепрыгивает тонкую стену между шагами. Решения: режим обнаружения `Continuous`, `ContinuousDynamic` или `ContinuousSpeculative`, толще стены, меньше шаг, лучевая проверка для пуль.

## Запросы

```csharp
if (Physics.Raycast(origin, direction, out RaycastHit hit, 100f, groundMask))
    Debug.Log(hit.point);
```

Слои и матрица столкновений слоёв отсекают ненужные пары.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Unity: Interaction between collider types](https://docs.unity.com/en-us/engine/6000.3/manual/physics-section/physics-overview/collision-section/collider-interactions/collider-types-interaction)
- [Unity: Rigidbody.collisionDetectionMode](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/rigidbody/collisiondetectionmode)
- [Unity: Rigidbody.interpolation](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/rigidbody/interpolation)
