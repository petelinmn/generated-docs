---
title: "Квиз: DataGridView"
lang: ru
track: winforms
kind: module
doc: quiz
slug: 07-datagridview
part: 2
tags: [winforms, datagridview, data-binding, virtual-mode, cell-formatting]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Квиз: DataGridView

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что связывает колонку со свойством?

<details><summary>Ответ</summary>

`DataPropertyName`. → [Базовая](basics.ru.md)

</details>

## 2. 🟢 Меняет ли `Format` значение в объекте?

<details><summary>Ответ</summary>

Нет. → [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что убирает пустую строку внизу?

<details><summary>Ответ</summary>

`AllowUserToAddRows = false`. → [Базовая](basics.ru.md)

</details>

## 4. 🟢 Как получить объект строки?

<details><summary>Ответ</summary>

`DataBoundItem`. → [Базовая](basics.ru.md)

</details>

## 5. 🟢 Ячейка в режиме редактирования. Что в объекте?

<details><summary>Ответ</summary>

Старое значение. → [Базовая](basics.ru.md)

</details>

## 6. 🟡 Буквы в числовой колонке. Какое событие?

<details><summary>Ответ</summary>

`DataError`. → [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что делает `e.Cancel = true` в `CellValidating`?

<details><summary>Ответ</summary>

Не даёт покинуть ячейку. → [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 `grid.Sort` над `BindingList<T>`?

<details><summary>Ответ</summary>

`InvalidOperationException`. → [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Что задают в виртуальном режиме вместо `DataSource`?

<details><summary>Ответ</summary>

`RowCount` + `CellValueNeeded`. → [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Флажок «отстаёт». Что вызвать?

<details><summary>Ответ</summary>

`CommitEdit` в `CurrentCellDirtyStateChanged`. → [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Что означает `RowIndex == -1`?

<details><summary>Ответ</summary>

Щелчок по заголовку. → [Экспертная](expert.ru.md)

</details>
