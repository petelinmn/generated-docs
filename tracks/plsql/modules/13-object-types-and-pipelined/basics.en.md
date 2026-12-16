---
title: "Object types and pipelined functions: basics"
lang: en
track: plsql
kind: module
doc: basics
slug: 13-object-types-and-pipelined
part: 3
tags: [plsql, object-type, pipelined-function, table-function, inheritance, no-data-needed]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Object types and pipelined functions: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Collections and records](../07-collections-and-records/basics.en.md), [Packages](../06-packages/basics.en.md) · **Time:** ~3 h

The module is about schema types and table functions. The output is copied from a run in SQL\*Plus on Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) in a separate empty schema. The blocks run in order in one session: each one uses the objects of the previous ones.

## An object type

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

The constructor `money_t(10, 'EUR')` is created automatically. `SELF` is the current object.

## A collection as a table

```sql
CREATE TABLE price (item VARCHAR2(10), cost money_t);
INSERT INTO price VALUES ('pen', money_t(2, 'EUR'));
INSERT INTO price VALUES ('book', money_t(12, 'EUR'));
SELECT p.item, p.cost.show() AS shown, p.cost.amount AS amount FROM price p ORDER BY p.cost;
```

```text
Table created.

1 row created.

1 row created.

ITEM       SHOWN          AMOUNT
---------- ---------- ----------
pen        2 EUR               2
book       12 EUR             12
```

A `MAP` method sets the order of objects for `ORDER BY` and comparisons. Methods and attributes are reached in SQL through a table alias.

```sql
CREATE OR REPLACE TYPE num_list AS TABLE OF NUMBER;
/
SELECT SUM(column_value) AS total FROM TABLE(num_list(1, 2, 3));
SELECT item FROM price p WHERE p.cost.amount MEMBER OF num_list(12, 99);
```

```text
Type created.

     TOTAL
----------
         6

ITEM
----------
book
```

## What to remember

- A type is data and methods
- A collection is read as a table
- `PIPE ROW` does not accumulate
- `NO_DATA_NEEDED` is not an error
- There is single inheritance
- Types are hard to change

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Object-Relational Developer's Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/adobj/index.html)
- [PL/SQL Language Reference: Pipelined and Parallel Table Functions](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-optimization-and-tuning.html)
