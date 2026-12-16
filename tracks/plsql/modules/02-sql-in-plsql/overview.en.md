---
title: "SQL inside PL/SQL"
lang: en
track: plsql
kind: module
doc: overview
slug: 02-sql-in-plsql
part: 1
levels: [1, 2, 3, 4]
tags: [plsql, select-into, dml, merge, sql-rowcount, type-attribute, transaction, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# SQL inside PL/SQL

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

DML and `SELECT … INTO` are written right in the code. `SELECT INTO` must return **exactly one** row, the result of DML is visible through `SQL%ROWCOUNT`, and variable types are taken from a table with `%TYPE` and `%ROWTYPE`. The main trap is a variable named like a column: the column wins.

## Key ideas

- `SELECT INTO` is exactly one row
- Take types with `%TYPE`
- The DML result is in `SQL%ROWCOUNT`
- A column beats a variable with the same name
- The caller controls the transaction
- One statement beats "check, then change"

## Minimal example

```sql
CREATE TABLE emp (id NUMBER PRIMARY KEY, name VARCHAR2(20), dept VARCHAR2(10), salary NUMBER(8,2));
INSERT INTO emp VALUES (1, 'Ann', 'dev', 100);
INSERT INTO emp VALUES (2, 'Bob', 'dev', 90);
INSERT INTO emp VALUES (3, 'Eve', 'ops', 80);
COMMIT;
```

```sql
DECLARE
  v_name emp.name%TYPE;
  v_row  emp%ROWTYPE;
BEGIN
  SELECT name INTO v_name FROM emp WHERE id = 1;
  SELECT * INTO v_row FROM emp WHERE id = 2;
  DBMS_OUTPUT.PUT_LINE(v_name || ', ' || v_row.name || ' earns ' || v_row.salary);
END;
/
```

```text
Ann, Bob earns 90

PL/SQL procedure successfully completed.
```

## When you need this

- **Needed:** by any PL/SQL code that reads and changes tables.
- **Remember:** a set of rows is processed by one statement, not by a loop.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | `SELECT INTO`, `%TYPE`, DML and `SQL%ROWCOUNT` |
| [2. Advanced](advanced.en.md) | names, `MERGE`, savepoints |
| [3. Expert](expert.en.md) | invalidation, atomicity, `NO_DATA_FOUND` from SQL, two review examples |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: language basics](../01-language-basics/overview.en.md)
- [Next module: cursors](../03-cursors/overview.en.md)
- [SQL: data modification](../../../sql/modules/05-data-modification/overview.en.md)
- [Oracle: transactions and undo](../../../oracle/modules/03-transactions-and-undo/overview.en.md)
- [Oracle: tables and data types](../../../oracle/modules/02-tables-and-data-types/overview.en.md)
- [Track glossary](../../glossary.en.md)
