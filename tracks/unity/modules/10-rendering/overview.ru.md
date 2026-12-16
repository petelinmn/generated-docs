---
title: "Рендеринг"
lang: ru
track: unity
kind: module
doc: overview
slug: 10-rendering
part: 2
levels: [1, 2, 3, 4]
tags: [unity, rendering, urp, hdrp, material, lighting, camera]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Рендеринг

🌐 **Русский** · [English](overview.en.md)

## Коротко

Кадр строит **конвейер рендеринга**: обычно **URP** (широкий круг платформ) или **HDRP** (высокая графика). Вид объекта задают **материал** и шейдер, картинку — камеры и свет.

## Ключевые идеи

- Конвейер выбирают рано
- Материал — шейдер и значения
- Копии материалов дорогие
- Считайте вызовы и перерисовку
- Мерить на устройстве

## Минимальный пример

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

## Когда это нужно

- **Всегда:** выбор конвейера определяет проект.
- **2D-игры:** URP с 2D-рендерером.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | камера и материалы |
| [2. Продвинутая](advanced.ru.md) | конвейеры, вызовы, свет |
| [3. Экспертная](expert.ru.md) | порядок кадра, узкие места |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Шейдеры](../15-shaders/overview.ru.md)
- [Производительность](../13-performance/overview.ru.md)
- [Архитектура компьютера](../../../computer-architecture/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
