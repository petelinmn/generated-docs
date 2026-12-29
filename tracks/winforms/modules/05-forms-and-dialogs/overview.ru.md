---
title: "Окна и диалоги"
lang: ru
track: winforms
kind: module
doc: overview
slug: 05-forms-and-dialogs
part: 1
levels: [1, 2, 3, 4]
tags: [winforms, modal-dialog, dialogresult, owner, taskdialog]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Окна и диалоги

🌐 **Русский** · [English](overview.en.md)

## Коротко

Окно открывают модально (`ShowDialog`: код ждёт ответа) или немодально (`Show`: окна живут вместе). Диалог отвечает значением `DialogResult`, а данные — свойствами формы. Для стандартных вопросов и выбора файлов есть готовые диалоги.

## Ключевые идеи

- `AcceptButton` и `CancelButton` связывают Enter и Esc с кнопками.
- Кнопка с `DialogResult` сама закрывает диалог.
- Модальную форму освобождает тот, кто открыл (`using`).
- Немодальная освобождается при закрытии.
- Владелец (`Owner`) держит дочернее окно поверх себя.

## Минимальный пример

```csharp
using var dialog = new OrderDialog();
if (dialog.ShowDialog(this) == DialogResult.OK)
    Console.WriteLine(dialog.Customer);
```

## Когда применять, а когда нет

- ✅ Модальный диалог — когда без ответа продолжать нельзя.
- ❌ Модальное окно для поиска или палитры инструментов.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | модальные и немодальные формы, `DialogResult`, передача данных |
| [2. Продвинутая теория](advanced.ru.md) | одно немодальное окно, `TaskDialog`, файловые диалоги, async-формы |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы |
| 4. Самопроверка | [квиз](quiz.ru.md), [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn winforms 05-forms-and-dialogs level 5` |
| 6. Тесты | ещё не созданы — `/learn winforms 05-forms-and-dialogs level 6` |

## Связанные материалы

- Пререквизиты: [01 · Первое приложение](../01-first-app/overview.ru.md), [04 · Списки и ввод](../04-lists-and-input/overview.ru.md)
- Дальше: [06 · Привязка данных](../06-data-binding/overview.ru.md)
