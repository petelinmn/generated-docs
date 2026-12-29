---
title: "Свойства зависимости"
lang: ru
track: wpf
kind: module
doc: overview
slug: 07-dependency-properties
part: 2
levels: [1, 2, 3, 4]
tags: [wpf, dependency-property, attached-property, value-precedence]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Свойства зависимости

🌐 **Русский** · [English](overview.en.md)

## Коротко

Свойство зависимости — свойство, значение которого вычисляется системой из нескольких источников. На нём держатся стили, привязки, анимация и наследование.

## Ключевые идеи

- Значения по умолчанию не занимают память в экземпляре.
- Локальное значение сильнее стиля.
- Приведение не теряет запрошенное значение.
- `SetCurrentValue` не разрушает привязку.
- Присоединённое свойство хранится на чужом объекте.
- Значение по умолчанию общее для всех экземпляров.

## Минимальный пример

```csharp
public static readonly DependencyProperty ValueProperty =
    DependencyProperty.Register(nameof(Value), typeof(int), typeof(RatingControl), new PropertyMetadata(0));

public int Value
{
    get => (int)GetValue(ValueProperty);
    set => SetValue(ValueProperty, value);
}
```

## Когда применять, а когда нет

- ✅ Свойства своих элементов управления.
- ❌ Свойства моделей представления.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | зачем нужны, регистрация, метаданные, приведение и проверка значения |
| [2. Продвинутая теория](advanced.ru.md) | приоритеты значений, наследование, присоединённые свойства, SetCurrentValue |
| [3. Экспертная теория](expert.ru.md) | полный порядок приоритетов, справочник, подвохи, вопросы |
| 4. Самопроверка | [квиз](quiz.ru.md), [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn wpf 07-dependency-properties level 5` |
| 6. Тесты | ещё не созданы — `/learn wpf 07-dependency-properties level 6` |

## Связанные материалы

- Пререквизиты: [05 · Привязка данных](../05-data-binding/overview.ru.md)
- Дальше: [08 · События и ввод](../08-routed-events-and-input/overview.ru.md)
