---
title: "Скрипты и жизненный цикл: продвинутая теория"
lang: ru
track: unity
kind: module
doc: advanced
slug: 03-scripting-and-lifecycle
part: 1
tags: [unity, monobehaviour, lifecycle, update, serialization]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Скрипты и жизненный цикл: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Фиксированный шаг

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

За один кадр `FixedUpdate` может не выполниться ни разу или выполниться несколько раз. Долгий кадр ограничивается сверху: иначе физика не успевала бы догнать и кадры становились бы ещё длиннее.

> ⚠️ Проверить: значения по умолчанию `Fixed Timestep` (0,02 с) и `Maximum Allowed Timestep` в модели взяты для примера; смотрите настройки Time своего проекта.

## Что где делать

- Силы и движение `Rigidbody` — в `FixedUpdate`.
- Чтение ввода — в `Update`.
- Следование камеры — в `LateUpdate`.

## Сериализация

Значения полей `public` и `[SerializeField]` хранятся в сцене или префабе и **перекрывают** инициализатор в коде. Изменение значения по умолчанию в скрипте не меняет уже созданные объекты.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Unity: Event function execution order](https://docs.unity.com/en-us/engine/6000.3/manual/scripting/managing-update-order/execution-order)
- [Unity: Fixed updates](https://docs.unity.com/en-us/engine/6000.3/manual/scripting/managing-time-and-frame-rate/fixed-updates)
- [Unity: Time.maximumDeltaTime](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/time/maximumdeltatime)
