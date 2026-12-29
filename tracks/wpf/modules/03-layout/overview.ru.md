---
title: "Компоновка"
lang: ru
track: wpf
kind: module
doc: overview
slug: 03-layout
part: 1
levels: [1, 2, 3, 4]
tags: [wpf, layout, panels, grid, measure-arrange]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Компоновка

🌐 **Русский** · [English](overview.en.md)

## Коротко

Элементы WPF располагают панели. Компоновка идёт в два прохода: Measure собирает желаемые размеры, Arrange назначает прямоугольники. Поэтому окно корректно меняет размер и масштаб без расчёта координат вручную.

## Ключевые идеи

- Размеры измеряются в единицах 1/96 дюйма.
- `Width` — запрос, `ActualWidth` — результат.
- `Grid` делит место на фиксированное, `Auto` и `*`.
- `DockPanel` занимает края по порядку объявления.
- `StackPanel` даёт бесконечное место вдоль направления: прокрутка и виртуализация в нём не работают.
- `Collapsed` освобождает место, `Hidden` — нет.

## Минимальный пример

```xml
<Grid ColumnDefinitions="Auto,*">
    <TextBlock Text="Customer" Margin="8" />
    <TextBox Grid.Column="1" Margin="8" />
</Grid>
```

## Когда применять, а когда нет

- ✅ Панели — для любого окна, которое меняет размер.
- ❌ Абсолютные координаты (`Canvas`) — только для рисования и диаграмм.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | два прохода, выравнивание, Grid, DockPanel, StackPanel, выбор панели |
| [2. Продвинутая теория](advanced.ru.md) | Visibility, преобразования, общие размеры, прокрутка, виртуализация |
| [3. Экспертная теория](expert.ru.md) | своя панель, справочник свойств, подвохи, code review, вопросы |
| 4. Самопроверка | [квиз](quiz.ru.md), [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn wpf 03-layout level 5` |
| 6. Тесты | ещё не созданы — `/learn wpf 03-layout level 6` |

## Связанные материалы

- Пререквизиты: [02 · XAML](../02-xaml/overview.ru.md)
- Дальше: [04 · Элементы и содержимое](../04-controls-and-content/overview.ru.md)
- То же в других треках: [UI в Unity](../../../unity/modules/06-ui/overview.ru.md)

