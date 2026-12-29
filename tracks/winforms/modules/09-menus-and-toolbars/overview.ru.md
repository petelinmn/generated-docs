---
title: "Меню и панели инструментов"
lang: ru
track: winforms
kind: module
doc: overview
slug: 09-menus-and-toolbars
part: 2
levels: [1, 2, 3, 4]
tags: [winforms, menustrip, toolstrip, shortcuts, icommand]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Меню и панели инструментов

🌐 **Русский** · [English](overview.en.md)

## Коротко

Меню, панель инструментов, строка состояния и контекстное меню в WinForms — семейство `ToolStrip`: полосы, на которых лежат элементы-пункты. Пункт имеет обработчик щелчка, сочетание клавиш и, начиная с .NET 8, может быть привязан к команде `ICommand`.

## Ключевые идеи

- `MenuStrip`, `ToolStrip`, `StatusStrip`, `ContextMenuStrip` — родственники.
- Одно действие — один метод, много входов.
- `ShortcutKeys` работает, пока пункт включён.
- `Command` связывает доступность пункта с состоянием программы.
- `ProcessCmdKey` перехватывает клавиши всей формы.

## Минимальный пример

```csharp
var file = new ToolStripMenuItem("&File");
file.DropDownItems.Add("E&xit", null, (_, _) => Close());
var menu = new MenuStrip { Items = { file } };
```

## Когда применять, а когда нет

- ✅ Приложения с десятками действий.
- ❌ Диалог из двух кнопок.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `MenuStrip`, `ToolStrip`, `StatusStrip`, контекстное меню, сочетания клавиш |
| [2. Продвинутая теория](advanced.ru.md) | команды `ICommand`, `ProcessCmdKey`, динамические пункты |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы |
| 4. Самопроверка | [квиз](quiz.ru.md), [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn winforms 09-menus-and-toolbars level 5` |
| 6. Тесты | ещё не созданы — `/learn winforms 09-menus-and-toolbars level 6` |

## Связанные материалы

- Пререквизиты: [02 · Элементы и события](../02-controls-and-events/overview.ru.md)
- Дальше: [10 · Потоки и асинхронность](../10-threading-and-async/overview.ru.md)
