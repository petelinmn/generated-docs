---
title: "Физика"
lang: ru
track: unity
kind: module
doc: overview
slug: 04-physics
part: 1
levels: [1, 2, 3, 4]
tags: [unity, physics, rigidbody, collider, trigger, raycast]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Физика

🌐 **Русский** · [English](overview.en.md)

## Коротко

**Коллайдер** задаёт форму, **Rigidbody** делает тело подвижным для физики. **Столкновения** толкают тела, **триггеры** только сообщают о пересечении.

## Ключевые идеи

- Форма и подвижность — разные компоненты
- Триггер не толкает
- Сообщениям нужно динамичное тело
- Быстрое может пролететь сквозь
- Силы на шаге физики

## Минимальный пример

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

## Когда это нужно

- **Нужна:** столкновения, падения, выстрелы, зоны.
- **Не обязательна:** пошаговые и интерфейсные игры.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | тела и сообщения |
| [2. Продвинутая](advanced.ru.md) | матрица, туннелирование, лучи |
| [3. Экспертная](expert.ru.md) | шаг, режимы, детерминизм |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: ввод](../05-input/overview.ru.md)
- [Производительность](../13-performance/overview.ru.md)
- [Алгоритмы](../../../algorithms/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
