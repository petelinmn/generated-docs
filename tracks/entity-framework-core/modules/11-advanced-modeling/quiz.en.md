---
title: "Quiz: advanced modeling"
lang: en
track: entity-framework-core
kind: module
doc: quiz
slug: 11-advanced-modeling
part: 2
tags: [ef-core, owned-types, inheritance, tph, tpt, tpc, value-conversion, json-columns, query-filters]
status: draft
updated: 2026-12-15
---

# Quiz: advanced modeling

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What are the columns of the owned `Home` called in the `Clients` table?

- A) `Street`, `City`
- B) `Home_Street`, `Home_City`
- C) `HomeStreet`, `HomeCity`
- D) a separate table

<details><summary>Answer</summary>

**B.** The prefix is the navigation name (checked).
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Is `Include` needed for an owned type?

- A) yes
- B) no, it is loaded with the owner
- C) only in TPH
- D) only for collections

<details><summary>Answer</summary>

**B.** `Home.City == "London"` without `Include`.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What is in the `Tier` column with `HasConversion<string>()` and the value `Tier.Gold`?

- A) `1`
- B) `"Gold"`
- C) `"gold"`
- D) `NULL`

<details><summary>Answer</summary>

**B.** Checked with raw SQL.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Does a shadow property have a member in the CLR class?

- A) yes
- B) no
- C) only in a `record`
- D) only `internal`

<details><summary>Answer</summary>

**B.** Access is through `EF.Property` and `Entry`.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What is the default inheritance strategy?

- A) TPT
- B) TPC
- C) TPH
- D) none, it must be specified

<details><summary>Answer</summary>

**C.** TPH: one table and a `Discriminator`.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 How many tables does a hierarchy of `Payment` and two descendants have under TPC?

- A) 1
- B) 2
- C) 3
- D) 4

<details><summary>Answer</summary>

**B.** Only the concrete types (checked: `CardPayment`, `CashPayment`).
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why is TPT more expensive than TPH when fetching a descendant?

- A) a wider row
- B) it needs a table join
- C) no indexes
- D) it uses `UNION`

<details><summary>Answer</summary>

**B.** `LEFT JOIN "CardPayment"` (checked).
→ [Advanced](advanced.en.md)

</details>

## 8. 🔴 What does an unnamed `IgnoreQueryFilters()` do with several filters?

- A) turns off one
- B) turns off all
- C) nothing
- D) an exception

<details><summary>Answer</summary>

**B.** That is why you should use filter names.
→ [Expert](expert.en.md)

</details>

## 9. 🔴 Does a global filter apply to `ExecuteUpdate`?

- A) no
- B) yes
- C) only on `ExecuteDelete`
- D) depends on the provider

<details><summary>Answer</summary>

**B.** Checked: only the visible row was updated.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why does soft delete need attention to unique indexes?

- A) a filter turns indexes off
- B) the index sees hidden rows
- C) indexes do not support `bool`
- D) it is not needed

<details><summary>Answer</summary>

**B.** You need a filtered index or a composite key.
→ [Expert](expert.en.md)

</details>
