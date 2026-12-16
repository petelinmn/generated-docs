---
title: "Transactions and undo: basics"
lang: en
track: oracle
kind: module
doc: basics
slug: 03-transactions-and-undo
part: 1
tags: [oracle, transaction, mvcc, undo, isolation-level, lock, deadlock, flashback]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Transactions and undo: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Tables and data types](../02-tables-and-data-types/basics.en.md), [SQL: transactions and isolation](../../../sql/modules/12-transactions-and-isolation/basics.en.md) · **Time:** ~4 h

The module shows with two sessions what another user sees, who waits for whom and where concurrency errors come from. Transcripts with `A>` and `B>` were produced by a script with two connections; the line after `--` is the server reply. The output is copied from a run in SQL\*Plus on Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) in a separate empty schema. The blocks run in order in one session: each one uses the objects of the previous ones.

## A reader sees nothing uncommitted and does not wait

A transaction starts with the first modifying statement and ends with `COMMIT` or `ROLLBACK`. We create a table `acc(id, balance)` with two accounts of 100.

```text
A> UPDATE acc SET balance = 50 WHERE id = 1;
   -- 1 row(s)
A> SELECT balance FROM acc WHERE id = 1;
   -- 50
B> SELECT balance FROM acc WHERE id = 1;
   -- 100
A> COMMIT;
   -- ok
B> SELECT balance FROM acc WHERE id = 1;
   -- 50
```

Session `B` reads without waiting and gets the **old** value: it is rebuilt from undo. It will see the new one after `A` commits.

## A writer waits for a writer

```text
A> UPDATE acc SET balance = balance - 10 WHERE id = 1;
   -- 1 row(s)
B> UPDATE acc SET balance = balance - 10 WHERE id = 1;
   -- waits
A> COMMIT;
   -- ok
-- session B continues: 1 row(s)
B> COMMIT;
   -- ok
A> SELECT balance FROM acc WHERE id = 1;
   -- 30
```

A second writer cannot change a row modified by an unfinished transaction and waits. After `COMMIT` it works with the new value, so both withdrawals count: 50 − 10 − 10 = 30.

## Locking in advance

```text
A> SELECT balance FROM acc WHERE id = 1 FOR UPDATE;
   -- 30
B> SELECT balance FROM acc WHERE id = 1 FOR UPDATE NOWAIT;
   -- ORA-00054: Failed to acquire a lock
B> SELECT balance FROM acc WHERE id = 1 FOR UPDATE WAIT 1;
   -- ORA-00054: Failed to acquire a lock
B> SELECT id FROM acc ORDER BY id FOR UPDATE SKIP LOCKED;
   -- 2
B> ROLLBACK;
   -- ok
A> ROLLBACK;
   -- ok
```

`SELECT … FOR UPDATE` locks the selected rows. `NOWAIT` and `WAIT n` prevent endless waiting, `SKIP LOCKED` skips busy rows, which is how task queues are built.

## What to remember

- Readers and writers do not block each other
- Writers of one row queue up
- The default snapshot is per statement
- `SERIALIZABLE` does not protect from write skew
- After ORA-00060 a rollback is needed
- An index on a foreign key removes the table lock

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Database Concepts: Data Concurrency and Consistency](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/data-concurrency-and-consistency.html)
- [Database Concepts: Logical Storage Structures (undo segments)](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/logical-storage-structures.html)
- [Database Concepts: Process Architecture](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/process-architecture.html)
