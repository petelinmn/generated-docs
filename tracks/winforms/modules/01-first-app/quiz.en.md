---
title: "Quiz: First app"
lang: en
track: winforms
kind: module
doc: quiz
slug: 01-first-app
part: 1
tags: [winforms, form, message-loop, form-lifecycle, sta]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Quiz: First app

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 When does `Application.Run(form)` return?

- A) right after the window is shown
- B) after the form is closed

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 2. 🟢 What is needed for a button to appear on a form?

<details><summary>Answer</summary>

Add it to `Controls`. → [Basics](basics.en.md)

</details>

## 3. 🟢 Which comes first: `Load` or `Shown`?

<details><summary>Answer</summary>

`Load`. → [Basics](basics.en.md)

</details>

## 4. 🟢 What does the user see if a handler runs `Thread.Sleep(5000)`?

<details><summary>Answer</summary>

A frozen window for 5 seconds. → [Basics](basics.en.md)

</details>

## 5. 🟢 What does `IsHandleCreated` give in the constructor of an ordinary form?

<details><summary>Answer</summary>

`False`. → [Basics](basics.en.md)

</details>

## 6. 🟡 How do you keep a window with unsaved data from closing?

<details><summary>Answer</summary>

`e.Cancel = true` in `OnFormClosing`. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 An application must live while either of two windows is open. What do you use?

<details><summary>Answer</summary>

`ApplicationContext`. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does WinForms do by default with an exception in a handler?

<details><summary>Answer</summary>

Shows a dialog offering to continue. → [Advanced](advanced.en.md)

</details>

## 9. 🟡 What is the default DPI mode?

<details><summary>Answer</summary>

`SystemAware`. → [Advanced](advanced.en.md)

</details>

## 10. 🔴 A background thread changes `Label.Text` without a debugger. What happens?

<details><summary>Answer</summary>

Most likely no exception, but it is a race with possible failures. → [Expert](expert.en.md)

</details>

## 11. 🔴 What happens when the `Handle` property is read?

<details><summary>Key points of a good answer</summary>

- a Windows window is created at once if there was none;
- `HandleCreated` is raised.

</details>
