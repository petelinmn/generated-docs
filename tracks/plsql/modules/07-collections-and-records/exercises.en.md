---
title: "Exercises: collections and records"
lang: en
track: plsql
kind: module
doc: exercises
slug: 07-collections-and-records
part: 2
tags: [plsql, collection, associative-array, nested-table, varray, record, multiset]
status: draft
updated: 2026-12-16
---

# Exercises: collections and records

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. A stock dictionary

Keep stock by name and print it alphabetically.

<details><summary>Hint</summary>

An associative array.

</details>

<details><summary>Solution</summary>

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

</details>

## 2. A list into a query

Select employees by a list of ids from a collection.

<details><summary>Hint</summary>

`CREATE TYPE` and `TABLE`.

</details>

<details><summary>Solution</summary>

```sql
CREATE OR REPLACE TYPE t_ids AS TABLE OF NUMBER;
/
DECLARE
  v_ids t_ids := t_ids(2, 1);
BEGIN
  FOR r IN (SELECT e.name FROM emp e JOIN TABLE(v_ids) x ON x.COLUMN_VALUE = e.id ORDER BY e.name) LOOP
    DBMS_OUTPUT.PUT_LINE(r.name);
  END LOOP;
  FOR r IN (SELECT name FROM emp WHERE id MEMBER OF v_ids AND dept = 'dev') LOOP
    DBMS_OUTPUT.PUT_LINE('member: ' || r.name);
  END LOOP;
END;
/
```

</details>

## 3. Sets

Find the intersection and difference of two lists.

<details><summary>Hint</summary>

`MULTISET`.

</details>

<details><summary>Solution</summary>

```sql
DECLARE
  a t_ids := t_ids(1, 2, 2, 3);
  b t_ids := t_ids(2, 3, 4);
  PROCEDURE show(p_title VARCHAR2, p t_ids) IS
    s VARCHAR2(100);
  BEGIN
    FOR i IN 1..p.COUNT LOOP s := s || p(i) || ' '; END LOOP;
    DBMS_OUTPUT.PUT_LINE(p_title || ': ' || s);
  END;
BEGIN
  show('union', a MULTISET UNION b);
  show('union distinct', a MULTISET UNION DISTINCT b);
  show('intersect', a MULTISET INTERSECT b);
  show('except', a MULTISET EXCEPT b);
  show('set', SET(a));
  DBMS_OUTPUT.PUT_LINE(CASE WHEN t_ids(1,2) = t_ids(2,1) THEN 'equal regardless of order' ELSE 'different' END);
END;
/
```

</details>
