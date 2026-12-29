---
title: "Quiz: Lists and input"
lang: en
track: winforms
kind: module
doc: quiz
slug: 04-lists-and-input
part: 1
tags: [winforms, listview, treeview, combobox, keyboard, focus]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Quiz: Lists and input

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What turns columns on in a `ListView`?

- A) `View = View.Details`
- B) `FullRowSelect = true`
- C) `View = View.List`

<details><summary>Answer</summary>

**A.** `FullRowSelect` is about selection, `List` is a list without columns. → [Basics](basics.en.md)

</details>

## 2. 🟢 Where do you keep the order object for a row?

<details><summary>Answer</summary>

In `Tag`. → [Basics](basics.en.md)

</details>

## 3. 🟢 What does `GetNodeCount(true)` return?

<details><summary>Answer</summary>

The number of all nodes, nested ones included. → [Basics](basics.en.md)

</details>

## 4. 🟢 Does `MaskedTextBox` reject an incomplete number?

<details><summary>Answer</summary>

No, only `MaskCompleted` is `false`. → [Basics](basics.en.md)

</details>

## 5. 🟢 What defines the Tab order?

<details><summary>Answer</summary>

`TabIndex`. → [Basics](basics.en.md)

</details>

## 6. 🟡 A column with `100`, `9`, `25` is sorted with `Sorting`. What order?

<details><summary>Answer</summary>

`100, 25, 9`: text is compared. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 How many times does `SelectedIndexChanged` fire when the selected row changes?

<details><summary>Answer</summary>

Twice: removal and setting. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 A million rows must be shown. What do you use?

<details><summary>Answer</summary>

Virtual mode. → [Advanced](advanced.en.md)

</details>

## 9. 🟡 Find the bug: `var o = (Order)list.SelectedItems[0].Tag!;` in `SelectedIndexChanged`.

<details><summary>Answer</summary>

`SelectedItems.Count` is not checked. → [Advanced](advanced.en.md)

</details>

## 10. 🔴 Can one `TreeNode` be added to two trees?

<details><summary>Answer</summary>

No, use `Clone()`. → [Expert](expert.en.md)

</details>

## 11. 🔴 Which `ComboBox` event reflects only the user's choice?

<details><summary>Answer</summary>

`SelectionChangeCommitted`. → [Expert](expert.en.md)

</details>
