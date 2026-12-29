---
title: "Элементы и содержимое"
lang: ru
track: wpf
kind: module
doc: overview
slug: 04-controls-and-content
part: 1
levels: [1, 2, 3, 4]
tags: [wpf, controls, content-model]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Элементы и содержимое

🌐 **Русский** · [English](overview.en.md)

## Коротко

Элементы управления — кнопки, поля, списки — строятся на двух моделях: один объект в `Content` или коллекция в `Items`. Поэтому внутрь почти любого элемента можно положить что угодно.

## Ключевые идеи

- `ContentControl` держит один объект, `ItemsControl` — набор.
- Объект без шаблона показывается через `ToString()`.
- `TextBlock` состоит из встроенных элементов.
- Выбор читают через `SelectedItem`, `SelectedValue`, `IsChecked`.
- `SelectionChanged` всплывает из вложенных списков.
- `MaxLength` действует только на ввод пользователя.

## Минимальный пример

```xml
<Button>
    <StackPanel Orientation="Horizontal">
        <Ellipse Width="10" Height="10" Fill="Green" />
        <TextBlock Text="Ship" />
    </StackPanel>
</Button>
```

## Когда применять, а когда нет

- ✅ Стандартные элементы для форм и таблиц, свой вид — шаблонами.
- ❌ Писать свой элемент ради другого внешнего вида.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | модель содержимого, основные элементы ввода и выбора, чтение значений |
| [2. Продвинутая теория](advanced.ru.md) | выбор в списках, всплывающие события выбора, DataGrid, ограничения ввода |
| [3. Экспертная теория](expert.ru.md) | иерархия классов, справочник элементов, подвохи, вопросы |
| 4. Самопроверка | [квиз](quiz.ru.md), [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn wpf 04-controls-and-content level 5` |
| 6. Тесты | ещё не созданы — `/learn wpf 04-controls-and-content level 6` |

## Связанные материалы

- Пререквизиты: [03 · Компоновка](../03-layout/overview.ru.md)
- Дальше: [05 · Привязка данных](../05-data-binding/overview.ru.md)
