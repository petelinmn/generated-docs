---
title: "Transactions and undo: expert theory"
lang: en
track: oracle
kind: module
doc: expert
slug: 03-transactions-and-undo
part: 1
tags: [oracle, transaction, mvcc, undo, isolation-level, lock, deadlock, flashback]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Transactions and undo: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Undo, redo and SCN

Each change writes the previous value to undo, and writes to redo how to repeat both the change and the undo record. A commit gets an SCN (system change number). A query remembers the SCN of its start and, on meeting a newer block, rebuilds the older version from undo.

```sql
SELECT COUNT(*) AS active FROM v$transaction t JOIN v$session s ON t.addr = s.taddr
WHERE s.sid = SYS_CONTEXT('USERENV', 'SID');
UPDATE acc SET balance = balance + 1;
SELECT t.used_urec AS undo_records FROM v$transaction t JOIN v$session s ON t.addr = s.taddr
WHERE s.sid = SYS_CONTEXT('USERENV', 'SID');
ROLLBACK;
SELECT balance FROM acc;
```

```text
    ACTIVE
----------
         0

1 row updated.

UNDO_RECORDS
------------
           1

Rollback complete.

   BALANCE
----------
         0
```

The same mechanism drives flashback query, reading "from the past":

```sql
CREATE TABLE acc (id NUMBER PRIMARY KEY, balance NUMBER);
INSERT INTO acc VALUES (1, 100);
COMMIT;
-- a table that has just been created cannot be read "in the past" (ORA-01466)
BEGIN
  DBMS_SESSION.SLEEP(10);
END;
/
DECLARE
  v_scn  NUMBER;
  v_now  NUMBER;
  v_past NUMBER;
BEGIN
  SELECT current_scn INTO v_scn FROM v$database;
  UPDATE acc SET balance = 0 WHERE id = 1;
  COMMIT;
  SELECT balance INTO v_now FROM acc WHERE id = 1;
  SELECT balance INTO v_past FROM acc AS OF SCN v_scn WHERE id = 1;
  DBMS_OUTPUT.PUT_LINE('now=' || v_now || ' past=' || v_past);
END;
/
```

```text
Table created.

1 row created.

Commit complete.

PL/SQL procedure successfully completed.

now=0 past=100

PL/SQL procedure successfully completed.
```

Undo is not kept forever: if the needed version has been overwritten, a long query gets **ORA-01555 snapshot too old**. The cures are undo size, `undo_retention` and shorter queries; fetching in a loop with frequent `COMMIT` provokes it most.

Row locks do not live in a separate lock table: the mark is kept in the data block itself, so their number is not limited by memory and Oracle does not escalate them to a table lock.

## An error at `COMMIT`

```sql
CREATE TABLE d (id NUMBER CONSTRAINT d_pk PRIMARY KEY DEFERRABLE INITIALLY DEFERRED);
INSERT INTO d VALUES (1);
INSERT INTO d VALUES (1);
COMMIT;
SELECT COUNT(*) AS rows_left FROM d;
```

```text
Table created.

1 row created.

1 row created.

COMMIT
*
ERROR at line 1:
ORA-02091: transaction rolled back
ORA-00001: unique constraint (LEARN.D_PK) violated on table LEARN.D columns (ID)
Help: https://docs.oracle.com/error-help/db/ora-02091/

 ROWS_LEFT
----------
         0
```

A violation of a deferred constraint rolls back the whole transaction.

## Reference

| Statement | Effect |
|---|---|
| `COMMIT`, `ROLLBACK` | end of the transaction |
| `SAVEPOINT s`, `ROLLBACK TO s` | partial rollback |
| `SET TRANSACTION ISOLATION LEVEL READ COMMITTED` | default: a snapshot per **statement** |
| `SET TRANSACTION ISOLATION LEVEL SERIALIZABLE` | a snapshot per transaction |
| `SET TRANSACTION READ ONLY` | snapshot and no changes |
| `FOR UPDATE [NOWAIT \| WAIT n \| SKIP LOCKED]` | row locks |
| `LOCK TABLE … IN EXCLUSIVE MODE` | table lock, rarely needed |

| Lock | What it protects |
|---|---|
| `TX` | a transaction and the rows it changed |
| `TM` | a table against DDL and conflicting operations during DML |

