---
title: "Quiz: a real-time dashboard"
lang: en
track: blazor
kind: recipe
doc: quiz
slug: realtime-dashboard
part: 3
tags: [blazor, real-time, background-service, channels, invoke-async, signalr]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Quiz: a real-time dashboard

🌐 [Русский](quiz.ru.md) · **English**

> 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md)

## 1. 🟢 Who produces the data in the recipe?

<details><summary>Answer</summary>

A `BackgroundService`. → [Basics](basics.en.md)

</details>

## 2. 🟢 Where is the subscription removed?

<details><summary>Answer</summary>

In `Dispose`. → [Basics](basics.en.md)

</details>

## 3. 🟢 What do you call from an event handler? A. `StateHasChanged` directly B. `InvokeAsync` C. `NavigationManager`

<details><summary>Answer</summary>

B. → [Basics](basics.en.md)

</details>

## 4. 🟢 How many producers are there with ten tabs?

<details><summary>Answer</summary>

One. → [Basics](basics.en.md)

</details>

## 5. 🟡 What does a queue of capacity 1 with `DropOldest` keep?

<details><summary>Answer</summary>

Only the newest value. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 What must `DisposeAsync` do?

<details><summary>Answer</summary>

Cancel the reading and await the task. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is true? (several) A. A loop started from `OnAfterRender` runs in the component's context. B. An unbounded queue is safer. C. The render rate should be limited.

<details><summary>Answer</summary>

A and C. → [Advanced](advanced.en.md)

</details>

## 8. 🔴 What happens by default on an exception in `ExecuteAsync`?

<details><summary>Answer</summary>

The host stops. → [Expert](expert.en.md)

</details>

## 9. 🔴 Find the error: `<rect width="@percent" />` with the `ru-RU` culture and a fractional `percent`.

<details><summary>Answer</summary>

The fraction is separated by a comma; the invariant culture is needed. → [Expert](expert.en.md)

</details>

## 10. 🔴 What is needed for two instances?

<details><summary>Answer</summary>

A shared data source and clients that stick to instances. → [Expert](expert.en.md)

</details>
