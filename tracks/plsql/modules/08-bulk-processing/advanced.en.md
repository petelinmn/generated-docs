---
title: "Bulk processing: advanced theory"
lang: en
track: plsql
kind: module
doc: advanced
slug: 08-bulk-processing
part: 2
tags: [plsql, bulk-collect, forall, context-switch, save-exceptions, performance]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Bulk processing: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The `src` and `dst` tables from the basics:

```sql
CREATE TABLE src (id NUMBER PRIMARY KEY, amount NUMBER NOT NULL);
CREATE TABLE dst (id NUMBER PRIMARY KEY, amount NUMBER NOT NULL CHECK (amount >= 0));
INSERT INTO src SELECT level, MOD(level, 100) FROM dual CONNECT BY level <= 100000;
COMMIT;
```

## The `%NOTFOUND` trap

```sql
DECLARE
  CURSOR c_src IS SELECT id FROM src WHERE id <= 2500;
  TYPE t_ids IS TABLE OF src.id%TYPE;
  v_ids   t_ids;
  v_total PLS_INTEGER := 0;
BEGIN
  OPEN c_src;
  LOOP
    FETCH c_src BULK COLLECT INTO v_ids LIMIT 1000;
    EXIT WHEN c_src%NOTFOUND;  -- wrong: the last partial batch is lost
    v_total := v_total + v_ids.COUNT;
  END LOOP;
  CLOSE c_src;
  DBMS_OUTPUT.PUT_LINE('processed: ' || v_total || ' of 2500');
END;
/
```

```text
processed: 2000 of 2500

PL/SQL procedure successfully completed.
```

`%NOTFOUND` is true when a fetch returned fewer rows than `LIMIT`, together with a non-empty last batch. Exit with `EXIT WHEN v_ids.COUNT = 0` (as in the basic example).

## An empty result

```sql
DECLARE
  TYPE t_ids IS TABLE OF src.id%TYPE;
  v_ids t_ids;
BEGIN
  SELECT id BULK COLLECT INTO v_ids FROM src WHERE id < 0;
  DBMS_OUTPUT.PUT_LINE('no exception, count = ' || v_ids.COUNT);
  FORALL i IN 1..v_ids.COUNT
    DELETE FROM dst WHERE id = v_ids(i);
  DBMS_OUTPUT.PUT_LINE('rows deleted = ' || SQL%ROWCOUNT);
END;
/
```

```text
no exception, count = 0
rows deleted = 0

PL/SQL procedure successfully completed.
```

`BULK COLLECT` gives no `NO_DATA_FOUND`: check `COUNT`.

## An error in a batch

```sql
DECLARE
  TYPE t_num IS TABLE OF NUMBER;
  v_ids     t_num := t_num(1, 2, 3, 4, 5);
  v_amounts t_num := t_num(10, -1, 30, -2, 50);
BEGIN
  FORALL i IN 1..v_amounts.COUNT
    INSERT INTO dst VALUES (v_ids(i), v_amounts(i));
EXCEPTION
  WHEN OTHERS THEN
    DBMS_OUTPUT.PUT_LINE('stopped: ' || SQLCODE);
    FOR r IN (SELECT COUNT(*) AS n FROM dst) LOOP
      DBMS_OUTPUT.PUT_LINE('rows left in dst: ' || r.n);
    END LOOP;
    ROLLBACK;
END;
/
```

```text
stopped: -2290
rows left in dst: 1

PL/SQL procedure successfully completed.
```

Without `SAVE EXCEPTIONS` the first error ends `FORALL`. Changes of the successful iterations **stay** in the transaction until you roll back.

```sql
DECLARE
  TYPE t_num IS TABLE OF NUMBER;
  v_ids     t_num := t_num(1, 2, 3, 4, 5);
  v_amounts t_num := t_num(10, -1, 30, -2, 50);
  e_bulk EXCEPTION;
  PRAGMA EXCEPTION_INIT(e_bulk, -24381);
BEGIN
  FORALL i IN 1..v_amounts.COUNT SAVE EXCEPTIONS
    INSERT INTO dst VALUES (v_ids(i), v_amounts(i));
EXCEPTION
  WHEN e_bulk THEN
    FOR j IN 1..SQL%BULK_EXCEPTIONS.COUNT LOOP
      DBMS_OUTPUT.PUT_LINE('iteration ' || SQL%BULK_EXCEPTIONS(j).ERROR_INDEX
        || ': ORA-' || LPAD(SQL%BULK_EXCEPTIONS(j).ERROR_CODE, 5, '0'));
    END LOOP;
    FOR r IN (SELECT COUNT(*) AS n FROM dst) LOOP
      DBMS_OUTPUT.PUT_LINE('rows inserted: ' || r.n);
    END LOOP;
    ROLLBACK;
END;
/
```

```text
iteration 2: ORA-02290
iteration 4: ORA-02290
rows inserted: 3

PL/SQL procedure successfully completed.
```

`SAVE EXCEPTIONS` runs all iterations and raises ORA-24381 at the end; the numbers and codes are in `SQL%BULK_EXCEPTIONS`.

## Common mistakes

- `BULK COLLECT` of a whole large table without `LIMIT`.
- An ORA-24381 handler that does not record which rows failed.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [PL/SQL Language Reference: Bulk SQL and Bulk Binding](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-optimization-and-tuning.html)
- [PL/SQL Language Reference: FORALL Statement](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/FORALL-statement.html)
