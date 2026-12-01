---
title: "Transactions and locking: basics"
lang: en
track: mssql
kind: module
doc: basics
slug: 06-transactions
part: 2
tags: [mssql,transaction,isolation-level,locking,deadlock,rcsi]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Transactions and locking: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [data modeling and DDL](../03-data-modeling-ddl/basics.en.md) · **Time:** ~3 h

## Why

A transaction joins several changes into one whole: all or nothing (ACID). By default each statement is its own transaction (autocommit).

```sql
CREATE TABLE acc (id int PRIMARY KEY, bal int NOT NULL CONSTRAINT ck_bal CHECK (bal >= 0));
INSERT acc VALUES (1, 100), (2, 100);
```

## The main trap: an error does not cancel the transaction

```sql
BEGIN TRAN;
UPDATE acc SET bal = bal - 10 WHERE id = 1;
GO
UPDATE acc SET bal = bal - 500 WHERE id = 2;   -- error 547
GO
SELECT @@TRANCOUNT;                            -- 1: still open
COMMIT;                                        -- the first update is saved: 90 and 100
```

## The right pattern

`SET XACT_ABORT ON` makes a run-time error abort the batch and roll the transaction back; `TRY/CATCH` lets you handle it.

```sql
SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRAN;
    UPDATE acc SET bal = bal - 10 WHERE id = 1;
    UPDATE acc SET bal = bal - 500 WHERE id = 2;
    COMMIT;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;   -- XACT_STATE() is -1 here: only rollback is possible
    THROW;
END CATCH;
```

## Locks in brief

A modifying transaction holds an exclusive (X) lock to the end. By default (`READ COMMITTED` with locking) a reader **waits** for the writer. So keep transactions short.

## Beginner mistakes

- ❌ A transaction left open while waiting for the user or HTTP.
- ❌ `COMMIT` without error handling and without `XACT_ABORT`.
- ❌ Checking a balance in one query and debiting in another without a lock: a race. ✅ One `UPDATE ... WHERE bal >= @sum` statement and a `@@ROWCOUNT` check.

## Related materials

- [PostgreSQL: transactions](../../../postgresql/modules/06-transactions/overview.en.md)

## Sources

- [Transactions](https://learn.microsoft.com/sql/t-sql/language-elements/transactions-transact-sql?view=sql-server-ver16)
- [SET XACT_ABORT](https://learn.microsoft.com/sql/t-sql/statements/set-xact-abort-transact-sql?view=sql-server-ver16)
