---
title: "Bulk processing: basics"
lang: en
track: plsql
kind: module
doc: basics
slug: 08-bulk-processing
part: 2
tags: [plsql, bulk-collect, forall, context-switch, save-exceptions, performance]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Bulk processing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Collections and records](../07-collections-and-records/basics.en.md), [Cursors](../03-cursors/basics.en.md) · **Time:** ~3 h

The module is about `BULK COLLECT`, `FORALL` and errors in batches. The output is copied from a run in SQL\*Plus on Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) in a separate empty schema. The blocks run in order in one session: each one uses the objects of the previous ones.

## Sample data

```sql
CREATE TABLE src (id NUMBER PRIMARY KEY, amount NUMBER NOT NULL);
CREATE TABLE dst (id NUMBER PRIMARY KEY, amount NUMBER NOT NULL CHECK (amount >= 0));
INSERT INTO src SELECT level, MOD(level, 100) FROM dual CONNECT BY level <= 100000;
COMMIT;
```

```text
Table created.

Table created.

100000 rows created.

Commit complete.
```

## Row by row

```sql
DECLARE
  v_start PLS_INTEGER := DBMS_UTILITY.GET_TIME;
BEGIN
  FOR r IN (SELECT id, amount FROM src) LOOP
    INSERT INTO dst VALUES (r.id, r.amount);
  END LOOP;
  DBMS_OUTPUT.PUT_LINE('row by row: ' || (DBMS_UTILITY.GET_TIME - v_start) / 100 || ' s');
  ROLLBACK;
END;
/
```

```text
row by row: 1.05 s

PL/SQL procedure successfully completed.
```

## In batches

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

The same work took several times less. `LIMIT` bounds the batch so that the collection does not take all the memory of the session (PGA).

## With one statement

```sql
DECLARE
  v_start PLS_INTEGER := DBMS_UTILITY.GET_TIME;
BEGIN
  INSERT INTO dst SELECT id, amount FROM src;
  DBMS_OUTPUT.PUT_LINE('one SQL statement: ' || (DBMS_UTILITY.GET_TIME - v_start) / 100 || ' s');
  ROLLBACK;
END;
/
```

```text
one SQL statement: .06 s

PL/SQL procedure successfully completed.
```

The rule of choice: **SQL first**, then `BULK COLLECT` + `FORALL`, and only then a row-by-row loop.

## What to remember

- Engine switches cost time
- SQL first
- `BULK COLLECT` always with `LIMIT`
- Exit on `COUNT = 0`
- `FORALL` is one DML
- `SAVE EXCEPTIONS` collects errors

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [PL/SQL Language Reference: Bulk SQL and Bulk Binding](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-optimization-and-tuning.html)
- [PL/SQL Language Reference: FORALL Statement](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/FORALL-statement.html)
