---
title: "Transactions and locking: expert"
lang: en
track: mssql
kind: module
doc: expert
slug: 06-transactions
part: 2
tags: [mssql,transaction,isolation-level,locking,deadlock,rcsi]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Transactions and locking: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

Locks are taken on resources of different granularity. Before locking a row, **intent** locks are placed on the page and table.

| Mode | Purpose |
|---|---|
| `S` | reading |
| `U` | reading with intent to modify |
| `X` | modifying |
| `IS`, `IX`, `IU` | intents on higher levels |
| `RangeS-S` etc. | key ranges under `SERIALIZABLE` |

See your own locks:

```sql
SELECT resource_type, request_mode, request_status
FROM sys.dm_tran_locks
WHERE request_session_id = @@SPID AND resource_type <> 'DATABASE';
-- after UPDATE of one row: KEY X, PAGE IX, OBJECT IX
```

## Lock escalation

If one statement takes at least 5,000 locks on a single non-partitioned table or index, the server tries to replace them with a table lock (not page locks). If that fails it retries after every 1,250 new ones. A partitioned table with `LOCK_ESCALATION = AUTO` may escalate to the partition. Consequence: do large updates in batches.

## Nested transactions

In SQL Server they are not real: an inner `COMMIT` only lowers `@@TRANCOUNT`, and an unnamed `ROLLBACK` undoes **everything**.

```sql
BEGIN TRAN; BEGIN TRAN;
SELECT @@TRANCOUNT;      -- 2
COMMIT;
SELECT @@TRANCOUNT;      -- 1: nothing is committed yet
ROLLBACK;
SELECT @@TRANCOUNT;      -- 0
```

Savepoints give a partial rollback: `SAVE TRAN s1` and `ROLLBACK TRAN s1`.

## Gotchas

- A constraint error without `XACT_ABORT` leaves the transaction open.
- `XACT_STATE() = -1` means the transaction can only be rolled back.
- `NOLOCK` can skip rows or read them twice, not only see uncommitted data.
- Under RCSI "check then write" still needs `UPDLOCK` or a constraint: a reader does not block a writer.

## Trade-offs

| Approach | Pros | Cons |
|---|---|---|
| locking | no versions needed | readers and writers get in each other's way |
| RCSI | readers do not wait | version overhead, different semantics for checks |
| optimistic control (`rowversion`) | no long locks | the application handles conflicts |

## Interview questions

**1. What is ACID?**

<details><summary>Answer</summary>

Atomicity, consistency, isolation, durability.

</details>

**2. The default isolation level?**

<details><summary>Answer</summary>

`READ COMMITTED`.

</details>

**3. RCSI versus `SNAPSHOT`?**

<details><summary>Answer</summary>

RCSI gives a snapshot per statement, `SNAPSHOT` per transaction, with update conflicts.

</details>

**4. Trick: what does an inner `COMMIT` do?**

<details><summary>Answer</summary>

Only lowers the counter.

</details>

**5. Why `XACT_ABORT`?**

<details><summary>Answer</summary>

So an error rolls the transaction back instead of leaving a partial result.

</details>

**6. What is escalation?**

<details><summary>Answer</summary>

Replacing many locks with a table or partition lock.

</details>

**7. Why a `U` lock?**

<details><summary>Answer</summary>

It stops two transactions reading with intent to modify at once and deadlocking each other.

</details>

**8. What do you do after error 1205?**

<details><summary>Answer</summary>

Retry the whole transaction.

</details>

**9. Why is `NOLOCK` dangerous?**

<details><summary>Answer</summary>

Dirty, skipped and duplicated rows.

</details>

**10. How do you avoid a lost update?**

<details><summary>Answer</summary>

An atomic `UPDATE`, `UPDLOCK` or `rowversion`.

</details>

**11. Which anomaly does `REPEATABLE READ` allow?**

<details><summary>Answer</summary>

Phantoms.

</details>

## Cheat sheet

- `SET XACT_ABORT ON` + `TRY/CATCH`.
- Short, in one order.
- Retry after 1205 and 3960.
- Large changes in batches.

## Sources

- [Transaction locking and row versioning guide](https://learn.microsoft.com/sql/relational-databases/sql-server-transaction-locking-and-row-versioning-guide?view=sql-server-ver16)
- [SAVE TRANSACTION](https://learn.microsoft.com/sql/t-sql/language-elements/save-transaction-transact-sql?view=sql-server-ver16)
- [XACT_STATE](https://learn.microsoft.com/sql/t-sql/functions/xact-state-transact-sql?view=sql-server-ver16)

## Related materials

- [Operations](../14-operations/overview.en.md)
