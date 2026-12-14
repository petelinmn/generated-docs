---
title: "Quiz: QuickGrid"
lang: en
track: blazor
kind: library
doc: quiz
slug: quickgrid
part: 2
tags: [blazor, quickgrid, data-grid, pagination, sorting, virtualization]
versions: ".NET 11, Microsoft.AspNetCore.Components.QuickGrid 11.0.0"
status: draft
updated: 2026-12-14
---

# Quiz: QuickGrid

🌐 [Русский](quiz.ru.md) · **English**

> 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md)

## 1. 🟢 Which type does `Items` expect?

<details><summary>Answer</summary>

`IQueryable<T>`. → [Basics](basics.en.md)

</details>

## 2. 🟢 How do you turn on sorting of a column?

<details><summary>Answer</summary>

`Sortable="true"`. → [Basics](basics.en.md)

</details>

## 3. 🟢 What does `PaginationState` hold? A. Page number and size B. The data C. The columns

<details><summary>Answer</summary>

A. → [Basics](basics.en.md)

</details>

## 4. 🟢 Is there cell editing?

<details><summary>Answer</summary>

No. → [Basics](basics.en.md)

</details>

## 5. 🟡 What does `ItemsProvider` receive?

<details><summary>Answer</summary>

The start index, the count, the sorting and a cancellation token. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 How do you sort a template column by two fields?

<details><summary>Answer</summary>

`GridSort<T>.ByAscending(…).ThenAscending(…)` in `SortBy`. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is true? (several) A. A filter changes the `Items` query. B. `ColumnOptions` are always visible. C. The cancellation token should be passed on.

<details><summary>Answer</summary>

A and C. The panel opens with a button. → [Advanced](advanced.en.md)

</details>

## 8. 🔴 Where is the page number kept in .NET 11 by default?

<details><summary>Answer</summary>

In a URL parameter. → [Expert](expert.en.md)

</details>

## 9. 🔴 Why did a test count 10 rows instead of 7?

<details><summary>Answer</summary>

The table pads the page with empty rows. → [Expert](expert.en.md)

</details>

## 10. 🔴 What do two tables on a page need?

<details><summary>Answer</summary>

Different `QueryParameterNameOptions`. → [Expert](expert.en.md)

</details>
