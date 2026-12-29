---
title: "Quiz: Windows, navigation and dialogs"
lang: en
track: wpf
kind: module
doc: quiz
slug: 14-windows-navigation-dialogs
part: 2
tags: [wpf, window, dialog, navigation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Quiz: Windows, navigation and dialogs

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `ShowDialog` return after an `IsCancel` button?

<details><summary>Answer</summary>

`false`. → [Basics](basics.en.md)

</details>

## 2. 🟢 What does `DialogResult = true` do?

<details><summary>Answer</summary>

Sets the result and closes the window. → [Basics](basics.en.md)

</details>

## 3. 🟢 How do you respond to Enter?

<details><summary>Answer</summary>

`IsDefault="True"`. → [Basics](basics.en.md)

</details>

## 4. 🟢 `DialogResult` in a window opened with `Show`?

<details><summary>Answer</summary>

`InvalidOperationException`. → [Basics](basics.en.md)

</details>

## 5. 🟢 Which dialog picks a folder?

<details><summary>Answer</summary>

`OpenFolderDialog`. → [Basics](basics.en.md)

</details>

## 6. 🟡 How do you cancel a close?

<details><summary>Answer</summary>

`e.Cancel = true` in `Closing`. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is visible right after `Frame.Navigate`?

<details><summary>Answer</summary>

The transition is only queued. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 How does a view model ask "delete?"

<details><summary>Answer</summary>

Through a dialog service. → [Advanced](advanced.en.md)

</details>

## 9. 🟡 How do you make screens without `Page`?

<details><summary>Answer</summary>

A `ContentControl` and implicit `DataTemplate`s. → [Advanced](advanced.en.md)

</details>

## 10. 🔴 Where does an `HWND` first exist?

<details><summary>Answer</summary>

`SourceInitialized`. → [Expert](expert.en.md)

</details>

## 11. 🔴 How do you ask the user asynchronously before closing?

<details><summary>Key points of a good answer</summary>

- cancel the close;
- await the answer;
- set a flag and call `Close` again.

</details>
