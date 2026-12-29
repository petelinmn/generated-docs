---
title: "Quiz: Threading and async"
lang: en
track: wpf
kind: module
doc: quiz
slug: 13-threading-and-async
part: 2
tags: [wpf, dispatcher, async-await, cancellation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Quiz: Threading and async

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Where may `TextBlock.Text` be changed from?

<details><summary>Answer</summary>

Only from the thread that created the element. → [Basics](basics.en.md)

</details>

## 2. 🟢 Where does code continue after `await` in a handler?

<details><summary>Answer</summary>

On the UI thread. → [Basics](basics.en.md)

</details>

## 3. 🟢 What does `ConfigureAwait(false)` do?

<details><summary>Answer</summary>

Does not require returning to the captured context. → [Basics](basics.en.md)

</details>

## 4. 🟢 Which exception on cancellation?

<details><summary>Answer</summary>

`OperationCanceledException`. → [Basics](basics.en.md)

</details>

## 5. 🟢 What is used for a long computation?

- A) `Task.Run`
- B) `Thread.Sleep`

<details><summary>Answer</summary>

**A.** → [Basics](basics.en.md)

</details>

## 6. 🟡 A 50 ms timer, a handler sleeps 400 ms. How many ticks meanwhile?

<details><summary>Answer</summary>

Zero. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Order of `Background`, `Normal`, `Send`?

<details><summary>Answer</summary>

`Send`, `Normal`, `Background`. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why does `work.Wait()` in a handler hang?

<details><summary>Answer</summary>

The continuation waits for the busy UI thread. → [Advanced](advanced.en.md)

</details>

## 9. 🟡 Where do you create a `Progress<T>`?

<details><summary>Answer</summary>

On the UI thread. → [Basics](basics.en.md)

</details>

## 10. 🔴 What does `await` capture in WPF?

<details><summary>Answer</summary>

`DispatcherSynchronizationContext`. → [Expert](expert.en.md)

</details>

## 11. 🔴 How do you cancel the previous search on new input?

<details><summary>Key points of a good answer</summary>

- keep a `CancellationTokenSource`;
- cancel and create a new one before the request;
- ignore `OperationCanceledException`.

</details>
