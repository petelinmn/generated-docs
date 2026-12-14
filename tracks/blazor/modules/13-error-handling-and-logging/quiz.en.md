---
title: "Quiz: error handling and logging"
lang: en
track: blazor
kind: module
doc: quiz
slug: 13-error-handling-and-logging
part: 2
tags: [blazor, error-boundary, error-handling, logging, circuit, observability]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Quiz: error handling and logging

🌐 [Русский](quiz.ru.md) · **English**

> 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md)

## 1. 🟢 What does the user see after an unhandled exception in a button with Interactive Server?

A. The page reloads itself. B. An error bar, other buttons do not respond. C. Nothing changes.

<details><summary>Answer</summary>

B. The circuit is terminated, and the page does not reload by itself. → [Basics](basics.en.md)

</details>

## 2. 🟢 What does `Recover()` do?

<details><summary>Answer</summary>

It clears the boundary's error and shows `ChildContent` again. → [Basics](basics.en.md)

</details>

## 3. 🟢 What is the right way to log an exception?

A. `LogError("Failed " + ex.Message)` B. `LogError(ex, "Failed for {Id}", id)` C. `LogError($"Failed {ex}")`

<details><summary>Answer</summary>

B: the stack trace and structured values are kept. → [Basics](basics.en.md)

</details>

## 4. 🟢 What is `blazor-error-ui`?

<details><summary>Answer</summary>

A notice about an unhandled error, not its handling. → [Basics](basics.en.md)

</details>

## 5. 🟡 Find the mistake: a boundary and a button with `@onclick="Fail"` are written in one component, and `Fail` throws.

<details><summary>Answer</summary>

The handler belongs to the component itself, so the boundary does not catch it. Move the button into a child component. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 A timer calls a method that throws. What must you do?

<details><summary>Answer</summary>

Catch it and pass it to `DispatchExceptionAsync`. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 A boundary in the layout still shows the error after moving to another page. Why?

<details><summary>Answer</summary>

It is the same instance; call `Recover()` in `OnParametersSet`. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is true? (several) A. An exception from `[JSInvokable]` terminates the circuit. B. `async void` bypasses Blazor's handling. C. Static SSR errors are handled by `UseExceptionHandler`.

<details><summary>Answer</summary>

B and C. For `[JSInvokable]` JavaScript gets a rejected Promise. → [Advanced](advanced.en.md)

</details>

## 9. 🔴 What does the browser get in Development if `DetailedErrors` is not set?

<details><summary>Answer</summary>

The general text without type and stack trace. → [Expert](expert.en.md)

</details>

## 10. 🔴 Where can you see the number of open circuits?

<details><summary>Answer</summary>

The `aspnetcore.components.circuit.active` metric of the `Microsoft.AspNetCore.Components.Server.Circuits` meter. → [Expert](expert.en.md)

</details>
