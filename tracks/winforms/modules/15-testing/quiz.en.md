---
title: "Quiz: Testing"
lang: en
track: winforms
kind: module
doc: quiz
slug: 15-testing
part: 3
tags: [winforms, testing, xunit, sta, ui-automation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Quiz: Testing

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How do you run an xUnit v3 test project?

<details><summary>Answer</summary>

`dotnet run`. → [Basics](basics.en.md)

</details>

## 2. 🟢 Which thread mode do controls need?

<details><summary>Answer</summary>

STA. → [Basics](basics.en.md)

</details>

## 3. 🟢 What replaces the form in a presenter test?

<details><summary>Answer</summary>

A fake implementation of the View interface. → [Basics](basics.en.md)

</details>

## 4. 🟢 Does `PerformClick` work on an unshown form?

<details><summary>Answer</summary>

No. → [Basics](basics.en.md)

</details>

## 5. 🟡 Why `Application.Run` in an async test?

<details><summary>Answer</summary>

So that `await` continuations run. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 What controls the end of loading in a test?

<details><summary>Answer</summary>

`TaskCompletionSource`. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Is `&` part of a button's accessible name?

<details><summary>Answer</summary>

No. → [Advanced](advanced.en.md)

</details>

## 8. 🔴 Where does a handler exception go under `Application.Run`?

<details><summary>Answer</summary>

`Application.ThreadException`. → [Expert](expert.en.md)

</details>

## 9. 🔴 What does `DrawToBitmap` help check?

<details><summary>Answer</summary>

The painting result. → [Expert](expert.en.md)

</details>

## 10. 🔴 Which parts of Windows require STA?

<details><summary>Answer</summary>

Clipboard, drag and drop, file dialogs. → [Expert](expert.en.md)

</details>
