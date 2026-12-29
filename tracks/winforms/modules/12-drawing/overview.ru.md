---
title: "Рисование GDI+"
lang: ru
track: winforms
kind: module
doc: overview
slug: 12-drawing
part: 2
levels: [1, 2, 3, 4]
tags: [winforms, gdi-plus, painting, double-buffering, graphics]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Рисование GDI+

🌐 **Русский** · [English](overview.en.md)

## Коротко

Всё, чего нет среди готовых элементов, рисуют через GDI+: объект `Graphics` в методе `OnPaint`. Окно перерисовывается по требованию системы, поэтому рисунок строят из данных заново каждый раз, а об изменении сообщают вызовом `Invalidate`.

## Ключевые идеи

- Рисуют только в `OnPaint` (или событии `Paint`).
- `Invalidate` просит перерисовать, `Update` рисует немедленно.
- `Pen`, `Brush`, `Bitmap` освобождают.
- Двойная буферизация убирает мерцание.

## Минимальный пример

```csharp
panel.Paint += (_, e) =>
{
    using var brush = new SolidBrush(Color.SteelBlue);
    e.Graphics.FillRectangle(brush, 10, 10, 50, 100);
};
```

## Когда применять, а когда нет

- ✅ Диаграммы, индикаторы, особые виды.
- ❌ То, что делают готовые элементы и их свойства.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `OnPaint`, `Graphics`, `Invalidate`, перья и кисти |
| [2. Продвинутая теория](advanced.ru.md) | преобразования, текст, двойная буферизация, GDI-объекты |
| [3. Экспертная теория](expert.ru.md) | сообщения отрисовки, подвохи, вопросы |
| 4. Самопроверка | [квиз](quiz.ru.md), [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn winforms 12-drawing level 5` |
| 6. Тесты | ещё не созданы — `/learn winforms 12-drawing level 6` |

## Связанные материалы

- Пререквизиты: [11 · Свои элементы управления](../11-custom-controls/overview.ru.md)
- Дальше: [13 · DPI и темы оформления](../13-dpi-and-theming/overview.ru.md)
