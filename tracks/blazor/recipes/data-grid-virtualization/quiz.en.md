---
title: "Quiz: a large table"
lang: en
track: blazor
kind: recipe
doc: quiz
slug: data-grid-virtualization
part: 3
tags: [blazor, virtualization, quickgrid, server-paging, debounce, keyset-pagination]
versions: ".NET 11, Microsoft.AspNetCore.Components.QuickGrid 11.0.0"
status: draft
updated: 2026-12-14
---

# Quiz: a large table

🌐 [Русский](quiz.ru.md) · **English**

> 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md)

## 1. 🟢 What does a `Virtualize` provider receive?

<details><summary>Answer</summary>

The start index, the count and a cancellation token. → [Basics](basics.en.md)

</details>

## 2. 🟢 What must it return?

<details><summary>Answer</summary>

A portion and the total count. → [Basics](basics.en.md)

</details>

## 3. 🟢 Why were all rows requested?

<details><summary>Answer</summary>

The container has no height and scrolling. → [Basics](basics.en.md)

</details>

## 4. 🟢 What does virtualization draw? A. Everything B. The visible and a reserve C. Only the first page

<details><summary>Answer</summary>

B. → [Basics](basics.en.md)

</details>

## 5. 🟡 How do you reread the data after the search changes?

<details><summary>Answer</summary>

`grid.RefreshDataAsync()`. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why `ThenBy(p => p.Id)`?

<details><summary>Answer</summary>

A stable order for equal values. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is true? (several) A. Debounce reduces the number of requests. B. A cancellation token is not needed. C. `TimeProvider` helps test the delay.

<details><summary>Answer</summary>

A and C. → [Advanced](advanced.en.md)

</details>

## 8. 🔴 Why is scrolling to the end of a table slower in SQL?

<details><summary>Answer</summary>

A large `OFFSET`. → [Expert](expert.en.md)

</details>

## 9. 🔴 Can seek pagination replace the scrollbar?

<details><summary>Answer</summary>

No: it cannot jump to an arbitrary position. → [Expert](expert.en.md)

</details>

## 10. 🔴 What is the danger of a `Dictionary` cache in a singleton?

<details><summary>Answer</summary>

It is not thread-safe and grows without limit. → [Expert](expert.en.md)

</details>
