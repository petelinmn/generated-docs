---
title: "Рендеринг: базовая теория"
lang: ru
track: unity
kind: module
doc: basics
slug: 10-rendering
part: 2
tags: [unity, rendering, urp, hdrp, material, lighting, camera]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Рендеринг: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [GameObject и компоненты](../02-gameobjects-and-components/overview.ru.md) · **Время:** ~3 ч

Модуль о конвейерах, материалах, свете и стоимости кадра. 

> ⚠️ Проверить: фрагменты с API Unity сверены с документацией, но в редакторе Unity не запускались. Модели на чистом C# (файлы `*.cs` с выводом) запущены на .NET SDK 11; они показывают принцип, а не код движка.

## Камера и проекция

Вершина проходит преобразования: модель → вид → проекция → экран. Модель:

```csharp
// A model of what a vertex shader does: model -> view -> projection -> screen.
using System.Numerics;

var view = Matrix4x4.CreateLookAt(new Vector3(0, 0, 10), Vector3.Zero, Vector3.UnitY);
var projection = Matrix4x4.CreatePerspectiveFieldOfView(MathF.PI / 3, 16f / 9, 0.3f, 100f);

foreach (var point in new[] { new Vector3(2, 1, 0), new Vector3(2, 1, -10), new Vector3(2, 1, 20) })
{
    var clip = Vector4.Transform(new Vector4(point, 1), view * projection);
    if (clip.W <= 0) { Console.WriteLine($"z {point.Z,3}: behind the camera"); continue; }
    var x = (clip.X / clip.W + 1) / 2 * 1920;
    var y = (1 - clip.Y / clip.W) / 2 * 1080;
    Console.WriteLine($"z {point.Z,3}: screen ({x:0}, {y:0})");
}
```

```text
z   0: screen (1147, 446)
z -10: screen (1054, 493)
z  20: behind the camera
```

Дальняя точка проецируется ближе к центру — это перспектива.

## Материал

Материал = шейдер + значения (цвет, текстуры, гладкость). Меняя один общий материал, меняют все объекты с ним.

```csharp
var block = new MaterialPropertyBlock();   // per-object values without a new material
block.SetColor("_BaseColor", Color.red);
GetComponent<Renderer>().SetPropertyBlock(block);
```

Обращение к `renderer.material` создаёт **копию** материала.

## Что запомнить

- Конвейер выбирают рано
- Материал — шейдер и значения
- Копии материалов дорогие
- Считайте вызовы и перерисовку
- Мерить на устройстве

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Unity: Render pipelines](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: What's new in 6.7](https://docs.unity.com/en-us/engine/6000.7/manual/whats-new/unity67)
