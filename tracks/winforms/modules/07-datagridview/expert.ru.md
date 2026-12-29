---
title: "DataGridView: экспертная теория"
lang: ru
track: winforms
kind: module
doc: expert
slug: 07-datagridview
part: 2
tags: [winforms, datagridview, data-binding, virtual-mode, cell-formatting]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# DataGridView: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Как это устроено

В отличие от `ListBox` или `ListView`, `DataGridView` не обёртка над нативным элементом: он рисует ячейки сам. Ячейка — объект-шаблон своей колонки; строки по возможности остаются «общими» (shared), пока к ним не обращаются по отдельности, что экономит память.

## Справочник

| События | Когда |
|---|---|
| `CellBeginEdit`, `CellEndEdit` | начало и конец редактирования |
| `CellValidating`, `RowValidating` | уход из ячейки, из строки |
| `CellValueChanged` | значение изменилось |
| `CurrentCellDirtyStateChanged` | в редакторе незафиксированное изменение |
| `CellContentClick` | щелчок по кнопке, ссылке, флажку |
| `CellFormatting`, `CellParsing` | значение в текст и обратно |
| `CellPainting`, `RowPostPaint` | своё рисование |

| Свойство | Значения |
|---|---|
| `EditMode` | `EditOnKeystrokeOrF2` (по умолчанию), `EditOnEnter`, `EditOnF2`, `EditOnKeystroke`, `EditProgrammatically` |
| `SelectionMode` | `RowHeaderSelect` (по умолчанию), `FullRowSelect`, `CellSelect`, `FullColumnSelect`, `ColumnHeaderSelect` |

## Подвохи

1. Флажок не меняет значение в модели, пока ячейка не зафиксирована: в `CurrentCellDirtyStateChanged` вызывают `CommitEdit`.
2. `CellValidating` не вызывается из `EndEdit`.
3. Индекс строки `-1` — это заголовок: в `CellContentClick` его проверяют.
4. `Sort` над `BindingList<T>` бросает `InvalidOperationException`.
5. Обращение к `Rows[i]` в большой таблице разворачивает общую строку.
6. `CellFormatting` может вызываться для одной ячейки много раз.

## Компромиссы

| Выбор | За | Против |
|---|---|---|
| привязка | мало кода | все объекты в памяти, сортировка не из коробки |
| виртуальный режим | любой объём | всё вручную |
| `DataTable` | сортировка и фильтрация | нет типизированных объектов |

## Чек-лист code review

- Обработан `DataError`.
- `RowIndex >= 0` проверяется в обработчиках щелчка.
- `EndEdit` перед сохранением.
- В обработчиках отрисовки нет создания ресурсов и запросов к базе.
- Большие объёмы — виртуальный режим или постраничная загрузка.

## Вопросы с собеседований

**1. Чем `Value` отличается от `FormattedValue`?**

<details><summary>Ответ</summary>

Первое — данные, второе — то, что показано.

</details>

**2. Как получить объект строки?**

<details><summary>Ответ</summary>

`Rows[i].DataBoundItem`.

</details>

**3. Почему клик по заголовку не сортирует?**

<details><summary>Ответ</summary>

Источник не поддерживает сортировку.

</details>

**4. Когда правка попадает в объект?**

<details><summary>Ответ</summary>

После фиксации ячейки.

</details>

**5. Подвох: почему состояние флажка «отстаёт на щелчок»?**

<details><summary>Ответ</summary>

Значение не зафиксировано; нужен `CommitEdit`.

</details>

**6. Зачем `DataError`?**

<details><summary>Ответ</summary>

Обрабатывать ошибки преобразования и отображения.

</details>

**7. Как показать миллион строк?**

<details><summary>Ответ</summary>

`VirtualMode`, `RowCount`, `CellValueNeeded`.

</details>

**8. Как раскрасить строку по условию?**

<details><summary>Ответ</summary>

`CellFormatting` + `e.CellStyle`.

</details>

**9. Подвох: вызвали `EndEdit`, а `CellValidating` молчит. Ошибка?**

<details><summary>Ответ</summary>

Нет, проверка идёт при уходе из ячейки.

</details>

**10. Что делает `AutoGenerateColumns`?**

<details><summary>Ответ</summary>

Создаёт колонки по свойствам источника.

</details>

## Шпаргалка

```text
AutoGenerateColumns=false; new DataGridViewTextBoxColumn { DataPropertyName=..., HeaderText=... }
CellFormatting / CellValidating / DataError / CellValueNeeded
grid.EndEdit(); bindingSource.EndEdit();
```

## Связанные материалы

- [06 · Привязка данных](../06-data-binding/expert.ru.md)

## Источники

- [DataGridView class](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.datagridview)
- [Performance best practices](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/controls/best-practices-for-scaling-the-windows-forms-datagridview-control)
