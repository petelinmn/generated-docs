---
title: "Transactions and locking: advanced"
lang: en
track: mssql
kind: module
doc: advanced
slug: 06-transactions
part: 2
tags: [mssql,transaction,isolation-level,locking,deadlock,rcsi]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Transactions and locking: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Isolation levels

| Level | Dirty read | Non-repeatable | Phantoms | How |
|---|---|---|---|---|
| `READ UNCOMMITTED` | yes | yes | yes | no shared locks |
| `READ COMMITTED` (default) | no | yes | yes | locks or versions |
| `REPEATABLE READ` | no | no | yes | shared locks to the end |
| `SERIALIZABLE` | no | no | no | range locks |
| `SNAPSHOT` | no | no | no | row versions |

## Versions instead of locks

`READ_COMMITTED_SNAPSHOT` (RCSI) changes how `READ COMMITTED` behaves: a reader sees the last committed version and does not wait. On a normal SQL Server installation it is off.

```sql
ALTER DATABASE lab SET READ_COMMITTED_SNAPSHOT ON WITH ROLLBACK IMMEDIATE;
```

> ⚠ `WITH ROLLBACK IMMEDIATE` kills other sessions' transactions. Do it deliberately.

Checked with two sessions: a writer changed 100 to 500 without committing.

| Reader setting | Result |
|---|---|
| locking `READ COMMITTED`, `LOCK_TIMEOUT 1000` | error 1222 |
| `READ UNCOMMITTED` | 500 (dirty read) |
| `READ COMMITTED` with RCSI | 100 |

`SNAPSHOT` (enabled with `ALLOW_SNAPSHOT_ISOLATION ON`) gives a snapshot for the whole transaction. If someone changed the row after your snapshot began, your update gets error **3960**: retry the transaction.

Row versions are stored in `tempdb` (or in the database itself with accelerated database recovery) and cost resources.

## Lock hints

| Hint | Meaning |
|---|---|
| `UPDLOCK` | take an update (U) lock already while reading |
| `HOLDLOCK` / `SERIALIZABLE` | hold the range to the end |
| `ROWLOCK`, `TABLOCK` | desired granularity |
| `READPAST` | skip locked rows |
| `NOLOCK` | the same as `READ UNCOMMITTED`: risk of wrong data |

"Read, then modify" uses `UPDLOCK`:

```sql
BEGIN TRAN;
SELECT bal FROM acc WITH (UPDLOCK, ROWLOCK) WHERE id = 1;   -- KEY U, PAGE IU, OBJECT IX
UPDATE acc SET bal = bal - 10 WHERE id = 1;
COMMIT;
```

## Deadlock

Two transactions wait for each other. The server detects it, picks a victim and returns error **1205** to it. By default the victim is the one cheapest to roll back; `SET DEADLOCK_PRIORITY` (`LOW`, `NORMAL`, `HIGH` or -10 to 10) influences it.

Avoid it with the same access order, short transactions and suitable indexes. The application must **retry** the transaction after 1205.

## Best practices

- Consider RCSI for OLTP applications after checking the version store load.
- Set `LOCK_TIMEOUT` or a command timeout.

## Sources

- [Transaction locking and row versioning guide](https://learn.microsoft.com/sql/relational-databases/sql-server-transaction-locking-and-row-versioning-guide?view=sql-server-ver16)
- [Deadlocks guide](https://learn.microsoft.com/sql/relational-databases/sql-server-deadlocks-guide?view=sql-server-ver16)
- [Table hints](https://learn.microsoft.com/sql/t-sql/queries/hints-transact-sql-table?view=sql-server-ver16)

## Related materials

- [A job queue in a table](../../recipes/job-queue/overview.en.md)
