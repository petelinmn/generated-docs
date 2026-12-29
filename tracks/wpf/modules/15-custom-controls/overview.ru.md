---
title: "Свои элементы управления"
lang: ru
track: wpf
kind: module
doc: overview
slug: 15-custom-controls
part: 3
levels: [1, 2, 3, 4]
tags: [wpf, custom-control, user-control, generic-xaml, automation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Свои элементы управления

🌐 **Русский** · [English](overview.en.md)

## Коротко

Свой элемент делают двумя способами: `UserControl` собирает готовые элементы, custom control задаёт поведение и шаблон по умолчанию, который можно заменить.

## Ключевые идеи

- `UserControl` — композиция.
- Свойства зависимости.
- `Themes/Generic.xaml` и `DefaultStyleKey`.
- `PART_` и `OnApplyTemplate`.
- `SetCurrentValue` изнутри.
- Доступность через automation peer.

## Минимальный пример

```csharp
static QuantityBox() => DefaultStyleKeyProperty.OverrideMetadata(
    typeof(QuantityBox), new FrameworkPropertyMetadata(typeof(QuantityBox)));
```

## Когда применять, а когда нет

- ✅ Повторяющийся блок или новое поведение.
- ❌ Только другой вид — это шаблон.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | UserControl и custom control, свойства зависимости |
| [2. Продвинутая теория](advanced.ru.md) | generic.xaml, части шаблона, OnApplyTemplate |
| [3. Экспертная теория](expert.ru.md) | ключ стиля по умолчанию, доступность, подвохи, вопросы |
| 4. Самопроверка | [квиз](quiz.ru.md), [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn wpf 15-custom-controls level 5` |
| 6. Тесты | ещё не созданы — `/learn wpf 15-custom-controls level 6` |

## Связанные материалы

- Пререквизиты: [10 · Шаблоны](../10-templates/overview.ru.md)
- Дальше: [16 · Графика и анимация](../16-graphics-and-animation/overview.ru.md)
