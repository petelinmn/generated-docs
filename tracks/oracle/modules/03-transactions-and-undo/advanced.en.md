---
title: "Transactions and undo: advanced theory"
lang: en
track: oracle
kind: module
doc: advanced
slug: 03-transactions-and-undo
part: 1
tags: [oracle, transaction, mvcc, undo, isolation-level, lock, deadlock, flashback]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Transactions and undo: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Deadlock

```text
A> UPDATE acc SET balance = balance WHERE id = 1;
   -- 1 row(s)
B> UPDATE acc SET balance = balance WHERE id = 2;
   -- 1 row(s)
A> UPDATE acc SET balance = balance WHERE id = 2;
   -- waits
B> UPDATE acc SET balance = balance WHERE id = 1;
   -- waits
-- session A receives: ORA-00060: deadlock detected while waiting for resource
A> ROLLBACK;
   -- ok
-- session B continues: 1 row(s)
B> ROLLBACK;
   -- ok
```

Oracle detects the cycle itself and cancels **one statement** of one of the transactions (ORA-00060). The transaction stays open: the application must `ROLLBACK` and retry. Which side gets the error is not known in advance. Prevention: always take rows in the same order.

## SERIALIZABLE

```text
A> SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
   -- ok
A> SELECT SUM(balance) FROM acc;
   -- 130
B> UPDATE acc SET balance = balance + 5 WHERE id = 2;
   -- 1 row(s)
B> INSERT INTO acc VALUES (3, 100);
   -- 1 row(s)
B> COMMIT;
   -- ok
A> SELECT SUM(balance) FROM acc;
   -- 130
A> UPDATE acc SET balance = balance + 1 WHERE id = 2;
   -- ORA-08177: can't serialize access for this transaction
A> ROLLBACK;
   -- ok
A> SELECT SUM(balance) FROM acc;
   -- 235
```

The transaction sees the data as of its start: the other insert and update did not appear. An attempt to change a row that was modified and committed after that moment raises ORA-08177, and the transaction has to be repeated.

## READ ONLY

```text
A> SET TRANSACTION READ ONLY;
   -- ok
A> UPDATE acc SET balance = 0;
   -- ORA-01456: may not perform insert, delete, update operation inside a READ ONLY transaction
A> ROLLBACK;
   -- ok
```

Handy for a report made of several queries: all of them see one point in time.

## Unindexed foreign keys

```text
A> CREATE TABLE kids (id NUMBER PRIMARY KEY, parent_id NUMBER REFERENCES acc);
   -- ok
A> INSERT INTO kids VALUES (1, 1);
   -- 1 row(s)
B> DELETE FROM acc WHERE id = 2;
   -- waits
A> COMMIT;
   -- ok
-- session B continues: 1 row(s)
B> ROLLBACK;
   -- ok
```

Deleting row `2`, which nothing references, waits for another session's insert of a child: without an index on the foreign key Oracle takes a lock on the child table. With an index there is no wait:

```text
A> CREATE INDEX kids_parent_ix ON kids (parent_id);
   -- ok
A> INSERT INTO kids VALUES (2, 1);
   -- 1 row(s)
B> DELETE FROM acc WHERE id = 2;
   -- 1 row(s)
A> COMMIT;
   -- ok
B> ROLLBACK;
   -- ok
```

## Common mistakes

- "Read, compute in the application, write" without `FOR UPDATE` or a version check: a lost update.
- Long transactions: they hold locks and undo.
- A `COMMIT` per row in a loop to "save undo".

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Database Concepts: Data Concurrency and Consistency](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/data-concurrency-and-consistency.html)
- [Database Concepts: Logical Storage Structures (undo segments)](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/logical-storage-structures.html)
- [Database Concepts: Process Architecture](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/process-architecture.html)
