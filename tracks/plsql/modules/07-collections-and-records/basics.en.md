---
title: "Collections and records: basics"
lang: en
track: plsql
kind: module
doc: basics
slug: 07-collections-and-records
part: 2
tags: [plsql, collection, associative-array, nested-table, varray, record, multiset]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Collections and records: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [SQL inside PL/SQL](../02-sql-in-plsql/basics.en.md), [Packages](../06-packages/basics.en.md) · **Time:** ~4 h

The module is about composite types. The output is copied from a run in SQL\*Plus on Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) in a separate empty schema. The blocks run in order in one session: each one uses the objects of the previous ones.

## Records

```sql
CREATE TABLE emp (id NUMBER PRIMARY KEY, name VARCHAR2(20), dept VARCHAR2(10));
INSERT INTO emp VALUES (1, 'Ann', 'dev');
INSERT INTO emp VALUES (2, 'Bob', 'ops');
COMMIT;
DECLARE
  TYPE t_person IS RECORD (name emp.name%TYPE, age PLS_INTEGER := 0);
  a t_person;
  b t_person;
BEGIN
  a.name := 'Kim';
  b := a;
  b.name := 'Lee';
  DBMS_OUTPUT.PUT_LINE(a.name || ' ' || b.name || ' ' || b.age);
END;
/
```

```text
Table created.

1 row created.

1 row created.

Commit complete.

Kim Lee 0

PL/SQL procedure successfully completed.
```

A record is copied as a whole by assignment. A field may have a default.

## Associative array

```sql
DECLARE
  TYPE t_stock IS TABLE OF PLS_INTEGER INDEX BY VARCHAR2(20);
  v_stock t_stock;
  v_key   VARCHAR2(20);
BEGIN
  v_stock('pear') := 3;
  v_stock('apple') := 10;
  v_stock('apple') := v_stock('apple') + 1;
  v_key := v_stock.FIRST;
  WHILE v_key IS NOT NULL LOOP
    DBMS_OUTPUT.PUT_LINE(v_key || '=' || v_stock(v_key));
    v_key := v_stock.NEXT(v_key);
  END LOOP;
  DBMS_OUTPUT.PUT_LINE('has plum: ' || CASE WHEN v_stock.EXISTS('plum') THEN 'yes' ELSE 'no' END);
END;
/
```

```text
apple=11
pear=3
has plum: no

PL/SQL procedure successfully completed.
```

A "key → value" dictionary; the key is a string or `PLS_INTEGER`. `FIRST`/`NEXT` walk in key order.

## Nested table

```sql
DECLARE
  TYPE t_names IS TABLE OF VARCHAR2(10);
  v t_names := t_names('a', 'b', 'c');
BEGIN
  v.DELETE(2);
  DBMS_OUTPUT.PUT_LINE('count=' || v.COUNT || ' last=' || v.LAST);
  FOR i IN 1..v.LAST LOOP
    IF v.EXISTS(i) THEN DBMS_OUTPUT.PUT_LINE(i || ': ' || v(i)); END IF;
  END LOOP;
  v.EXTEND;
  v(v.LAST) := 'd';
  DBMS_OUTPUT.PUT_LINE('count=' || v.COUNT || ' last=' || v.LAST);
END;
/
```

```text
count=2 last=3
1: a
3: c
count=3 last=4

PL/SQL procedure successfully completed.
```

After `DELETE(2)` there is a hole in the indexes: a loop `1..v.LAST` must check `EXISTS`.

## What to remember

- A record is different fields, a collection one type
- Three kinds of collections
- Indexes can have holes
- Nested tables and `VARRAY`s need initialisation
- A schema type makes a collection visible to SQL
- Collections take PGA

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [PL/SQL Language Reference: Collections and Records](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-collections-and-records.html)
