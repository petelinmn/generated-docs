---
title: "Ввод"
lang: ru
track: unity
kind: module
doc: overview
slug: 05-input
part: 1
levels: [1, 2, 3, 4]
tags: [unity, input-system, input-actions, devices]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Ввод

🌐 **Русский** · [English](overview.en.md)

## Коротко

**Input System** отделяет **действия** («прыжок») от устройств (клавиша, кнопка геймпада). Код читает действия, а привязки меняются без правки скриптов.

## Ключевые идеи

- Действия отделены от устройств
- Привязки настраиваются
- Разовые нажатия принадлежат кадру
- Подписки симметричны
- Намерение удобно тестировать

## Минимальный пример

```csharp
// A model of why a key press read in FixedUpdate gets lost or doubled.
const double Fixed = 0.02;
var frames = new (double Duration, bool Pressed)[]
{
    (0.008, false), (0.008, true), (0.008, false),   // pressed in a frame without a physics step
    (0.008, false), (0.050, true), (0.008, false),   // pressed in a long frame with several steps
};

double accumulator = 0;
var frame = 0;
foreach (var (duration, pressed) in frames)
{
    frame++;
    accumulator += duration;
    int steps = 0, jumps = 0;
    while (accumulator >= Fixed - 1e-9) { accumulator -= Fixed; steps++; if (pressed) jumps++; }
    if (pressed) Console.WriteLine($"press in frame {frame}: {steps} physics step(s), read in FixedUpdate -> {jumps} jump(s)");
}

// the fix: remember the press in Update and consume it in FixedUpdate
accumulator = 0;
var requested = false;
var total = 0;
foreach (var (duration, pressed) in frames)
{
    requested |= pressed;                              // Update
    accumulator += duration;
    while (accumulator >= Fixed - 1e-9)                // FixedUpdate
    {
        accumulator -= Fixed;
        if (requested) { total++; requested = false; }
    }
}
Console.WriteLine($"buffered in Update: {total} jumps for 2 presses");
```

```text
press in frame 2: 0 physics step(s), read in FixedUpdate -> 0 jump(s)
press in frame 5: 3 physics step(s), read in FixedUpdate -> 3 jump(s)
buffered in Update: 2 jumps for 2 presses
```

## Когда это нужно

- **Нужно:** любая игра с управлением.
- **Особенно:** несколько платформ и устройств.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | действия и привязки |
| [2. Продвинутая](advanced.ru.md) | ввод и физика, фазы |
| [3. Экспертная](expert.ru.md) | раскладки, мультиплеер, тесты |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: интерфейс](../06-ui/overview.ru.md)
- [Физика](../04-physics/overview.ru.md)
- [Сетевая игра](../16-multiplayer/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
