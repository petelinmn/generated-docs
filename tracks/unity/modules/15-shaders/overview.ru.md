---
title: "Шейдеры"
lang: ru
track: unity
kind: module
doc: overview
slug: 15-shaders
part: 3
levels: [1, 2, 3, 4]
tags: [unity, shaders, shader-graph, hlsl, lighting]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Шейдеры

🌐 **Русский** · [English](overview.en.md)

## Коротко

**Шейдер** — программа для видеокарты. **Вершинный** преобразует вершины, **фрагментный** считает цвет пикселя. Пишут графом (**Shader Graph**) или на **HLSL**.

## Ключевые идеи

- Программа на GPU
- Пиксели независимы
- Свет — геометрия векторов
- Выборки стоят денег
- Следите за вариантами

## Минимальный пример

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

## Когда это нужно

- **Нужно:** особый вид, эффекты, оптимизация.
- **Обычно хватает:** стандартных шейдеров конвейера.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | пиксель за пикселем, Shader Graph |
| [2. Продвинутая](advanced.ru.md) | HLSL, свет, стоимость |
| [3. Экспертная](expert.ru.md) | варианты, точность, compute |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: сетевая игра](../16-multiplayer/overview.ru.md)
- [Производительность](../13-performance/overview.ru.md)
- [Архитектура компьютера](../../../computer-architecture/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
