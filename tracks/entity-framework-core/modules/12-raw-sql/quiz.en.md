---
title: "Quiz: raw SQL"
lang: en
track: entity-framework-core
kind: module
doc: quiz
slug: 12-raw-sql
part: 2
tags: [ef-core, raw-sql, fromsql, sqlquery, executesql, sql-injection, keyless, views]
status: draft
updated: 2026-12-15
---

# Quiz: raw SQL

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What happens to `{min}` in `FromSql($"... WHERE Stock >= {min}")`?

- A) it is inserted into the SQL text
- B) it becomes the parameter `@p0`
- C) it is ignored
- D) it causes an error

<details><summary>Answer</summary>

**B.** Checked in the command text: `Stock >= @p0`.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does the injection `x' OR '1'='1` return through `FromSqlRaw` with concatenation?

- A) 0 rows
- B) all rows
- C) an exception
- D) one row

<details><summary>Answer</summary>

**B.** Checked: `6` instead of `0` with a parameter.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Can you add `Where` and `OrderBy` to the result of `FromSql`?

- A) no
- B) yes, the raw SQL becomes a subquery
- C) only `Where`
- D) only in memory

<details><summary>Answer</summary>

**B.** `FROM ( SELECT * FROM Products ) AS "e" WHERE ...`.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What happens if `SELECT Id, Name FROM Products` is materialized as `Product`?

- A) the extra fields are `null`
- B) `InvalidOperationException`
- C) default values
- D) an empty list

<details><summary>Answer</summary>

**B.** All entity columns are needed.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What is the column of a scalar `SqlQuery<int>` result called?

- A) `Result`
- B) `Value`
- C) `Column1`
- D) any name

<details><summary>Answer</summary>

**B.** `SELECT Stock AS Value ...`.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does `ExecuteSql` return?

- A) a set of entities
- B) the number of affected rows
- C) `void`
- D) a command id

<details><summary>Answer</summary>

**B.** `2` for a category of two products.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How do you safely use a column name from a user request?

- A) pass it as a parameter
- B) check against a whitelist
- C) escape quotes
- D) lower-case it

<details><summary>Answer</summary>

**B.** Identifiers cannot be passed as parameters.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Will `robot.Price` in memory update after `ExecuteSql("UPDATE ...")`?

- A) yes
- B) no
- C) only after `SaveChanges`
- D) only for `AsNoTracking`

<details><summary>Answer</summary>

**B.** Checked: `25` in memory, `26` in the database.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What does `HasNoKey().ToView("CategoryStock")` do?

- A) creates a view in the database
- B) binds a keyless entity to an existing view
- C) makes the entity changeable
- D) turns migrations off

<details><summary>Answer</summary>

**B.** The view must be created by you; the entity is read-only.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why did `Price >= 30` in raw SQL on SQLite return a product for 5?

- A) a rounding error
- B) `decimal` is stored as text and compared as text
- C) the filter is ignored
- D) a test bug

<details><summary>Answer</summary>

**B.** `'5' >= '30'` is true; in LINQ `ef_compare` works.
→ [Expert](expert.en.md)

</details>
