---
title: "Exceptions"
lang: en
track: plsql
kind: module
doc: overview
slug: 04-exceptions
part: 1
levels: [1, 2, 3, 4]
tags: [plsql, exception, raise-application-error, autonomous-transaction, error-handling, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Exceptions

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

An error in PL/SQL is an exception: the block is interrupted and control goes to the `EXCEPTION` section, and if there is no matching branch, to the calling block. There are predefined exceptions, your own ones and named Oracle codes (`PRAGMA EXCEPTION_INIT`). An application is told about an error with `RAISE_APPLICATION_ERROR`; a handler without `RAISE` is the main source of hidden defects.

## Key ideas

- An exception interrupts the block and goes up
- Application codes: −20999…−20000
- Catch specific exceptions
- `OTHERS` must re-raise
- A log uses an autonomous transaction
- A caught error does not roll back earlier statements

## Minimal example

```sql
CREATE TABLE acc (id NUMBER PRIMARY KEY, balance NUMBER(10,2) NOT NULL CHECK (balance >= 0));
INSERT INTO acc VALUES (1, 100);
INSERT INTO acc VALUES (2, 50);
COMMIT;
```

```sql
DECLARE
  v_balance acc.balance%TYPE;
BEGIN
  SELECT balance INTO v_balance FROM acc WHERE id = 99;
EXCEPTION
  WHEN NO_DATA_FOUND THEN DBMS_OUTPUT.PUT_LINE('no account');
  WHEN TOO_MANY_ROWS THEN DBMS_OUTPUT.PUT_LINE('duplicate account');
END;
/
```

```text
no account

PL/SQL procedure successfully completed.
```

## When you need this

- **Needed:** by any server code.
- **Not needed:** a handler for its own sake: an unhandled exception is safer than a swallowed one.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | predefined and own ones, propagation |
| [2. Advanced](advanced.en.md) | declaration section, backtrace, log, batch processing |
| [3. Expert](expert.en.md) | error stack, scope, review |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: cursors](../03-cursors/overview.en.md)
- [Next module: procedures and functions](../05-procedures-and-functions/overview.en.md)
- [Transactions in PL/SQL](../11-transactions-in-plsql/overview.en.md)
- [Oracle: transactions and undo](../../../oracle/modules/03-transactions-and-undo/overview.en.md)
- [Track glossary](../../glossary.en.md)
