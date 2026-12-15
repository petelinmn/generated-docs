---
title: "Quiz: patterns and architecture"
lang: en
track: entity-framework-core
kind: module
doc: quiz
slug: 17-patterns-and-architecture
part: 3
tags: [ef-core, repository, unit-of-work, ddd, aggregate, cqrs, dapper, specification, domain-events, code-review]
status: draft
updated: 2026-12-15
---

# Quiz: patterns and architecture

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What plays the role of the Unit of Work in EF Core?

- A) `DbSet<T>`
- B) `Migration`
- C) `DbContext`
- D) `ModelBuilder`

<details><summary>Answer</summary>

**C.** `DbContext` collects changes and writes them with one `SaveChanges`; `DbSet` is the repository.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How many transactions does one `SaveChanges` with two carts use?

- A) one
- B) two
- C) none
- D) one per repository

<details><summary>Answer</summary>

**A.** Verified: one commit for two aggregates.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Why is a repository per aggregate better justified than `IRepository<T>`?

- A) it is faster
- B) it speaks the domain language and hides `Include`
- C) EF Core requires it
- D) it replaces `DbContext`

<details><summary>Answer</summary>

**B.** A method like `OpenCartsOf` states intent; a generic repository duplicates `DbSet`.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does EF Core need to fill a private collection of an aggregate?

- A) a public setter
- B) to turn off the tracker
- C) `HasField` and the `Field` access mode
- D) the `[NotMapped]` attribute

<details><summary>Answer</summary>

**C.** The navigation is configured onto the `_lines` field.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 Who holds the invariants of an aggregate?

- A) the calling code
- B) the aggregate root itself, through its methods
- C) the database
- D) the repository

<details><summary>Answer</summary>

**B.** `AddItem` and `CheckOut` refuse invalid changes.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 How does EF Core translate a specification to SQL?

- A) the specification stores its condition as an `Expression`
- B) it runs in memory
- C) through reflection
- D) it does not

<details><summary>Answer</summary>

**A.** The `WHERE` is built from the `Expression`.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 When are domain events delivered in the example?

- A) right on `CheckOut`
- B) before `SaveChanges`
- C) after a successful commit, in `SavedChanges`
- D) when the context is closed

<details><summary>Answer</summary>

**C.** `0` events before saving, `1` after.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How many entities does the `AsNoTracking().Select(...)` projection leave in the tracker?

- A) all carts
- B) only carts
- C) lines without carts
- D) nothing: `0` entities

<details><summary>Answer</summary>

**D.** A projection into a DTO is not tracked.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 Why does `record CartSummary(int Id, ...)` not work with Dapper on SQLite?

- A) Dapper cannot handle records
- B) SQLite returns integers as `Int64`, while the constructor expects `int`
- C) `AsNoTracking` is needed
- D) a migration is needed

<details><summary>Answer</summary>

**B.** An `InvalidOperationException` is raised: a constructor with `Int64` is required.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 How do you include a raw Dapper command in an EF Core transaction?

- A) pass `transaction: tx.GetDbTransaction()`
- B) open a second connection
- C) call `SaveChanges` twice
- D) it is impossible

<details><summary>Answer</summary>

**A.** On `Rollback` both writes are undone: `(2, 1)`.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 What does `Lines => _lines` typed as `IReadOnlyList<CartLine>` give?

- A) an immutable list
- B) an exception
- C) a copy of the list
- D) a list that can be cast to `List` and modified

<details><summary>Answer</summary>

**D.** `AsReadOnly()` is needed: then `is List` is `False`.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 What happens if both fields `_foo` and `m_foo` match?

- A) `_foo` is taken
- B) `m_foo` is taken
- C) `InvalidOperationException`: `HasField` is required
- D) the field is ignored

<details><summary>Answer</summary>

**C.** EF Core does not choose for you.
→ [Expert](expert.en.md)

</details>
