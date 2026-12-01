---
title: "Quiz: Dapper"
lang: en
track: mssql
kind: library
doc: quiz
slug: dapper
part: 2
tags: [dapper,micro-orm,mapping,mssql,sql]
versions: "Dapper 2.1.100, .NET 11"
status: draft
updated: 2026-12-01
---

# Quiz: Dapper

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `ExecuteAsync` return?

<details><summary>Answer</summary>

The number of affected rows. → [Basics](basics.en.md)

</details>

## 2. 🟢 The method for "zero or one"?

<details><summary>Answer</summary>

`QuerySingleOrDefaultAsync`. → [Basics](basics.en.md)

</details>

## 3. 🟢 How do you pass `id`?

<details><summary>Answer</summary>

`new { id }`. → [Basics](basics.en.md)

</details>

## 4. 🟢 Must you open the connection?

<details><summary>Answer</summary>

Not necessarily. → [Basics](basics.en.md)

</details>

## 5. 🟡 Why `QueryMultipleAsync`?

<details><summary>Answer</summary>

Several sets in one call. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does `splitOn` do?

<details><summary>Answer</summary>

Splits a row into objects. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 How do you avoid loading everything?

<details><summary>Answer</summary>

`QueryUnbufferedAsync`. → [Advanced](advanced.en.md)

</details>

## 8. 🔴 Find the problem: a string against a `varchar` column and a scan.

<details><summary>Answer</summary>

`nvarchar` is sent; use `DbString` with `IsAnsi`. → [Expert](expert.en.md)

</details>

## 9. 🔴 `ExecuteAsync` with 100 thousand objects?

<details><summary>Answer</summary>

A command each; prefer bulk. → [Expert](expert.en.md)

</details>

## 10. 🔴 Open question: when do you mix Dapper and EF Core?

<details><summary>Key points of a good answer</summary>

EF for changes, Dapper for complex reads; a shared transaction and connection; one set of migrations.

→ [Expert](expert.en.md)

</details>
