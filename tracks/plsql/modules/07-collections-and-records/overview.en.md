---
title: "Collections and records"
lang: en
track: plsql
kind: module
doc: overview
slug: 07-collections-and-records
part: 2
levels: [1, 2, 3, 4]
tags: [plsql, collection, associative-array, nested-table, varray, record, multiset]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Collections and records

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A record groups fields of different types, a collection holds many elements of one type. There are three collections: an associative array (key → value, PL/SQL only), a nested table (can be a schema type and take part in SQL) and a `VARRAY` with a fixed limit. Indexes can be sparse, and access to a missing element is an error.

## Key ideas

- A record is different fields, a collection one type
- Three kinds of collections
- Indexes can have holes
- Nested tables and `VARRAY`s need initialisation
- A schema type makes a collection visible to SQL
- Collections take PGA

## Minimal example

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

## When you need this

- **Needed:** row buffers, dictionaries, passing lists.
- **Not needed:** anything a join in SQL expresses.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | records, associative arrays, nested tables |
| [2. Advanced](advanced.en.md) | `VARRAY`, errors, collections in SQL |
| [3. Expert](expert.en.md) | sets, copying, iterators |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: packages](../06-packages/overview.en.md)
- [Next module: bulk processing](../08-bulk-processing/overview.en.md)
- [Object types and pipelined functions](../13-object-types-and-pipelined/overview.en.md)
- [Oracle: tables and data types](../../../oracle/modules/02-tables-and-data-types/overview.en.md)
- [Track glossary](../../glossary.en.md)
