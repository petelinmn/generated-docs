---
title: "Рендеринг: продвинутая теория"
lang: ru
track: unity
kind: module
doc: advanced
slug: 10-rendering
part: 2
tags: [unity, rendering, urp, hdrp, material, lighting, camera]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Рендеринг: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Выбор конвейера

| | URP | HDRP |
|---|---|---|
| платформы | мобильные, ПК, консоли, XR | мощные ПК и консоли |
| цель | производительность и гибкость | реалистичность |

Шейдеры и материалы разных конвейеров несовместимы: выбирают в начале проекта.

> ⚠️ Проверить: статус Built-in Render Pipeline в вашей версии Unity; для новых проектов берут URP или HDRP.

## Вызовы отрисовки

```csharp
// A model of why materials matter: the renderer switches state between different ones.
string[] mixed = ["rock", "wood", "rock", "wood", "rock", "wood", "rock", "wood"];
Console.WriteLine($"mixed order:          {Switches(mixed)} state changes");
Console.WriteLine($"sorted by material:   {Switches(mixed.Order().ToArray())} state changes");
Console.WriteLine($"one atlas material:   {Switches(mixed.Select(_ => "atlas").ToArray())} state changes");

static int Switches(string[] draws) => draws.Where((m, i) => i == 0 || m != draws[i - 1]).Count();
```

```text
mixed order:          8 state changes
sorted by material:   2 state changes
one atlas material:   1 state changes
```

Смены состояния стоят времени процессора. Помогают SRP Batcher, GPU instancing, статический batching и атласы.

## Свет

Запечённый свет (lightmaps) дёшев во время игры, динамический — гибок и дорог. Тени и количество источников задают в настройках конвейера.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Unity: Render pipelines](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: What's new in 6.7](https://docs.unity.com/en-us/engine/6000.7/manual/whats-new/unity67)
