---
title: "DataGridView"
lang: ru
track: winforms
kind: module
doc: overview
slug: 07-datagridview
part: 2
levels: [1, 2, 3, 4]
tags: [winforms, datagridview, data-binding, virtual-mode, cell-formatting]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# DataGridView

🌐 **Русский** · [English](overview.en.md)

## Коротко

`DataGridView` — таблица с редактированием. Её привязывают к списку объектов, колонки описывают явно, вид ячеек меняют стилями и событиями, ввод проверяют до записи в объект. Для огромных объёмов есть виртуальный режим.

## Ключевые идеи

- `DataSource` + `DataPropertyName` связывают колонки со свойствами.
- `Value` — данные, `FormattedValue` — то, что видно.
- Правка попадает в объект после завершения редактирования ячейки.
- `DataError` ловит ошибки преобразования.
- Сортировка по клику требует источника, который умеет сортировать.

## Минимальный пример

```csharp
var grid = new DataGridView { Dock = DockStyle.Fill, DataSource = orders };
```

## Когда применять, а когда нет

- ✅ Редактируемые таблицы объектов.
- ❌ Простой список с одной колонкой — `ListBox`.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | колонки, привязка, форматирование, редактирование |
| [2. Продвинутая теория](advanced.ru.md) | проверка ячеек, `DataError`, сортировка, виртуальный режим |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы |
| 4. Самопроверка | [квиз](quiz.ru.md), [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn winforms 07-datagridview level 5` |
| 6. Тесты | ещё не созданы — `/learn winforms 07-datagridview level 6` |

## Связанные материалы

- Пререквизиты: [06 · Привязка данных](../06-data-binding/overview.ru.md)
- Дальше: [08 · Проверка ввода](../08-validation/overview.ru.md)
