---
title: "Quiz: Blazor architecture"
lang: en
track: blazor
kind: module
doc: quiz
slug: 20-architecture
part: 3
tags: [blazor, architecture, mvvm, state-management, modularity, clean-architecture]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Quiz: Blazor architecture

🌐 [Русский](quiz.ru.md) · **English**

> 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md)

## 1. 🟢 What should an order list component depend on?

<details><summary>Answer</summary>

On a contract such as `IOrderSource`. → [Basics](basics.en.md)

</details>

## 2. 🟢 Where do you keep business rules? A. In markup B. In the domain model C. In `_Imports.razor`

<details><summary>Answer</summary>

B. → [Basics](basics.en.md)

</details>

## 3. 🟢 What goes into `Shared`?

<details><summary>Answer</summary>

Contracts and DTOs needed by the server and the client. → [Basics](basics.en.md)

</details>

## 4. 🟢 How do you group files in a growing project?

<details><summary>Answer</summary>

By features. → [Basics](basics.en.md)

</details>

## 5. 🟡 Why a view model?

<details><summary>Answer</summary>

To check screen logic without a renderer. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Find the mistake: a reducer adds an item to the existing list and returns the same state.

<details><summary>Answer</summary>

The reference does not change, subscribers do not learn; create a new state. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is true? (several) A. A component unsubscribes in `Dispose`. B. `Reduce` accesses the database. C. Background actions require `InvokeAsync` in the subscriber.

<details><summary>Answer</summary>

A and C. `Reduce` is a pure function. → [Advanced](advanced.en.md)

</details>

## 8. 🔴 What is the danger of a singleton with a user's cart on the server?

<details><summary>Answer</summary>

The cart becomes shared by everyone. → [Expert](expert.en.md)

</details>

## 9. 🔴 How does a shell show a widget of an unknown type?

<details><summary>Answer</summary>

Through `DynamicComponent`. → [Expert](expert.en.md)

</details>

## 10. 🔴 How long does a scoped service live in WebAssembly?

<details><summary>Answer</summary>

As long as the application runs. → [Expert](expert.en.md)

</details>
