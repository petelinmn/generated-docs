---
title: "Bulk processing"
lang: en
track: plsql
kind: module
doc: overview
slug: 08-bulk-processing
part: 2
levels: [1, 2, 3, 4]
tags: [plsql, bulk-collect, forall, context-switch, save-exceptions, performance]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Bulk processing

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Every SQL statement inside PL/SQL is a switch between the PL/SQL and SQL engines. A loop over rows makes thousands of them. `BULK COLLECT` reads rows into a collection in batches, `FORALL` sends DML for a whole batch in one switch. And if the work can be written as one SQL statement, that is faster than both.

## Key ideas

- Engine switches cost time
- SQL first
- `BULK COLLECT` always with `LIMIT`
- Exit on `COUNT = 0`
- `FORALL` is one DML
- `SAVE EXCEPTIONS` collects errors

## Minimal example

```sql
CREATE TABLE src (id NUMBER PRIMARY KEY, amount NUMBER NOT NULL);
CREATE TABLE dst (id NUMBER PRIMARY KEY, amount NUMBER NOT NULL CHECK (amount >= 0));
INSERT INTO src SELECT level, MOD(level, 100) FROM dual CONNECT BY level <= 100000;
COMMIT;
```

```sql
DECLARE
  CURSOR c_src IS SELECT id, amount FROM src;
  TYPE t_rows IS TABLE OF c_src%ROWTYPE;
  v_rows  t_rows;
  v_start PLS_INTEGER := DBMS_UTILITY.GET_TIME;
BEGIN
  OPEN c_src;
  LOOP
    FETCH c_src BULK COLLECT INTO v_rows LIMIT 1000;
    EXIT WHEN v_rows.COUNT = 0;
    FORALL i IN 1..v_rows.COUNT
      INSERT INTO dst VALUES v_rows(i);
  END LOOP;
  CLOSE c_src;
  DBMS_OUTPUT.PUT_LINE('bulk: ' || (DBMS_UTILITY.GET_TIME - v_start) / 100 || ' s');
  ROLLBACK;
END;
/
```

```text
bulk: .09 s

PL/SQL procedure successfully completed.
```

## When you need this

- **Needed:** thousands of rows with PL/SQL logic between reading and writing.
- **Not needed:** if one SQL statement is enough.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | row by row, batches, one statement |
| [2. Advanced](advanced.en.md) | `LIMIT` traps, batch errors |
| [3. Expert](expert.en.md) | counters, sparse collections, internals |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: collections and records](../07-collections-and-records/overview.en.md)
- [Next module: triggers](../09-triggers/overview.en.md)
- [PL/SQL performance](../12-performance/overview.en.md)
- [Entity Framework Core: bulk operations](../../../entity-framework-core/overview.en.md)
- [Track glossary](../../glossary.en.md)
