---
title: "Quiz: DataGridView"
lang: en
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

# Quiz: DataGridView

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What ties a column to a property?

<details><summary>Answer</summary>

`DataPropertyName`. → [Basics](basics.en.md)

</details>

## 2. 🟢 Does `Format` change the object's value?

<details><summary>Answer</summary>

No. → [Basics](basics.en.md)

</details>

## 3. 🟢 What removes the empty bottom row?

<details><summary>Answer</summary>

`AllowUserToAddRows = false`. → [Basics](basics.en.md)

</details>

## 4. 🟢 How do you get the row's object?

<details><summary>Answer</summary>

`DataBoundItem`. → [Basics](basics.en.md)

</details>

## 5. 🟢 A cell is being edited. What is in the object?

<details><summary>Answer</summary>

The old value. → [Basics](basics.en.md)

</details>

## 6. 🟡 Letters in a numeric column. Which event?

<details><summary>Answer</summary>

`DataError`. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does `e.Cancel = true` in `CellValidating` do?

<details><summary>Answer</summary>

Keeps the user in the cell. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 `grid.Sort` over a `BindingList<T>`?

<details><summary>Answer</summary>

`InvalidOperationException`. → [Advanced](advanced.en.md)

</details>

## 9. 🟡 What do you set instead of `DataSource` in virtual mode?

<details><summary>Answer</summary>

`RowCount` + `CellValueNeeded`. → [Advanced](advanced.en.md)

</details>

## 10. 🔴 A check box lags. What do you call?

<details><summary>Answer</summary>

`CommitEdit` in `CurrentCellDirtyStateChanged`. → [Expert](expert.en.md)

</details>

## 11. 🔴 What does `RowIndex == -1` mean?

<details><summary>Answer</summary>

A header click. → [Expert](expert.en.md)

</details>
