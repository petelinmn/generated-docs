---
title: "Transactions in PL/SQL: basics"
lang: en
track: plsql
kind: module
doc: basics
slug: 11-transactions-in-plsql
part: 3
tags: [plsql, transaction, savepoint, autonomous-transaction, deadlock, optimistic-locking, retry]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Transactions in PL/SQL: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Exceptions](../04-exceptions/basics.en.md), [Oracle: transactions and undo](../../../oracle/modules/03-transactions-and-undo/basics.en.md) · **Time:** ~3 h

The module is about transaction boundaries, conflicts and retries. In the examples an autonomous transaction plays the second session. The output is copied from a run in SQL\*Plus on Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) in a separate empty schema. The blocks run in order in one session: each one uses the objects of the previous ones.

## Sample data

```sql
CREATE TABLE acc (id NUMBER PRIMARY KEY, balance NUMBER NOT NULL CHECK (balance >= 0), version NUMBER DEFAULT 0 NOT NULL);
INSERT INTO acc (id, balance) VALUES (1, 100);
INSERT INTO acc (id, balance) VALUES (2, 50);
COMMIT;
```

```text
Table created.

1 row created.

1 row created.

Commit complete.
```

## Atomicity of a call

```sql
CREATE OR REPLACE PROCEDURE add_two IS
BEGIN
  UPDATE acc SET balance = balance + 1 WHERE id = 1;
  UPDATE acc SET balance = balance - 1000 WHERE id = 2;
END;
/
UPDATE acc SET balance = balance + 5 WHERE id = 1;
EXEC add_two
SELECT id, balance FROM acc ORDER BY id;
ROLLBACK;
```

```text
Procedure created.

1 row updated.

BEGIN add_two; END;

*
ERROR at line 1:
ORA-02290: check constraint (LEARN.SYS_C008997) violated
ORA-06512: at "LEARN.ADD_TWO", line 4
ORA-06512: at line 1
Help: https://docs.oracle.com/error-help/db/ora-02290/

        ID    BALANCE
---------- ----------
         1        105
         2         50

Rollback complete.
```

The procedure failed: its first change is undone, while the `UPDATE` made before the call stayed. The transaction is not finished.

## Catching changes everything

```sql
BEGIN
  UPDATE acc SET balance = balance + 1 WHERE id = 1;
  UPDATE acc SET balance = balance - 1000 WHERE id = 2;
EXCEPTION
  WHEN OTHERS THEN DBMS_OUTPUT.PUT_LINE('swallowed: ' || SQLCODE);
END;
/
SELECT id, balance FROM acc ORDER BY id;
ROLLBACK;
```

```text
swallowed: -2290

PL/SQL procedure successfully completed.

        ID    BALANCE
---------- ----------
         1        101
         2         50

Rollback complete.
```

The handler "swallowed" the error, and half of the operation stayed in the transaction: on the next `COMMIT` money is credited without being debited. Either do not catch, or re-raise with `RAISE`.

## `SAVEPOINT`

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

The failed item is undone as a whole, the others are kept.

## What to remember

- The caller sets the boundary
- Catching cancels the automatic rollback
- `SAVEPOINT` is a partial rollback
- A deadlock undoes a statement
- Repeat the whole transaction
- Autonomous is for logging only

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [PL/SQL Language Reference: Transaction Processing and Control](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/static-sql.html)
- [Database Concepts: Data Concurrency and Consistency](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/data-concurrency-and-consistency.html)
