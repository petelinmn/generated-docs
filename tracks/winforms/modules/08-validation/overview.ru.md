---
title: "Проверка ввода"
lang: ru
track: winforms
kind: module
doc: overview
slug: 08-validation
part: 2
levels: [1, 2, 3, 4]
tags: [winforms, validation, errorprovider, causesvalidation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Проверка ввода

🌐 **Русский** · [English](overview.en.md)

## Коротко

Проверку ввода в WinForms строят на событии `Validating`: оно приходит, когда фокус покидает поле. Сообщение рядом с полем показывает `ErrorProvider`, всю форму проверяет `ValidateChildren`.

## Ключевые идеи

- `e.Cancel = true` — значение неверно.
- `ErrorProvider` не модален и не прерывает ввод.
- Перед сохранением проверяют всю форму.
- Кнопке отмены — `CausesValidation = false`.
- Правила предметной области живут в модели, а не в обработчиках.

## Минимальный пример

```csharp
name.Validating += (_, e) =>
{
    e.Cancel = name.Text.Length == 0;
    errors.SetError(name, e.Cancel ? "Enter a name" : "");
};
```

## Когда применять, а когда нет

- ✅ Подсказка пользователю на форме.
- ❌ Единственная защита данных: проверяйте и на стороне модели или сервера.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `Validating`, `ErrorProvider`, `ValidateChildren` |
| [2. Продвинутая теория](advanced.ru.md) | `CausesValidation`, отмена, `AutoValidate`, проверка модели |
| [3. Экспертная теория](expert.ru.md) | порядок событий, подвохи, вопросы |
| 4. Самопроверка | [квиз](quiz.ru.md), [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn winforms 08-validation level 5` |
| 6. Тесты | ещё не созданы — `/learn winforms 08-validation level 6` |

## Связанные материалы

- Пререквизиты: [02 · Элементы и события](../02-controls-and-events/overview.ru.md), [07 · DataGridView](../07-datagridview/overview.ru.md)
- Дальше: [09 · Меню и панели инструментов](../09-menus-and-toolbars/overview.ru.md)
