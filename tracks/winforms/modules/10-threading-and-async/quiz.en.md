---
title: "Quiz: Threading and async"
lang: en
track: winforms
kind: module
doc: quiz
slug: 10-threading-and-async
part: 2
tags: [winforms, threading, async-await, invokeasync, progress, cancellation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Quiz: Threading and async

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which thread changes controls?

<details><summary>Answer</summary>

The UI thread that created them. → [Basics](basics.en.md)

</details>

## 2. 🟢 Where does the body of `Task.Run` run?

<details><summary>Answer</summary>

On a pool thread. → [Basics](basics.en.md)

</details>

## 3. 🟢 Where does a handler resume after `await`?

<details><summary>Answer</summary>

On the UI thread. → [Basics](basics.en.md)

</details>

## 4. 🟢 Which awaitable method updates a control from the background?

<details><summary>Answer</summary>

`InvokeAsync`. → [Basics](basics.en.md)

</details>

## 5. 🟢 Does asynchronous file reading need `Task.Run`?

<details><summary>Answer</summary>

No. → [Basics](basics.en.md)

</details>

## 6. 🟡 Find the bug: `var x = LoadAsync().Result;` in a handler.

<details><summary>Answer</summary>

A deadlock. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Where must `Progress<T>` be created?

<details><summary>Answer</summary>

On the UI thread. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 Does `Cancel()` stop work that never checks the token?

<details><summary>Answer</summary>

No. → [Advanced](advanced.en.md)

</details>

## 9. 🔴 Which synchronization context does the UI thread have?

<details><summary>Answer</summary>

`WindowsFormsSynchronizationContext`. → [Expert](expert.en.md)

</details>

## 10. 🔴 What does `InvokeRequired` return without a handle?

<details><summary>Answer</summary>

`False`. → [Expert](expert.en.md)

</details>
