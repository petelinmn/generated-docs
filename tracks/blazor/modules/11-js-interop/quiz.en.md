---
title: "Quiz: JavaScript interop"
lang: en
track: blazor
kind: module
doc: quiz
slug: 11-js-interop
part: 2
tags: [blazor, js-interop, javascript-modules, element-reference, disposal]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Quiz: JavaScript interop

🌐 [Русский](quiz.ru.md) · **English**

> 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md)

## 1. 🟢 Which service calls JavaScript?

<details><summary>Answer</summary>

`IJSRuntime`. → [Basics](basics.en.md)

</details>

## 2. 🟢 Where do you call a function that needs an element?

<details><summary>Answer</summary>

`OnAfterRenderAsync` or a handler. → [Basics](basics.en.md)

</details>

## 3. 🟢 At what address is a module from the `Examples` library served?

<details><summary>Answer</summary>

`./_content/Examples/…`. → [Basics](basics.en.md)

</details>

## 4. 🟡 Which attribute allows a call from JavaScript?

<details><summary>Answer</summary>

`[JSInvokable]`. → [Advanced](advanced.en.md)

</details>

## 5. 🟡 Why catch `JSDisconnectedException` in `DisposeAsync`?

<details><summary>Answer</summary>

The circuit may already be broken. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 After every opening of a panel a key press is handled one more time. Why?

<details><summary>Answer</summary>

The handler is not removed. → [Advanced](advanced.en.md)

</details>

## 7. 🔴 What happens with interop during prerendering?

<details><summary>Answer</summary>

`InvalidOperationException`. → [Expert](expert.en.md)

</details>

## 8. 🔴 Where is a synchronous call available?

<details><summary>Answer</summary>

Only in WebAssembly. → [Expert](expert.en.md)

</details>

## 9. 🔴 How do you pass a large file to .NET?

<details><summary>Answer</summary>

As a stream, not as one argument. → [Expert](expert.en.md)

</details>

## 10. 🔴 Open question: how do you plug in a third-party chart library?

<details><summary>Key points of a good answer</summary>

- A wrapper component with an empty container.
- A module with `create`, `update`, `destroy`.
- Calls after rendering and disposal.

</details>
