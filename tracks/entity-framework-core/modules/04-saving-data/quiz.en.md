---
title: "Quiz: saving data"
lang: en
track: entity-framework-core
kind: module
doc: quiz
slug: 04-saving-data
part: 1
tags: [ef-core, savechanges, change-tracking]
status: draft
updated: 2026-12-15
---

# Quiz: saving data

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 When does data reach the database?

```csharp
context.Products.Add(new Product { Name = "Kite", Price = 9m, CategoryId = 2 });   // 1
context.Products.Remove(old);                                                      // 2
context.SaveChanges();                                                             // 3
```

- A) on line 1
- B) on line 2
- C) on line 3
- D) on every line

<details><summary>Answer</summary>

**C.** `Add` and `Remove` only change entity states in the tracker; commands go out in `SaveChanges`.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does `SaveChanges()` return if nothing changed?

- A) `-1`
- B) `0`, and no commands are sent
- C) `1`
- D) an exception

<details><summary>Answer</summary>

**B.** The method returns the number of affected rows. Without changes it is `0` and there are no commands (checked: `(0, 0)`).
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What state does a freshly created object have after `Add`?

- A) `Detached`
- B) `Unchanged`
- C) `Added`
- D) `Modified`

<details><summary>Answer</summary>

**C.** After `Add` — `Added`; after a successful `SaveChanges` — `Unchanged`. `Detached` is before `Add`.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 How do you delete a row without reading it from the database?

- A) you cannot, `Find` is needed first
- B) `Remove` on a stub object with the key
- C) `Update` with an empty object
- D) `Attach` and `SaveChanges`

<details><summary>Answer</summary>

**B.** `Remove(new Product { Id = 6 })` marks `Deleted`, and one `DELETE` goes out without a `SELECT` (checked: `(1, 1)`). `ExecuteDelete` also works. D deletes nothing.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Which columns go into the `UPDATE` after `Update(obj)` on a disconnected object?

- A) only the changed ones
- B) only the key
- C) all columns except the key
- D) none: `Update` does not change the database

<details><summary>Answer</summary>

**C.** `Update` marks the whole object `Modified`: `SET "CategoryId", "Name", "Price", "Stock" WHERE "Id"`. Only changed ones come from `Attach` + `IsModified`.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does `Update` do with an object whose `Id = 0`?

- A) an error
- B) `Modified`
- C) `Added`
- D) `Deleted`

<details><summary>Answer</summary>

**C.** `Update` looks at the key: set — `Modified`, not set — `Added` (checked: `(Modified, Added)`).
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is true about `ExecuteUpdate`? (several answers)

- A) it runs immediately, without `SaveChanges`
- B) it updates objects already loaded in the tracker
- C) it sends one command for the whole condition
- D) it returns the number of changed rows

<details><summary>Answer</summary>

**A, C, D.** The tracker is not updated (B is wrong): the object keeps `25` while the database has `100` until `Reload` is called.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 The second of two new records violates a foreign key. What is in the database after `SaveChanges`?

- A) the first record is saved
- B) both records are saved
- C) nothing is saved, `DbUpdateException` is thrown
- D) the second is saved with `NULL`

<details><summary>Answer</summary>

**C.** `SaveChanges` is atomic: everything rolls back (checked: 6 products, the entities stayed `Added`).
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What does `Entry(product).State` show right after `product.Price = 27m` without `SaveChanges`?

- A) `Unchanged`
- B) `Modified`
- C) `Detached`
- D) depends on the provider

<details><summary>Answer</summary>

**B.** `Entry` runs `DetectChanges` itself (checked). `Unchanged` stays only with `AutoDetectChangesEnabled = false`.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why do ten inserts on SQLite give ten commands, but fewer on SQL Server?

- A) SQLite does not support transactions
- B) the SQLite provider does not batch commands, while SQL Server does
- C) EF Core batches only `UPDATE`
- D) on SQL Server inserts are deferred

<details><summary>Answer</summary>

**B.** Batching is a provider property (checked: 10 commands on SQLite). Conclusions about the number of queries on SQLite do not carry over to SQL Server.
→ [Expert](expert.en.md)

</details>
