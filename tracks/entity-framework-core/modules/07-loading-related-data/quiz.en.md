---
title: "Quiz: loading related data"
lang: en
track: entity-framework-core
kind: module
doc: quiz
slug: 07-loading-related-data
part: 2
tags: [ef-core, include, lazy-loading, explicit-loading, split-query, n-plus-one]
status: draft
updated: 2026-12-15
---

# Quiz: loading related data

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Will `customer.Orders` fill without `Include`?

- A) yes, on first access
- B) no, it is empty
- C) yes, but only for required relationships
- D) depends on the provider

<details><summary>Answer</summary>

**B.** EF Core makes no hidden queries; without loading the collection is empty.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How many commands does `Include(c => c.Orders).ThenInclude(o => o.Lines)` send in single mode?

- A) one
- B) two
- C) three
- D) one per row

<details><summary>Answer</summary>

**A.** One query with `JOIN` (checked: `(3, 1)`).
→ [Basics](basics.en.md)

</details>

## 3. 🟢 How can you tell whether a navigation is loaded without touching it?

- A) `Count == 0`
- B) `Entry(e).Collection(...).IsLoaded`
- C) `context.IsLoaded(e)`
- D) no way

<details><summary>Answer</summary>

**B.** `false` before `Load()`, `true` after.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does `Include` do after a `Select` into a projection?

- A) loads relationships
- B) throws
- C) is ignored
- D) turns the query into a split one

<details><summary>Answer</summary>

**C.** The projection defines the result shape.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 How many commands does a loop over three customers with an orders query on each send?

- A) 1
- B) 3
- C) 4
- D) 6

<details><summary>Answer</summary>

**C.** `1 + N` = 4 (the N+1 problem, checked).
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 How do you count all customers' orders in one command?

- A) `foreach` with `Count`
- B) a projection `Select(c => c.Orders.Count)`
- C) `Include` and `Count()` in memory per customer
- D) impossible

<details><summary>Answer</summary>

**B.** The database does the aggregate: `[2, 2, 1]` in one command.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How many commands does `AsSplitQuery` with `Orders` and `Lines` give?

- A) 1
- B) 2
- C) 3
- D) 5

<details><summary>Answer</summary>

**C.** One for customers and one per collection (checked: 3).
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does lazy loading via proxies need? (several)

- A) the `Proxies` package and `UseLazyLoadingProxies()`
- B) `virtual` navigations
- C) `sealed` classes
- D) `AsNoTracking()`

<details><summary>Answer</summary>

**A, B.** Sealed classes cannot be proxied.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What is the weakness of `AsSplitQuery`?

- A) slower on `LEFT JOIN`
- B) no single data snapshot between commands
- C) does not work with `Include`
- D) turns off the tracker

<details><summary>Answer</summary>

**B.** Data may change between commands.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What does the loop `Select(d => d.Emps.Count)` return without proxies?

- A) correct sizes
- B) zeros, no queries
- C) an exception
- D) `null`

<details><summary>Answer</summary>

**B.** Checked: `[0]` and one command.
→ [Expert](expert.en.md)

</details>
