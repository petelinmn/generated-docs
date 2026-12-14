---
title: "Quiz: bUnit"
lang: en
track: blazor
kind: library
doc: quiz
slug: bunit
part: 2
tags: [blazor, bunit, testing, test-doubles, semantic-comparison]
versions: ".NET 11, bUnit 2.15.2, xUnit v3 4.0.4"
status: draft
updated: 2026-12-14
---

# Quiz: bUnit

🌐 [Русский](quiz.ru.md) · **English**

> 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md)

## 1. 🟢 How do you pass a cascading value in a C# test?

<details><summary>Answer</summary>

`AddCascadingValue`. → [Basics](basics.en.md)

</details>

## 2. 🟢 Which SDK do `.razor` tests need?

<details><summary>Answer</summary>

`Microsoft.NET.Sdk.Razor`. → [Basics](basics.en.md)

</details>

## 3. 🟢 What do you pass for `RenderFragment<T>`?

<details><summary>Answer</summary>

A function of `T` that returns markup. → [Basics](basics.en.md)

</details>

## 4. 🟢 What is better for markup? A. `Assert.Equal` of strings B. `MarkupMatches` C. `Contains`

<details><summary>Answer</summary>

B: comparison by meaning. → [Basics](basics.en.md)

</details>

## 5. 🟡 How do you check which HTTP request a component sent?

<details><summary>Answer</summary>

Record the requests in your own `HttpMessageHandler`. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does `TriggerOnPersisting` do?

<details><summary>Answer</summary>

It imitates the end of prerendering: calls the state saving. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is true? (several) A. Shared setup is convenient as a base class. B. One context for all tests is faster and more correct. C. JavaScript calls are recorded.

<details><summary>Answer</summary>

A and C. → [Advanced](advanced.en.md)

</details>

## 8. 🔴 What does `diff:ignoreChildren` do?

<details><summary>Answer</summary>

Does not compare the content of the element. → [Expert](expert.en.md)

</details>

## 9. 🔴 `cut.Instance` throws after `DisposeComponentsAsync`. What do you do?

<details><summary>Answer</summary>

Take the instance beforehand. → [Expert](expert.en.md)

</details>

## 10. 🔴 What replaced `TestContext` of old examples in bUnit 2?

<details><summary>Answer</summary>

`BunitContext`. → [Expert](expert.en.md)

</details>
