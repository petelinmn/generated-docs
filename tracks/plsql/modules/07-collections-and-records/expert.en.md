---
title: "Collections and records: expert theory"
lang: en
track: plsql
kind: module
doc: expert
slug: 07-collections-and-records
part: 2
tags: [plsql, collection, associative-array, nested-table, varray, record, multiset]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Collections and records: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Set operations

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

```text
union: 1 2 2 3 2 3 4
union distinct: 1 2 3 4
intersect: 2 3
except: 1 2
set: 1 2 3
equal regardless of order

PL/SQL procedure successfully completed.
```

`MULTISET` operations and comparison of nested tables ignore order. They need a nested table type.

## Assignment copies

```sql
DECLARE
  TYPE t IS TABLE OF NUMBER;
  a t := t(1, 2);
  b t;
BEGIN
  b := a;
  b(1) := 100;
  DBMS_OUTPUT.PUT_LINE(a(1) || ' ' || b(1));
END;
/
```

```text
1 100

PL/SQL procedure successfully completed.
```

Collections are passed by value: a big collection in an `IN OUT` parameter is copied, `NOCOPY` helps. Collection memory comes from the PGA.

## Iterators of 21c+

```sql
DECLARE
  TYPE t IS TABLE OF PLS_INTEGER INDEX BY PLS_INTEGER;
  v t := t(10 => 1, 20 => 2);
BEGIN
  FOR i IN INDICES OF v LOOP
    DBMS_OUTPUT.PUT_LINE('index ' || i);
  END LOOP;
  FOR x IN VALUES OF v LOOP
    DBMS_OUTPUT.PUT_LINE('value ' || x);
  END LOOP;
END;
/
```

```text
index 10
index 20
value 1
value 2

PL/SQL procedure successfully completed.
```

`INDICES OF` and `VALUES OF` walk sparse collections without `FIRST`/`NEXT`.

## Reference

| Property | Associative array | Nested table | `VARRAY` |
|---|---|---|---|
| Key | `PLS_INTEGER` or string | 1, 2, … | 1, 2, … |
| Initialisation | not needed | constructor | constructor |
| Holes | yes | after `DELETE` | no |
| Schema type and table column | no | yes | yes |
| Limit | no | no | set |

| Method | Action |
|---|---|
| `COUNT`, `FIRST`, `LAST`, `PRIOR`, `NEXT` | navigation |
| `EXISTS(i)` | whether the element exists |
| `EXTEND(n)`, `TRIM(n)` | change size (not for associative) |
| `DELETE`, `DELETE(i)`, `DELETE(a, b)` | delete |
| `LIMIT` | `VARRAY` limit |

| Record | Declaration |
|---|---|
| by a table row | `r tab%ROWTYPE` |
| your own | `TYPE t IS RECORD (…)` |
| insert and update | `INSERT INTO tab VALUES r`, `UPDATE tab SET ROW = r` |

## Gotchas

### Gotcha 1. A sparse collection and a `1..COUNT` loop

It skips the last elements or fails with `NO_DATA_FOUND`.

### Gotcha 2. A `NULL` collection

An uninitialised nested table: `EXTEND` raises `COLLECTION_IS_NULL`.

### Gotcha 3. `MULTISET UNION` keeps duplicates

A union without repeats needs `DISTINCT`.

## Code review checklist

- [ ] The collection type fits the task: dictionary, list, bounded list
- [ ] The walk accounts for holes
- [ ] Collections are initialised
- [ ] The size is bounded: a collection does not load a whole table into the PGA
- [ ] Large parameters with `NOCOPY` are justified
- [ ] Lists go to SQL through a schema type

## Interview questions

**1. The three kinds of collections?**

<details><summary>Answer</summary>

Associative array, nested table, `VARRAY`.

</details>

**2. Which can be stored in a table?**

<details><summary>Answer</summary>

Nested table and `VARRAY` with a schema type.

</details>

**3. Which needs no initialisation?**

<details><summary>Answer</summary>

The associative array.

</details>

**4. How to check that an element exists?**

<details><summary>Answer</summary>

`EXISTS(i)`.

</details>

**5. Trick: what does `v_a(1)` give for an empty associative array?**

<details><summary>Answer</summary>

`NO_DATA_FOUND`.

</details>

**6. What does `DELETE(2)` do to a nested table?**

<details><summary>Answer</summary>

Leaves a hole, `COUNT` decreases.

</details>

**7. How to pass a list to `IN`?**

<details><summary>Answer</summary>

A schema type and `TABLE(…)` or `MEMBER OF`.

</details>

**8. Where do collections live?**

<details><summary>Answer</summary>

In the PGA of the session.

</details>

**9. How does a record differ from an object?**

<details><summary>Answer</summary>

No methods or inheritance, only fields.

</details>

**10. Can nested tables be compared?**

<details><summary>Answer</summary>

Yes, for equality, ignoring order.

</details>

## Cheat sheet

```text
assoc array: key->value, PL/SQL only
nested table: list, can be a schema type
VARRAY(n): bounded list
EXISTS before access; sparse -> FIRST/NEXT or INDICES OF
TABLE(coll) uses a collection in SQL
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [PL/SQL Language Reference: Collections and Records](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-collections-and-records.html)
