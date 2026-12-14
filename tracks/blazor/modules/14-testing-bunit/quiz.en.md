---
title: "Quiz: testing Blazor"
lang: en
track: blazor
kind: module
doc: quiz
slug: 14-testing-bunit
part: 2
tags: [blazor, testing, bunit, xunit, playwright, test-doubles]
versions: ".NET 11, bUnit 2.15.2, xUnit v3 4.0.4"
status: draft
updated: 2026-12-14
---

# Quiz: testing Blazor

🌐 [Русский](quiz.ru.md) · **English**

> 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md)

## 1. 🟢 What is `cut`?

<details><summary>Answer</summary>

The rendered component under test. → [Basics](basics.en.md)

</details>

## 2. 🟢 What does `Find` take?

<details><summary>Answer</summary>

A CSS selector. → [Basics](basics.en.md)

</details>

## 3. 🟢 Is the state kept after `cut.Render(p => …)`?

<details><summary>Answer</summary>

Yes: these are new parameters for the same instance. → [Basics](basics.en.md)

</details>

## 4. 🟢 What does `MarkupMatches` ignore? A. Whitespace and attribute order B. Text C. Tag names

<details><summary>Answer</summary>

A: the comparison is semantic, while text and tags matter. → [Basics](basics.en.md)

</details>

## 5. 🟡 Find the mistake: `Assert.Equal("Copied", …)` right after a click with an asynchronous handler.

<details><summary>Answer</summary>

The result may not be rendered yet; use `WaitForAssertion`. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 What happens on an unplanned JavaScript call in the default mode?

<details><summary>Answer</summary>

`JSRuntimeUnhandledInvocationException`. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is true? (several) A. `AddStub<T>` keeps the parameters. B. Services can be added after `Render`. C. `AddAuthorization` lets you set roles.

<details><summary>Answer</summary>

A and C. After the first render the container is fixed. → [Advanced](advanced.en.md)

</details>

## 8. 🔴 What does `Click()` do on a button with the `disabled` attribute?

<details><summary>Answer</summary>

It calls the handler. → [Expert](expert.en.md)

</details>

## 9. 🔴 Do elements from `FindAll` update?

<details><summary>Answer</summary>

No, they are a snapshot. → [Expert](expert.en.md)

</details>

## 10. 🔴 Why `UseKestrel` in an end-to-end test?

<details><summary>Answer</summary>

The browser needs a real port, while the test server works in memory by default. → [Expert](expert.en.md)

</details>
