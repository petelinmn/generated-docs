---
title: "Quiz: JSON and XML"
lang: en
track: mssql
kind: module
doc: quiz
slug: 08-json-xml
part: 2
tags: [mssql,json,xml,openjson,computed-column]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Quiz: JSON and XML

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Where is JSON stored in 2022?

<details><summary>Answer</summary>

In `nvarchar`. → [Basics](basics.en.md)

</details>

## 2. 🟢 The function for a scalar?

<details><summary>Answer</summary>

`JSON_VALUE`. → [Basics](basics.en.md)

</details>

## 3. 🟢 What does `JSON_VALUE` return for an object?

<details><summary>Answer</summary>

`NULL`: it is not a scalar. → [Basics](basics.en.md)

</details>

## 4. 🟢 How do you forbid invalid JSON?

<details><summary>Answer</summary>

`CHECK (ISJSON(doc) = 1)`. → [Basics](basics.en.md)

</details>

## 5. 🟡 What does `OPENJSON` without `WITH` give?

<details><summary>Answer</summary>

Rows of `key`, `value`, `type`. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 `JSON_ARRAY(1,NULL,2)`?

<details><summary>Answer</summary>

`[1,2]`. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Find the problem: the computed column is indexed, yet `WHERE JSON_VALUE(doc,'$.customer')=N'x'` scans.

<details><summary>Answer</summary>

The expression does not match the definition (it has a `CAST`); filter by the column. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 How do you add an array element?

<details><summary>Answer</summary>

`JSON_MODIFY` with `append`. → [Advanced](advanced.en.md)

</details>

## 9. 🔴 A value longer than 4000 characters through `JSON_VALUE`?

<details><summary>Answer</summary>

`NULL` in lax mode. → [Expert](expert.en.md)

</details>

## 10. 🔴 Select the methods of the `xml` type

- [ ] A) `value`
- [ ] B) `nodes`
- [ ] C) `OPENXML_VALUE`
- [ ] D) `exist`

<details><summary>Answer</summary>

**A, B, D.** → [Expert](expert.en.md)

</details>
