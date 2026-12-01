---
title: "Exercises: transactions"
lang: en
track: mssql
kind: module
doc: exercises
slug: 06-transactions
part: 2
tags: [mssql,transaction,isolation-level,locking,deadlock,rcsi]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Exercises: transactions

🌐 [Русский](exercises.ru.md) · **English**

> The `acc` table from [basics](basics.en.md).

## 1. 🟢 A money transfer

**Task:** move 30 from account 1 to account 2 so that an error changes nothing.

<details><summary>Hint</summary>

`XACT_ABORT` and a transaction.

</details>

<details><summary>Solution</summary>

```sql
SET XACT_ABORT ON;
BEGIN TRAN;
UPDATE acc SET bal = bal - 30 WHERE id = 1;
UPDATE acc SET bal = bal + 30 WHERE id = 2;
COMMIT;
SELECT id, bal FROM acc ORDER BY id;
```

</details>

## 2. 🟡 A race-free debit

**Task:** debit only when there is enough money, in one statement.

<details><summary>Hint</summary>

A condition in `WHERE` and `@@ROWCOUNT`.

</details>

<details><summary>Solution</summary>

```sql
DECLARE @sum int = 1000;
UPDATE acc SET bal = bal - @sum WHERE id = 1 AND bal >= @sum;
SELECT @@ROWCOUNT AS debited;
```

</details>

## 3. 🟡 A savepoint

**Task:** inside a transaction undo only the second change.

<details><summary>Hint</summary>

`SAVE TRAN`.

</details>

<details><summary>Solution</summary>

```sql
BEGIN TRAN;
UPDATE acc SET bal = bal - 1 WHERE id = 1;
SAVE TRAN before_second;
UPDATE acc SET bal = bal - 1 WHERE id = 2;
ROLLBACK TRAN before_second;
COMMIT;
SELECT id, bal FROM acc ORDER BY id;
```

</details>

## 4. 🔴 Lock order

**Task:** write a transfer between any two accounts that is not prone to deadlock.

<details><summary>Hint</summary>

Lock the rows in `id` order first.

</details>

<details><summary>Solution</summary>

```sql
DECLARE @from int = 2, @to int = 1, @sum int = 5;
SET XACT_ABORT ON;
BEGIN TRAN;
DECLARE @locked int =
    (SELECT COUNT(*) FROM acc WITH (UPDLOCK, ROWLOCK) WHERE id IN (@from, @to));
UPDATE acc SET bal = bal + CASE id WHEN @from THEN -@sum ELSE @sum END
WHERE id IN (@from, @to);
COMMIT;
SELECT id, bal FROM acc ORDER BY id;
```

Both rows are taken by one statement in key order. This lowers the risk, but a retry after error 1205 is still needed.

</details>
