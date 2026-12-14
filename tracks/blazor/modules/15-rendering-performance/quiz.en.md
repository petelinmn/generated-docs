---
title: "Quiz: rendering performance"
lang: en
track: blazor
kind: module
doc: quiz
slug: 15-rendering-performance
part: 3
tags: [blazor, performance, rendering, virtualization, should-render, diffing]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Quiz: rendering performance

🌐 [Русский](quiz.ru.md) · **English**

> 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md)

## 1. 🟢 The parent rendered. Is a child with an unchanged string parameter updated?

<details><summary>Answer</summary>

No: strings are compared by value. → [Basics](basics.en.md)

</details>

## 2. 🟢 And a child with the same `User` object?

<details><summary>Answer</summary>

Yes: the object might have changed inside. → [Basics](basics.en.md)

</details>

## 3. 🟢 How do you show 100,000 rows? A. `@foreach` B. `Virtualize` C. `StateHasChanged` in a loop

<details><summary>Answer</summary>

B. The others create a huge DOM or extra renders. → [Advanced](advanced.en.md)

</details>

## 4. 🟢 What is `RenderCount` in bUnit?

<details><summary>Answer</summary>

The number of renders of the component. → [Basics](basics.en.md)

</details>

## 5. 🟡 What do you choose as a key: an index or an `Id`?

<details><summary>Answer</summary>

`Id`: it is stable under reorders. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 `Virtualize` rendered all rows. Why?

<details><summary>Answer</summary>

The container has no limited height with scrolling. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is true? (several) A. `ShouldRender` is not called before the first render. B. Immutable records make comparison easier. C. `@key` turns rendering off.

<details><summary>Answer</summary>

A and B. `@key` controls matching, not skipping a render. → [Advanced](advanced.en.md)

</details>

## 8. 🔴 What does an `IHandleEvent` that only calls `callback.InvokeAsync` do?

<details><summary>Answer</summary>

The handler runs without the automatic `StateHasChanged`. → [Expert](expert.en.md)

</details>

## 9. 🔴 Which `SpacerElement` is needed in a table?

<details><summary>Answer</summary>

`tr`. → [Expert](expert.en.md)

</details>

## 10. 🔴 The default `OverscanCount` in .NET 11?

<details><summary>Answer</summary>

15. → [Expert](expert.en.md)

</details>
