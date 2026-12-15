---
title: "Quiz: change tracking"
lang: en
track: entity-framework-core
kind: module
doc: quiz
slug: 08-change-tracking
part: 2
tags: [ef-core, change-tracking, detectchanges, asnotracking, identity-resolution]
status: draft
updated: 2026-12-15
---

# Quiz: change tracking

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How many entries are in the tracker after `context.Products.AsNoTracking().ToList()`?

- A) as many as products
- B) 0
- C) 1
- D) depends on `Include`

<details><summary>Answer</summary>

**B.** Without the tracker there are no entries (checked: `0`, and `6` with it).
→ [Basics](basics.en.md)

</details>

## 2. 🟢 The same `Robot` twice in one context: `ReferenceEquals`?

- A) `true`
- B) `false`
- C) depends on the provider
- D) an exception

<details><summary>Answer</summary>

**A.** Identity: one row is one object per context.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 How many commands do two consecutive `Find(1)` calls send?

- A) 0
- B) 1
- C) 2
- D) 3

<details><summary>Answer</summary>

**B.** The second call takes the object from the tracker.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does `SaveChanges()` return after changing an entity from `AsNoTracking`?

- A) 1
- B) 0
- C) an exception
- D) the number of properties

<details><summary>Answer</summary>

**B.** The change is not tracked (checked: `0`).
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does `SetValues(dto)` give for the `UPDATE`?

- A) all columns
- B) only the differing ones
- C) only the key
- D) nothing

<details><summary>Answer</summary>

**B.** Checked: the price changed — one column in `SET`.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does `Reload()` do?

- A) saves changes
- B) re-reads the row and discards edits
- C) clears the tracker
- D) closes the context

<details><summary>Answer</summary>

**B.** Checked: `(99, 25, Unchanged)`.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How many customer instances does `AsNoTracking().Include(o => o.Customer)` give for 5 orders of three customers?

- A) 3
- B) 5
- C) 1
- D) 0

<details><summary>Answer</summary>

**B.** One per order; `...WithIdentityResolution` gives 3.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Which event arrives when an entity is loaded by a query?

- A) `StateChanged`
- B) `Tracked`
- C) both
- D) none

<details><summary>Answer</summary>

**B.** `Tracked`; `StateChanged` only on later transitions.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What state will `Entry(e).State` show after an edit if `AutoDetectChangesEnabled = false`?

- A) `Modified`
- B) `Unchanged` until `DetectChanges()`
- C) `Detached`
- D) an exception

<details><summary>Answer</summary>

**B.** Checked: `(Unchanged, Modified)` after an explicit call.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What is dangerous about a long-lived context?

- A) nothing
- B) the tracker grows and holds stale objects
- C) it closes itself
- D) queries run slower on the server

<details><summary>Answer</summary>

**B.** All loaded entities stay in memory; use short contexts or `Clear()`.
→ [Expert](expert.en.md)

</details>
