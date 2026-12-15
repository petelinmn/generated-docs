---
title: "Quiz: performance"
lang: en
track: entity-framework-core
kind: module
doc: quiz
slug: 13-performance
part: 3
tags: [ef-core, performance, compiled-queries, query-cache, context-pooling, keyset-paging, no-tracking, query-plan]
status: draft
updated: 2026-12-15
---

# Quiz: performance

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `ToQueryString()` show?

- A) the query result
- B) the SQL of the query without running it
- C) the execution plan
- D) the row count

<details><summary>Answer</summary>

**B.** Including `.param set @min 10` for the variable.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How many columns does `Select(p => new { p.Name, p.Price })` read?

- A) all five
- B) two
- C) one
- D) none

<details><summary>Answer</summary>

**B.** `Name, Price` against five for the entity.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 How many tracker entries after `AsNoTracking().ToList()` of six products?

- A) 6
- B) 0
- C) 1
- D) depends on keys

<details><summary>Answer</summary>

**B.** `0`, an ordinary query gives `6`.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 How many commands in a loop with a query per order for five orders?

- A) 1
- B) 6
- C) 12
- D) 0

<details><summary>Answer</summary>

**B.** One query of orders and one for each of five (checked: `6`).
→ [Basics](basics.en.md)

</details>

## 5. 🟡 How many times is a query with three different literal constants compiled?

- A) once
- B) three times
- C) never
- D) twice

<details><summary>Answer</summary>

**B.** The constant is part of the query shape.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What happens to a variable in a query?

- A) it is inserted as a constant
- B) it becomes a parameter
- C) it is ignored
- D) it causes an error

<details><summary>Answer</summary>

**B.** So the query is compiled once.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Where do you keep an `EF.CompileQuery` delegate?

- A) in a method local variable
- B) in a `static readonly` field
- C) in the context
- D) in `Session`

<details><summary>Answer</summary>

**B.** The delegate is built once and reused.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does a compiled `SingleOrDefault` return for a missing key?

- A) an exception
- B) `null`
- C) an empty entity
- D) `0`

<details><summary>Answer</summary>

**B.** Like an ordinary `SingleOrDefault`.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 Where does the query cache live?

- A) in each context
- B) in the service provider
- C) in the database
- D) in a file

<details><summary>Answer</summary>

**B.** A second context does not compile it again: `(1, 0)`.
→ [Advanced](advanced.en.md)

</details>

## 10. 🔴 What does a repeated `CreateDbContext` from the pool return after `Dispose`?

- A) a new instance
- B) the same instance with a cleared tracker
- C) an error
- D) an instance with the old entities

<details><summary>Answer</summary>

**B.** Checked: `(True, 0)`.
→ [Expert](expert.en.md)

</details>

## 11. 🔴 Why is keyset paging faster than `Skip` on late pages?

- A) it uses the cache
- B) the `Id > last` condition uses the index and does not walk skipped rows
- C) fewer columns
- D) it is not

<details><summary>Answer</summary>

**B.** `OFFSET` makes the database walk the skipped rows.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 What does `SCAN Products` in the SQLite plan mean?

- A) an index search
- B) a full table pass
- C) cache
- D) an error

<details><summary>Answer</summary>

**B.** Against `SEARCH ... USING INDEX` with an index on `Name`.
→ [Expert](expert.en.md)

</details>
