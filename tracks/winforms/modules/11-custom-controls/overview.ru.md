---
title: "Свои элементы управления"
lang: ru
track: winforms
kind: module
doc: overview
slug: 11-custom-controls
part: 2
levels: [1, 2, 3, 4]
tags: [winforms, usercontrol, custom-control, designer, component]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Свои элементы управления

🌐 **Русский** · [English](overview.en.md)

## Коротко

Повторяющийся кусок интерфейса оформляют своим элементом: составным (`UserControl`), наследником готового элемента или полностью нарисованным самостоятельно. Наружу он отдаёт свойства и события.

## Ключевые идеи

- `UserControl` — маленькая форма внутри формы.
- Наследник меняет поведение одного элемента.
- Событие поднимают методы `OnXxx`.
- Атрибуты описывают свойства для дизайнера.

## Минимальный пример

```csharp
public class DigitsBox : TextBox
{
    protected override void OnKeyPress(KeyPressEventArgs e)
    {
        e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        base.OnKeyPress(e);
    }
}
```

## Когда применять, а когда нет

- ✅ Блок повторяется или имеет свою логику.
- ❌ Один раз сгруппировать поля — хватит `Panel`.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `UserControl`, свойства и события, дизайнер |
| [2. Продвинутая теория](advanced.ru.md) | наследование элементов, `On`-методы, `WFO1000` |
| [3. Экспертная теория](expert.ru.md) | три вида элементов, подвохи, вопросы |
| 4. Самопроверка | [квиз](quiz.ru.md), [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn winforms 11-custom-controls level 5` |
| 6. Тесты | ещё не созданы — `/learn winforms 11-custom-controls level 6` |

## Связанные материалы

- Пререквизиты: [02 · Элементы и события](../02-controls-and-events/overview.ru.md), [03 · Компоновка](../03-layout/overview.ru.md)
- Дальше: [12 · Рисование GDI+](../12-drawing/overview.ru.md)
