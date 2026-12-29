---
title: "Quiz: Migration and interop"
lang: en
track: winforms
kind: module
doc: quiz
slug: 18-migration-and-interop
part: 3
tags: [winforms, migration, pinvoke, wndproc, elementhost]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Quiz: Migration and interop

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which method sees every window message?

<details><summary>Answer</summary>

`WndProc`. → [Basics](basics.en.md)

</details>

## 2. 🟢 How do you call a function from `user32.dll`?

<details><summary>Answer</summary>

P/Invoke. → [Basics](basics.en.md)

</details>

## 3. 🟢 Does `PostMessage` wait for processing?

<details><summary>Answer</summary>

No. → [Basics](basics.en.md)

</details>

## 4. 🟢 What do you do with messages you do not need?

<details><summary>Answer</summary>

`base.WndProc`. → [Basics](basics.en.md)

</details>

## 5. 🟡 What puts WPF into a form?

<details><summary>Answer</summary>

`ElementHost`. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 What replaces `BinaryFormatter` for the clipboard?

<details><summary>Answer</summary>

`SetDataAsJson` / `TryGetData`. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What replaces `MainMenu`?

<details><summary>Answer</summary>

`MenuStrip`. → [Advanced](advanced.en.md)

</details>

## 8. 🔴 Where do you register a hotkey?

<details><summary>Answer</summary>

`OnHandleCreated`. → [Expert](expert.en.md)

</details>

## 9. 🔴 Does `IMessageFilter` see `SendMessage` messages?

<details><summary>Answer</summary>

No. → [Expert](expert.en.md)

</details>

## 10. 🔴 What blocks messages from a less privileged program?

<details><summary>Answer</summary>

UIPI. → [Expert](expert.en.md)

</details>
