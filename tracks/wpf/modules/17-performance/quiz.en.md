---
title: "Quiz: Performance"
lang: en
track: wpf
kind: module
doc: quiz
slug: 17-performance
part: 3
tags: [wpf, performance, memory-leak, virtualization, freezable]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Quiz: Performance

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 A lambda subscribed to a singleton's event captured an element. Is it collected?

<details><summary>Answer</summary>

No. → [Basics](basics.en.md)

</details>

## 2. 🟢 What does not retain a subscriber?

<details><summary>Answer</summary>

`WeakEventManager`. → [Basics](basics.en.md)

</details>

## 3. 🟢 What must be called after `AddValueChanged`?

<details><summary>Answer</summary>

`RemoveValueChanged`. → [Basics](basics.en.md)

</details>

## 4. 🟢 A binding to an object without `INotifyPropertyChanged` (not `OneTime`). What about memory?

<details><summary>Answer</summary>

The object is retained. → [Basics](basics.en.md)

</details>

## 5. 🟢 The window freezes for 3 seconds. Where do you look?

<details><summary>Answer</summary>

Work on the UI thread. → [Basics](basics.en.md)

</details>

## 6. 🟡 What does `Freeze` give?

<details><summary>Answer</summary>

Immutability, access from any thread, less overhead. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is cheaper to animate: `Width` or `RenderTransform`?

<details><summary>Answer</summary>

`RenderTransform`. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 How do you load a thumbnail economically?

<details><summary>Answer</summary>

`DecodePixelWidth`. → [Basics](basics.en.md)

</details>

## 9. 🟡 What does `Collapsed` do?

<details><summary>Answer</summary>

Removes the element from layout. → [Advanced](advanced.en.md)

</details>

## 10. 🔴 When does `BitmapCache` hurt?

<details><summary>Answer</summary>

When the content changes often. → [Expert](expert.en.md)

</details>

## 11. 🔴 How do you verify that a window is released?

<details><summary>Key points of a good answer</summary>

- a `WeakReference` to the window;
- close, let the queue drain, collect;
- check `IsAlive`; if retained, take a dump.

</details>
