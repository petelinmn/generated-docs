---
title: "Quiz: SqlClient"
lang: en
track: mssql
kind: library
doc: quiz
slug: sqlclient
part: 2
tags: [mssql,ado-net,sqlclient,connection-pool,parameters]
versions: "Microsoft.Data.SqlClient 8.0.0, .NET 11"
status: draft
updated: 2026-12-01
---

# Quiz: SqlClient

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 The method for one value?

<details><summary>Answer</summary>

`ExecuteScalarAsync`. → [Basics](basics.en.md)

</details>

## 2. 🟢 How do you pass a value into a query?

<details><summary>Answer</summary>

As a parameter. → [Basics](basics.en.md)

</details>

## 3. 🟢 What does `TrustServerCertificate=True` turn off?

<details><summary>Answer</summary>

Server certificate validation. → [Basics](basics.en.md)

</details>

## 4. 🟡 Default `Max Pool Size`?

<details><summary>Answer</summary>

100. → [Advanced](advanced.en.md)

</details>

## 5. 🟡 Find the bug: a command created without `tx` inside a transaction.

<details><summary>Answer</summary>

`InvalidOperationException`. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 `Number` on a command timeout?

<details><summary>Answer</summary>

-2. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What loads many rows?

<details><summary>Answer</summary>

`SqlBulkCopy`. → [Advanced](advanced.en.md)

</details>

## 8. 🔴 The risk of `AddWithValue` with strings?

<details><summary>Answer</summary>

`nvarchar` versus `varchar` and differing plans. → [Expert](expert.en.md)

</details>

## 9. 🔴 What may be retried?

<details><summary>Answer</summary>

Idempotent operations. → [Expert](expert.en.md)

</details>

## 10. 🔴 Open question: under load "timeout expired" while getting a pooled connection.

<details><summary>Key points of a good answer</summary>

Unclosed connections, slow queries and blocking, pool size: find the cause rather than only enlarging the pool.

→ [Expert](expert.en.md)

</details>
