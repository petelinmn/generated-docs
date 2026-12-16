---
title: "Шейдеры: базовая теория"
lang: ru
track: unity
kind: module
doc: basics
slug: 15-shaders
part: 3
tags: [unity, shaders, shader-graph, hlsl, lighting]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Шейдеры: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Рендеринг](../10-rendering/overview.ru.md) · **Время:** ~3 ч

Модуль о том, что считает видеокарта. 

> ⚠️ Проверить: фрагменты с API Unity сверены с документацией, но в редакторе Unity не запускались. Модели на чистом C# (файлы `*.cs` с выводом) запущены на .NET SDK 11; они показывают принцип, а не код движка.

## Фрагмент за фрагментом

Один и тот же код выполняется для каждого пикселя независимо. Модель освещённой сферы:

```csharp
// A model of a fragment shader: the same function runs for every pixel.
const int Width = 24, Height = 8;
var shades = " .:-=+*#";
for (var y = 0; y < Height; y++)
{
    var line = "";
    for (var x = 0; x < Width; x++)
    {
        // uv in 0..1, the light comes from the left
        double u = (x + 0.5) / Width * 2 - 1, v = (y + 0.5) / Height * 2 - 1;
        var z2 = 1 - u * u - v * v;
        if (z2 < 0) { line += " "; continue; }               // discard: outside the sphere
        var diffuse = Math.Max(0, -0.7 * u - 0.2 * v + 0.7 * Math.Sqrt(z2));
        line += shades[(int)Math.Round(Math.Min(diffuse, 1) * (shades.Length - 1))];
    }
    Console.WriteLine(line.TrimEnd());
}
```

```text
      =++===--::.
   *******++===-::.
 *######***++==--::.
*#######***++==--::.
**####****++===-::..
 +*****++++==--::..
   ==+=====--::..
      :::::..
```

## Shader Graph

Узлы соединяют визуально: текстура → умножить на цвет → Base Color. Свойства графа видны в материале.

## Что запомнить

- Программа на GPU
- Пиксели независимы
- Свет — геометрия векторов
- Выборки стоят денег
- Следите за вариантами

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Unity: Shader Graph](https://docs.unity3d.com/Packages/com.unity.shadergraph@latest)
- [Unity: Writing shaders](https://docs.unity.com/en-us/engine/current/manual)
