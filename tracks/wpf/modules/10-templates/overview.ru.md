---
title: "Шаблоны"
lang: ru
track: wpf
kind: module
doc: overview
slug: 10-templates
part: 2
levels: [1, 2, 3, 4]
tags: [wpf, control-template, data-template, visual-state]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Шаблоны

🌐 **Русский** · [English](overview.en.md)

## Коротко

Шаблоны задают, из чего состоит элемент (`ControlTemplate`) и как выглядят данные (`DataTemplate`). Поведение элемента при этом не меняется.

## Ключевые идеи

- Элементы управления не имеют своего вида.
- `TemplateBinding` передаёт свойства в шаблон.
- `ContentPresenter` показывает содержимое.
- `DataTemplate` с `DataType` применяется сам.
- `PART_`-имена — договор с кодом элемента.
- Состояния задаются триггерами или `VisualStateManager`.

## Минимальный пример

```xml
<DataTemplate DataType="{x:Type local:Order}">
    <TextBlock Text="{Binding Customer}" />
</DataTemplate>
```

## Когда применять, а когда нет

- ✅ Новая форма элемента, отображение объектов.
- ❌ Только цвета и отступы — хватит стиля.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | ControlTemplate, TemplateBinding, ContentPresenter, DataTemplate |
| [2. Продвинутая теория](advanced.ru.md) | выбор шаблона, именованные части, визуальные состояния |
| [3. Экспертная теория](expert.ru.md) | применение шаблона, справочник, подвохи, вопросы |
| 4. Самопроверка | [квиз](quiz.ru.md), [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn wpf 10-templates level 5` |
| 6. Тесты | ещё не созданы — `/learn wpf 10-templates level 6` |

## Связанные материалы

- Пререквизиты: [09 · Стили и триггеры](../09-resources-styles-triggers/overview.ru.md)
- Дальше: [11 · Списки и коллекции](../11-items-and-collections/overview.ru.md)
