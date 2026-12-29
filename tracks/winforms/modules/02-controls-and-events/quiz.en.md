---
title: "Quiz: Controls and events"
lang: en
track: winforms
kind: module
doc: quiz
slug: 02-controls-and-events
part: 1
tags: [winforms, controls, events, event-handler, designer]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Quiz: Controls and events

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How do you subscribe to a click?

- A) `save.Click += OnSave;`
- B) `save.Click = OnSave();`

<details><summary>Answer</summary>

**A.** → [Basics](basics.en.md)

</details>

## 2. 🟢 What is `sender`?

<details><summary>Answer</summary>

The control that raised the event. → [Basics](basics.en.md)

</details>

## 3. 🟢 `PerformClick` on a disabled button?

<details><summary>Answer</summary>

Nothing happens. → [Basics](basics.en.md)

</details>

## 4. 🟢 Does `SelectedIndexChanged` fire when code sets the same index again?

<details><summary>Answer</summary>

No. → [Basics](basics.en.md)

</details>

## 5. 🟢 Where do you write form logic?

<details><summary>Answer</summary>

In `MainForm.cs`, not in `Designer.cs`. → [Basics](basics.en.md)

</details>

## 6. 🟡 Three buttons with a lambda using the `for` variable. What does the first print?

<details><summary>Answer</summary>

The value after the loop, 3. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 A button was removed from `Controls`. Will the form dispose it?

<details><summary>Answer</summary>

No. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does `e.Handled = true` in `KeyPress` do?

<details><summary>Answer</summary>

Keeps the character out of the box. → [Advanced](advanced.en.md)

</details>

## 9. 🟡 A form needs a key before the control. What do you enable?

<details><summary>Answer</summary>

`KeyPreview`. → [Advanced](advanced.en.md)

</details>

## 10. 🔴 The order of mouse click events on a button?

<details><summary>Answer</summary>

`MouseDown`, `Click`, `MouseClick`, `MouseUp`. → [Expert](expert.en.md)

</details>

## 11. 🔴 Two boxes synchronize each other through `TextChanged`. What can happen?

<details><summary>Key points of a good answer</summary>

- events calling each other;
- use a flag or compare values before assigning.

</details>
