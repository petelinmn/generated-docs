---
title: "Quiz: DI and state"
lang: en
track: blazor
kind: module
doc: quiz
slug: 09-dependency-injection-and-state
part: 2
tags: [blazor, dependency-injection, state-management, persistent-state, prerendering]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Quiz: DI and state

🌐 [Русский](quiz.ru.md) · **English**

> 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md)

## 1. 🟢 How do you get a service in markup?

<details><summary>Answer</summary>

`@inject Type Name`. → [Basics](basics.en.md)

</details>

## 2. 🟢 What does `Scoped` mean in Interactive Server?

<details><summary>Answer</summary>

One instance per circuit. → [Basics](basics.en.md)

</details>

## 3. 🟢 A cart in a singleton. What is wrong?

<details><summary>Answer</summary>

It is shared by all users. → [Basics](basics.en.md)

</details>

## 4. 🟢 Why a `Changed` event?

<details><summary>Answer</summary>

So that other components re-render. → [Basics](basics.en.md)

</details>

## 5. 🟡 Data on a page flickers and is requested twice. What do you do?

<details><summary>Answer</summary>

`[PersistentState]`. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Two components with `@inherits OwningComponentBase<DbSession>`. How many instances?

<details><summary>Answer</summary>

Two. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 May you persist a token with `[PersistentState]`?

<details><summary>Answer</summary>

Better not: the value goes into the HTML. → [Advanced](advanced.en.md)

</details>

## 8. 🔴 Why does reading `localStorage` in `OnInitializedAsync` fail?

<details><summary>Answer</summary>

There is no JS during prerendering. → [Expert](expert.en.md)

</details>

## 9. 🔴 How do you inject an implementation by key?

<details><summary>Answer</summary>

`[Inject(Key = "casual")]`. → [Expert](expert.en.md)

</details>

## 10. 🔴 Open question: users sometimes see other people's data. Where do you look?

<details><summary>Key points of a good answer</summary>

- Static fields and singleton services with state.
- A cache without a user key.

</details>
