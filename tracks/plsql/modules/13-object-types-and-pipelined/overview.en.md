---
title: "Object types and pipelined functions"
lang: en
track: plsql
kind: module
doc: overview
slug: 13-object-types-and-pipelined
part: 3
levels: [1, 2, 3, 4]
tags: [plsql, object-type, pipelined-function, table-function, inheritance, no-data-needed]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Object types and pipelined functions

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

An object type joins attributes and methods and is stored in the database: it can be used in PL/SQL, in columns and in SQL. A collection of a schema type can be read as a table through `TABLE()`. A pipelined (`PIPELINED`) function returns rows one by one with `PIPE ROW` without accumulating the whole result.

## Key ideas

- A type is data and methods
- A collection is read as a table
- `PIPE ROW` does not accumulate
- `NO_DATA_NEEDED` is not an error
- There is single inheritance
- Types are hard to change

## Minimal example

```sql
CREATE OR REPLACE TYPE money_t AS OBJECT (
  amount   NUMBER,
  currency VARCHAR2(3),
  MEMBER FUNCTION show RETURN VARCHAR2,
  MEMBER FUNCTION add_money(p money_t) RETURN money_t,
  MAP MEMBER FUNCTION sort_key RETURN NUMBER
);
/
CREATE OR REPLACE TYPE BODY money_t AS
  MEMBER FUNCTION show RETURN VARCHAR2 IS
  BEGIN
    RETURN amount || ' ' || currency;
  END;
  MEMBER FUNCTION add_money(p money_t) RETURN money_t IS
  BEGIN
    IF p.currency <> SELF.currency THEN
      RAISE_APPLICATION_ERROR(-20030, 'currencies differ');
    END IF;
    RETURN money_t(SELF.amount + p.amount, SELF.currency);
  END;
  MAP MEMBER FUNCTION sort_key RETURN NUMBER IS
  BEGIN
    RETURN amount;
  END;
END;
/
DECLARE
  v_total money_t := money_t(10, 'EUR');
BEGIN
  v_total := v_total.add_money(money_t(5, 'EUR'));
  DBMS_OUTPUT.PUT_LINE(v_total.show);
END;
/
```

```text
Type created.

Type body created.

15 EUR

PL/SQL procedure successfully completed.
```

## When you need this

- **Needed:** row-by-row transformation as a source for SQL, an interface of types.
- **Not needed:** when a query is enough.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | object type, `TABLE()` |
| [2. Advanced](advanced.en.md) | pipelined functions |
| [3. Expert](expert.en.md) | inheritance, dependencies, parallelism |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: performance](../12-performance/overview.en.md)
- [Next module: scheduler and concurrency](../14-scheduler-and-concurrency/overview.en.md)
- [Software design](../../../software-design/overview.en.md)
- [Track glossary](../../glossary.en.md)
