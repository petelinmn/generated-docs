---
title: "Quiz: Testing"
lang: en
track: wpf
kind: module
doc: quiz
slug: 18-testing
part: 3
tags: [wpf, unit-testing, xunit, sta, ui-automation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Quiz: Testing

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is tested first?

<details><summary>Answer</summary>

View model. → [Basics](basics.en.md)

</details>

## 2. 🟢 On which thread are WPF elements created?

<details><summary>Answer</summary>

STA. → [Basics](basics.en.md)

</details>

## 3. 🟢 Is a window needed to check a `UserControl`'s bindings?

<details><summary>Answer</summary>

No. → [Basics](basics.en.md)

</details>

## 4. 🟢 How does a test project get an element by `x:Name`?

<details><summary>Answer</summary>

`FindName`. → [Basics](basics.en.md)

</details>

## 5. 🟢 How do you let the queue run?

<details><summary>Answer</summary>

`Dispatcher.Invoke` with a low priority. → [Basics](basics.en.md)

</details>

## 6. 🟡 What does a `DataBindingSource` listener catch?

<details><summary>Answer</summary>

Binding error messages. → [Basics](basics.en.md)

</details>

## 7. 🟡 How do you check width after layout without a window?

<details><summary>Answer</summary>

`Measure`, `Arrange`, `ActualWidth`. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why should a view model not call `MessageBox`?

<details><summary>Answer</summary>

A test would hang on a modal window. → [Advanced](advanced.en.md)

</details>

## 9. 🟡 By which property does a UI test find an element?

<details><summary>Answer</summary>

`AutomationId`. → [Advanced](advanced.en.md)

</details>

## 10. 🔴 How many `Application` objects per process?

<details><summary>Answer</summary>

One. → [Expert](expert.en.md)

</details>

## 11. 🔴 How do you run an async body in STA?

<details><summary>Key points of a good answer</summary>

- install a `DispatcherSynchronizationContext`;
- run `Dispatcher.Run`;
- call `InvokeShutdown` when the task completes.

</details>
