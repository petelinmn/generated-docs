---
title: "Cursors"
lang: en
track: plsql
kind: module
doc: overview
slug: 03-cursors
part: 1
levels: [1, 2, 3, 4]
tags: [plsql, cursor, cursor-for-loop, ref-cursor, for-update, open-cursors, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Cursors

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A cursor is a pointer to the result of a query. Usually a `FOR r IN (SELECT …)` loop is enough: it opens, reads and closes the cursor itself. Explicit cursors (`OPEN`, `FETCH`, `CLOSE`) are for fine control, a `REF CURSOR` returns a result to the caller. Row-by-row processing is the last resort after a single SQL statement.

## Key ideas

- A `FOR` loop is the default choice
- Explicit cursor: `OPEN`, `FETCH`, check, `CLOSE`
- A `REF CURSOR` returns a result
- A cursor sees the data as of `OPEN`
- Unclosed cursors lead to ORA-01000
- One SQL statement beats a loop

## Minimal example

```sql
CREATE TABLE emp (id NUMBER PRIMARY KEY, name VARCHAR2(20), dept VARCHAR2(10), salary NUMBER(8,2));
INSERT INTO emp VALUES (1, 'Ann', 'dev', 100);
INSERT INTO emp VALUES (2, 'Bob', 'dev', 90);
INSERT INTO emp VALUES (3, 'Eve', 'ops', 80);
COMMIT;
```

```sql
BEGIN
  FOR r IN (SELECT dept, COUNT(*) AS n, SUM(salary) AS total FROM emp GROUP BY dept ORDER BY dept) LOOP
    DBMS_OUTPUT.PUT_LINE(r.dept || ': ' || r.n || ' people, ' || r.total);
  END LOOP;
END;
/
```

```text
dev: 2 people, 190
ops: 1 people, 80

PL/SQL procedure successfully completed.
```

## When you need this

- **Needed:** when rows have to be processed one by one or a result handed to a client.
- **Not needed:** changing many rows by a rule is one `UPDATE` or `MERGE`.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | loop over a query, explicit cursor, attributes |
| [2. Advanced](advanced.en.md) | `%NOTFOUND`, `FOR UPDATE`, `REF CURSOR`, snapshot |
| [3. Expert](expert.en.md) | array fetching, `OPEN_CURSORS`, two review examples |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: SQL inside PL/SQL](../02-sql-in-plsql/overview.en.md)
- [Oracle: transactions and undo](../../../oracle/modules/03-transactions-and-undo/overview.en.md)
- [Oracle: architecture](../../../oracle/modules/01-architecture/overview.en.md)
- [SQL: SQL in applications](../../../sql/modules/16-sql-in-applications/overview.en.md)
- [Track glossary](../../glossary.en.md)
