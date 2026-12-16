---
title: "Ввод: продвинутая теория"
lang: ru
track: unity
kind: module
doc: advanced
slug: 05-input
part: 1
tags: [unity, input-system, input-actions, devices]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Ввод: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Ввод и физика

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

Нажатие «в этом кадре» принадлежит кадру: в `FixedUpdate` оно теряется или срабатывает несколько раз. Читайте в `Update` и передавайте в физику через флаг.

> ⚠️ Проверить: режим обновления ввода настраивается (в том числе под фиксированный шаг); модель показывает поведение при обработке раз в кадр.

## Фазы действия

`started`, `performed`, `canceled`. **Взаимодействия** (hold, tap) меняют, когда наступает `performed`.

```csharp
void OnEnable() => _jump.performed += OnJump;
void OnDisable() => _jump.performed -= OnJump;
```

## Переназначение

Пользовательские привязки сохраняют как переопределения и загружают при старте.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Unity: Input System](https://docs.unity3d.com/Packages/com.unity.inputsystem@latest)
- [Unity: What's new in 6.7](https://docs.unity.com/en-us/engine/6000.7/manual/whats-new/unity67)
