---
title: "Object types and pipelined functions: advanced theory"
lang: en
track: plsql
kind: module
doc: advanced
slug: 13-object-types-and-pipelined
part: 3
tags: [plsql, object-type, pipelined-function, table-function, inheritance, no-data-needed]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Object types and pipelined functions: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## A pipelined function

The collection type:

```sql
CREATE OR REPLACE TYPE num_list AS TABLE OF NUMBER;
/
```

```sql
CREATE OR REPLACE FUNCTION numbers_up_to(p_n PLS_INTEGER) RETURN num_list PIPELINED IS
BEGIN
  FOR i IN 1..p_n LOOP
    DBMS_OUTPUT.PUT_LINE('producing ' || i);
    PIPE ROW (i);
  END LOOP;
  RETURN;
END;
/
SELECT column_value AS n FROM numbers_up_to(3);
```

```text
Function created.

         N
----------
         1
         2
         3

producing 1
producing 2
producing 3
```

The `RETURN` is empty: the rows are already given out. (SQL\*Plus prints `DBMS_OUTPUT` after the query result.)

## Stopping early

```sql
CREATE OR REPLACE FUNCTION numbers_logged(p_n PLS_INTEGER) RETURN num_list PIPELINED IS
BEGIN
  FOR i IN 1..p_n LOOP
    PIPE ROW (i);
  END LOOP;
  DBMS_OUTPUT.PUT_LINE('finished normally');
  RETURN;
EXCEPTION
  WHEN NO_DATA_NEEDED THEN
    DBMS_OUTPUT.PUT_LINE('the consumer stopped early: clean up here');
    RAISE;
END;
/
SELECT column_value AS n FROM numbers_logged(1000000) FETCH FIRST 2 ROWS ONLY;
```

```text
Function created.

         N
----------
         1
         2

the consumer stopped early: clean up here
```

The consumer needed two rows: the function did not produce a million. `NO_DATA_NEEDED` is raised inside; in the handler you close cursors and re-raise it.

## Record rows

The `money_t` type and the table from the basics:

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

```sql
CREATE TABLE price (item VARCHAR2(10), cost money_t);
INSERT INTO price VALUES ('pen', money_t(2, 'EUR'));
INSERT INTO price VALUES ('book', money_t(12, 'EUR'));
SELECT p.item, p.cost.show() AS shown, p.cost.amount AS amount FROM price p ORDER BY p.cost;
```

```sql
CREATE OR REPLACE PACKAGE report_pkg IS
  TYPE t_row IS RECORD (item VARCHAR2(10), amount NUMBER);
  TYPE t_rows IS TABLE OF t_row;
  FUNCTION with_tax(p_rate NUMBER) RETURN t_rows PIPELINED;
END;
/
CREATE OR REPLACE PACKAGE BODY report_pkg IS
  FUNCTION with_tax(p_rate NUMBER) RETURN t_rows PIPELINED IS
    v t_row;
  BEGIN
    FOR r IN (SELECT p.item, p.cost.amount AS amount FROM price p ORDER BY p.item) LOOP
      v.item := r.item;
      v.amount := r.amount * (1 + p_rate);
      PIPE ROW (v);
    END LOOP;
    RETURN;
  END;
END;
/
SELECT * FROM report_pkg.with_tax(0.2);
```

```text
Package created.

Package body created.

ITEM           AMOUNT
---------- ----------
book             14.4
pen               2.4
```

If the record type is declared in a package, Oracle creates the needed SQL types itself.

## Common mistakes

- `WHEN OTHERS` in a pipelined function that swallows `NO_DATA_NEEDED`.
- A pipelined function where a view is enough.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Object-Relational Developer's Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/adobj/index.html)
- [PL/SQL Language Reference: Pipelined and Parallel Table Functions](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-optimization-and-tuning.html)
