---
title: "Quiz: component composition"
lang: en
track: blazor
kind: module
doc: quiz
slug: 04-component-composition
part: 1
tags: [blazor, render-fragment, cascading-values, component-ref, generic-components, dynamic-component]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Quiz: component composition

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is the default name of the `RenderFragment<T>` template variable?

<details><summary>Answer</summary>

`context`; the `Context` attribute changes it. → [Basics](basics.en.md)

</details>

## 2. 🟢 What is a cascading parameter matched by?

- A) The property name
- B) The type (and `Name`, if set)
- C) The order of declaration

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 3. 🟢 What is in an `@ref` field during the parent's `OnInitialized`?

<details><summary>Answer</summary>

`null`: the child is not rendered yet. → [Basics](basics.en.md)

</details>

## 4. 🟢 What does `@typeparam TItem` declare?

<details><summary>Answer</summary>

A type parameter of the component. → [Basics](basics.en.md)

</details>

## 5. 🟡 `IsFixed="true"`, the provider changes a property of the object. What does the consumer see?

<details><summary>Answer</summary>

The old value. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 What happens with a wrong key in `Parameters` of `DynamicComponent`?

- A) The key is ignored
- B) A compile error
- C) `InvalidOperationException` during rendering

<details><summary>Answer</summary>

**C.** → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why `StateHasChanged` in `Tabs.Add`?

<details><summary>Answer</summary>

The headers are already rendered when a child registers. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does `SectionOutlet` show when the `SectionContent` is removed?

<details><summary>Answer</summary>

Nothing: there is no default content. → [Advanced](advanced.en.md)

</details>

## 9. 🔴 A static layout provides a `CascadingValue`, the page is Interactive Server. What does a consumer on the page get?

<details><summary>Answer</summary>

`null`: a cascade does not cross a render mode boundary. → [Expert](expert.en.md)

</details>

## 10. 🔴 Open question: the cart in the header does not update after a value in a root cascade changes. What do you check?

<details><summary>Key points of a good answer</summary>

- Is a `CascadingValueSource<T>` registered and not `isFixed`.
- Is `NotifyChangedAsync` called.
- Do the writer and the consumer use one instance (the DI lifetime).

</details>
