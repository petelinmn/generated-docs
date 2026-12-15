---
title: "Quiz: internals"
lang: en
track: entity-framework-core
kind: module
doc: quiz
slug: 15-internals
part: 3
tags: [ef-core, internals, expression-trees, iqueryable, model, detect-changes, snapshot, query-pipeline]
status: draft
updated: 2026-12-15
---

# Quiz: internals

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How does `Expression<Func<T,bool>>` differ from `Func<T,bool>`?

- A) no difference
- B) it is a data tree, not callable code
- C) it is faster
- D) only for `async`

<details><summary>Answer</summary>

**B.** EF Core reads the tree and translates it to SQL.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How many entities will `AsEnumerable().Where(func)` load with six products and four matching?

- A) 4
- B) 6
- C) 0
- D) 2

<details><summary>Answer</summary>

**B.** The filter runs in memory: `(6, 4)`.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 When does a query go to the database?

- A) at `Where`
- B) on enumeration
- C) when the context is created
- D) at `OrderBy`

<details><summary>Answer</summary>

**B.** `(0, 1)`: 0 commands after building, one after `ToList()`.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 When does the "could not be translated" error show?

- A) at compile time
- B) when the query runs
- C) at application start
- D) never

<details><summary>Answer</summary>

**B.** It is an `InvalidOperationException` at run time.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 How many times is the model built for a context type?

- A) per instance
- B) once
- C) per query
- D) per transaction

<details><summary>Answer</summary>

**B.** `ReferenceEquals(a.Model, b.Model)` is `True`.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 How do you find an entity table name from code?

- A) `context.Model.FindEntityType(typeof(T))!.GetTableName()`
- B) `typeof(T).Name`
- C) `context.Tables[T]`
- D) through SQL

<details><summary>Answer</summary>

**A.** For `Product` it is `Products`.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is the delete behavior of a required relationship by convention?

- A) `Restrict`
- B) `Cascade`
- C) `SetNull`
- D) `NoAction`

<details><summary>Answer</summary>

**B.** Checked: `CategoryId->Category Cascade`.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does `IInfrastructure<IServiceProvider>` give?

- A) the connection string
- B) the internal EF Core service provider
- C) the model only
- D) the transaction

<details><summary>Answer</summary>

**B.** Through it `IModel` and the SQL generator are available, for example.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What does `Entry(e).State` return after an edit with `AutoDetectChangesEnabled` off?

- A) `Modified`
- B) `Unchanged`
- C) `Detached`
- D) an exception

<details><summary>Answer</summary>

**B.** Until `DetectChanges()`; after it — `Modified`.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Where does `OriginalValues` come from?

- A) from the database on every access
- B) from the tracker snapshot
- C) from the query cache
- D) from the log

<details><summary>Answer</summary>

**B.** After `Price = 99m`: the original is `25`, the current is `99`.
→ [Expert](expert.en.md)

</details>

## 11. 🔴 What happens if you enumerate an `IQueryable` twice?

- A) one query
- B) two queries to the database
- C) the cache returns the result
- D) an error

<details><summary>Answer</summary>

**B.** Materialize once with `ToList()`.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Why can you not use instance data in `OnModelCreating`?

- A) the compiler forbids it
- B) the model is cached and shared by instances
- C) the method is static
- D) it slows things down

<details><summary>Answer</summary>

**B.** The model is built once per context type.
→ [Expert](expert.en.md)

</details>
