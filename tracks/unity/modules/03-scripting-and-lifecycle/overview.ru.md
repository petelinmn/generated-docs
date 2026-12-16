---
title: "Скрипты и жизненный цикл"
lang: ru
track: unity
kind: module
doc: overview
slug: 03-scripting-and-lifecycle
part: 1
levels: [1, 2, 3, 4]
tags: [unity, monobehaviour, lifecycle, update, serialization]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Скрипты и жизненный цикл

🌐 **Русский** · [English](overview.en.md)

## Коротко

Скрипт-компонент наследует `MonoBehaviour`, а движок вызывает его методы в заданные моменты. **`Update`** идёт раз в кадр, **`FixedUpdate`** — с фиксированным шагом.

## Ключевые идеи

- Движок вызывает ваши методы
- `Awake` — себя, `Start` — связи
- Физика живёт фиксированным шагом
- Скорости умножают на `deltaTime`
- Инспектор перекрывает код

## Минимальный пример

```csharp
// A model of the frame loop: FixedUpdate runs on a fixed step, Update once per frame.
const double Fixed = 0.02;       // fixed timestep, seconds
const double MaxDelta = 0.1;     // the clamp that stops the "spiral of death"

double accumulator = 0;
foreach (var frameTime in new[] { 0.016, 0.016, 0.050, 0.007, 0.500 })
{
    var delta = Math.Min(frameTime, MaxDelta);
    accumulator += delta;
    var steps = 0;
    while (accumulator >= Fixed - 1e-9) { accumulator -= Fixed; steps++; }   // FixedUpdate
    Console.WriteLine($"frame {frameTime * 1000,3:0} ms -> FixedUpdate x{steps}, Update x1 (deltaTime {delta * 1000:0} ms)");
}
```

```text
frame  16 ms -> FixedUpdate x0, Update x1 (deltaTime 16 ms)
frame  16 ms -> FixedUpdate x1, Update x1 (deltaTime 16 ms)
frame  50 ms -> FixedUpdate x3, Update x1 (deltaTime 50 ms)
frame   7 ms -> FixedUpdate x0, Update x1 (deltaTime 7 ms)
frame 500 ms -> FixedUpdate x5, Update x1 (deltaTime 100 ms)
```

## Когда это нужно

- **Всегда:** любой скрипт живёт по этим событиям.
- **Массовые объекты:** один менеджер вместо тысяч `Update`.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | скрипт, порядок, deltaTime |
| [2. Продвинутая](advanced.ru.md) | фиксированный шаг и сериализация |
| [3. Экспертная](expert.ru.md) | порядок между объектами, статика |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: физика](../04-physics/overview.ru.md)
- [Асинхронность](../08-async/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
