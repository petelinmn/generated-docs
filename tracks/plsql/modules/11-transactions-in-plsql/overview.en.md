---
title: "Transactions in PL/SQL"
lang: en
track: plsql
kind: module
doc: overview
slug: 11-transactions-in-plsql
part: 3
levels: [1, 2, 3, 4]
tags: [plsql, transaction, savepoint, autonomous-transaction, deadlock, optimistic-locking, retry]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Transactions in PL/SQL

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A procedure does not open or close a transaction by itself: it works inside the caller's one. So the commit belongs to whoever knows the boundary of the business operation. An unhandled error undoes the changes of the failed call, a caught one does not. `SAVEPOINT` gives a partial rollback, an autonomous transaction an independent write, and locks, row versions and retries handle conflicts.

## Key ideas

- The caller sets the boundary
- Catching cancels the automatic rollback
- `SAVEPOINT` is a partial rollback
- A deadlock undoes a statement
- Repeat the whole transaction
- Autonomous is for logging only

## Minimal example

```sql
CREATE TABLE acc (id NUMBER PRIMARY KEY, balance NUMBER NOT NULL CHECK (balance >= 0), version NUMBER DEFAULT 0 NOT NULL);
INSERT INTO acc (id, balance) VALUES (1, 100);
INSERT INTO acc (id, balance) VALUES (2, 50);
COMMIT;
```

```sql
DECLARE
  TYPE t_num IS TABLE OF NUMBER;
  v_debits t_num := t_num(30, 500, 20);
BEGIN
  FOR i IN 1..v_debits.COUNT LOOP
    SAVEPOINT before_item;
    BEGIN
      UPDATE acc SET balance = balance + v_debits(i) WHERE id = 2;
      UPDATE acc SET balance = balance - v_debits(i) WHERE id = 1;
    EXCEPTION
      WHEN OTHERS THEN
        ROLLBACK TO before_item;
        DBMS_OUTPUT.PUT_LINE('item ' || i || ' skipped: ' || SQLCODE);
    END;
  END LOOP;
END;
/
SELECT id, balance FROM acc ORDER BY id;
ROLLBACK;
```

```text
item 2 skipped: -2290

PL/SQL procedure successfully completed.

        ID    BALANCE
---------- ----------
         1         50
         2        100

Rollback complete.
```

## When you need this

- **Needed:** any logic that changes more than one row.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | atomicity of a call, catching, `SAVEPOINT` |
| [2. Advanced](advanced.en.md) | locks, deadlock, `SKIP LOCKED`, versions |
| [3. Expert](expert.en.md) | autonomous transactions, isolation and retry |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: dynamic SQL](../10-dynamic-sql/overview.en.md)
- [Next module: performance](../12-performance/overview.en.md)
- [SQL: transactions and isolation levels](../../../sql/overview.en.md)
- [Database internals: transactions](../../../databases-internals/overview.en.md)
- [Track glossary](../../glossary.en.md)