| Error | Cause | What to do |
|---|---|---|
| ORA-00054 | resource busy with `NOWAIT`/`WAIT` | retry later |
| ORA-00060 | deadlock | roll back and retry |
| ORA-01555 | the needed version is gone from undo | shorter queries, more undo |
| ORA-08177 | conflict in `SERIALIZABLE` | retry the transaction |

Oracle has no `READ UNCOMMITTED` or `REPEATABLE READ` levels.

## Gotchas

### Gotcha 1. `SERIALIZABLE` allows write skew

The rule is "the sum is not below 0": both transactions see 100 and withdraw 100 from **different** rows. There is no row conflict.

```text
A> SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
   -- ok
B> SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
   -- ok
A> SELECT SUM(balance) FROM acc;
   -- 100
B> SELECT SUM(balance) FROM acc;
   -- 100
A> UPDATE acc SET balance = balance - 100 WHERE id = 1;
   -- 1 row(s)
B> UPDATE acc SET balance = balance - 100 WHERE id = 2;
   -- 1 row(s)
A> COMMIT;
   -- ok
B> COMMIT;
   -- ok
A> SELECT SUM(balance) FROM acc;
   -- -100
```

The result is −100. Protection: `FOR UPDATE` on all rows that take part in the rule, or a summary row that both update.

### Gotcha 2. ORA-00060 does not roll back the transaction

Only the statement is cancelled: earlier changes and their locks remain. If the application just continues, it commits half of an operation.

### Gotcha 3. DDL inside a transaction

It commits everything done before (see [module 02](../02-tables-and-data-types/advanced.en.md)); "a temporary table in the middle of a calculation" breaks the transaction.

## Code review checklist

- [ ] A change based on a read value is protected by `FOR UPDATE`, a condition in `UPDATE` or a version number
- [ ] Transactions are short, with no user waits or network calls inside
- [ ] Rows and tables are locked in one order
- [ ] ORA-00060 and ORA-08177 are handled by rollback and retry
- [ ] Foreign keys are indexed
- [ ] Rules over several rows do not rely on `SERIALIZABLE`

## Interview questions

**1. Does a `SELECT` block an update?**

<details><summary>Answer</summary>

No (without `FOR UPDATE`): it reads the previous version from undo.

</details>

**2. How does undo differ from redo?**

<details><summary>Answer</summary>

Undo holds previous values for rollback and consistent reads; redo is the change log for recovery.

</details>

**3. Which isolation level is the default?**

<details><summary>Answer</summary>

`READ COMMITTED`, consistency per statement.

</details>

**4. Are there dirty reads in Oracle?**

<details><summary>Answer</summary>

No.

</details>

**5. What is an SCN?**

<details><summary>Answer</summary>

A monotonic number that orders changes; the snapshot of a query is defined by an SCN.

</details>

**6. When does ORA-01555 occur?**

<details><summary>Answer</summary>

A long query needs a version already pushed out of undo.

</details>

**7. Trick: is `SERIALIZABLE` in Oracle really serializable?**

<details><summary>Answer</summary>

No, it is snapshot isolation: write skew is possible.

</details>

**8. How does Oracle resolve a deadlock?**

<details><summary>Answer</summary>

It detects it and cancels one statement with ORA-00060; the application must roll back.

</details>

**9. Why index a foreign key?**

<details><summary>Answer</summary>

Without it, deleting or changing the parent key locks and scans the child table.

</details>

**10. How to make a queue on a table?**

<details><summary>Answer</summary>

`SELECT … FOR UPDATE SKIP LOCKED`: each worker takes free rows.

</details>

**11. Does Oracle escalate row locks?**

<details><summary>Answer</summary>

No: the lock mark is kept in the block.

</details>

## Cheat sheet

```text
readers never block writers (undo)
statement-level snapshot by default; SERIALIZABLE = transaction snapshot
SERIALIZABLE still allows write skew -> FOR UPDATE
NOWAIT / WAIT n / SKIP LOCKED
ORA-00060: rollback + retry; lock rows in one order
ORA-01555: long query, undo overwritten
index foreign keys
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Database Concepts: Data Concurrency and Consistency](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/data-concurrency-and-consistency.html)
- [Database Concepts: Logical Storage Structures (undo segments)](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/logical-storage-structures.html)
- [Database Concepts: Process Architecture](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/process-architecture.html)
