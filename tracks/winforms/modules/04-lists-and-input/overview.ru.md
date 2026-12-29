---
title: "Списки и ввод"
lang: ru
track: winforms
kind: module
doc: overview
slug: 04-lists-and-input
part: 1
levels: [1, 2, 3, 4]
tags: [winforms, listview, treeview, combobox, keyboard, focus]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Списки и ввод

🌐 **Русский** · [English](overview.en.md)

## Коротко

Для списков есть `ListBox`, `ListView` (строки с колонками) и `TreeView` (иерархия), для ввода — поля под тип данных: выбор из набора, текст по маске, число, дата. Порядок обхода клавишей Tab задаёт `TabIndex`.

## Ключевые идеи

- Выбирают поле, которое не даёт ввести неверное значение.
- Строка `ListView` — это `ListViewItem`, объект с данными кладут в `Tag`.
- `ComboBox` показывает `DisplayMember`, а отдаёт сам объект.
- `&` в тексте задаёт мнемонику (Alt + буква).
- Для огромных списков есть виртуальный режим.

## Минимальный пример

```csharp
var list = new ListView { Dock = DockStyle.Fill, View = View.Details };
list.Columns.Add("Customer", 160);
list.Items.Add(new ListViewItem("Anna"));
```

## Когда применять, а когда нет

- ✅ `ListView` — просмотр строк с несколькими колонками.
- ❌ Редактирование ячеек — это [`DataGridView`](../07-datagridview/overview.ru.md).

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `ListView`, `TreeView`, `ComboBox`, поля ввода, фокус |
| [2. Продвинутая теория](advanced.ru.md) | сортировка, `BeginUpdate`, события выделения, виртуальный режим |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы |
| 4. Самопроверка | [квиз](quiz.ru.md), [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn winforms 04-lists-and-input level 5` |
| 6. Тесты | ещё не созданы — `/learn winforms 04-lists-and-input level 6` |

## Связанные материалы

- Пререквизиты: [02 · Элементы и события](../02-controls-and-events/overview.ru.md), [03 · Компоновка](../03-layout/overview.ru.md)
- Дальше: [05 · Окна и диалоги](../05-forms-and-dialogs/overview.ru.md)
