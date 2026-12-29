---
title: "Quiz: Forms and dialogs"
lang: en
track: winforms
kind: module
doc: quiz
slug: 05-forms-and-dialogs
part: 1
tags: [winforms, modal-dialog, dialogresult, owner, taskdialog]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Quiz: Forms and dialogs

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which method opens a window modally?

- A) `Show`
- B) `ShowDialog`
- C) `Activate`

<details><summary>Answer</summary>

**B.** `Show` is modeless, `Activate` only brings forward. → [Basics](basics.en.md)

</details>

## 2. 🟢 What does a button's `DialogResult` do?

<details><summary>Answer</summary>

A click sets the form's result and closes the dialog. → [Basics](basics.en.md)

</details>

## 3. 🟢 What does `CancelButton` assign?

<details><summary>Answer</summary>

The button for the Esc key. → [Basics](basics.en.md)

</details>

## 4. 🟢 Is the dialog object alive after `ShowDialog`?

<details><summary>Answer</summary>

Yes, until `Dispose`. → [Basics](basics.en.md)

</details>

## 5. 🟢 What does a dialog closed with X return?

<details><summary>Answer</summary>

`Cancel`. → [Basics](basics.en.md)

</details>

## 6. 🟡 Can `Show` be called again on a closed modeless form?

<details><summary>Answer</summary>

No: `ObjectDisposedException`. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is the main form's `Enabled` during a dialog?

<details><summary>Answer</summary>

`True`: Windows blocks input. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 What close reason does an owned window get when the owner closes?

<details><summary>Answer</summary>

`FormOwnerClosing`. → [Advanced](advanced.en.md)

</details>

## 9. 🟡 Find the bug: `new SearchForm().Show(this);` in the "Search" button handler.

<details><summary>Answer</summary>

Every press opens one more window. → [Advanced](advanced.en.md)

</details>

## 10. 🔴 Why do timers work during `ShowDialog`?

<details><summary>Answer</summary>

A nested message loop runs. → [Expert](expert.en.md)

</details>

## 11. 🔴 What does the error `WFO1000` mean?

<details><summary>Answer</summary>

The property has no designer serialization setting. → [Expert](expert.en.md)

</details>
