---
title: "Bulk processing: expert theory"
lang: en
track: plsql
kind: module
doc: expert
slug: 08-bulk-processing
part: 2
tags: [plsql, bulk-collect, forall, context-switch, save-exceptions, performance]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Bulk processing: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Counters and `RETURNING`

```sql
INSERT INTO dst SELECT id, amount FROM src WHERE id <= 300;
DECLARE
  TYPE t_num IS TABLE OF NUMBER;
  v_amounts t_num := t_num(1, 2, 500);
  v_changed t_num;
BEGIN
  FORALL i IN 1..v_amounts.COUNT
    UPDATE dst SET amount = amount + 1000 WHERE amount = v_amounts(i)
    RETURNING id BULK COLLECT INTO v_changed;
  FOR i IN 1..v_amounts.COUNT LOOP
    DBMS_OUTPUT.PUT_LINE('value ' || v_amounts(i) || ': ' || SQL%BULK_ROWCOUNT(i) || ' rows');
  END LOOP;
  DBMS_OUTPUT.PUT_LINE('ids returned: ' || v_changed.COUNT);
  ROLLBACK;
END;
/
```

```text
300 rows created.

value 1: 3 rows
value 2: 3 rows
value 500: 0 rows
ids returned: 6

PL/SQL procedure successfully completed.
```

`SQL%BULK_ROWCOUNT(i)` is the rows of each iteration, `RETURNING … BULK COLLECT` collects values of the changed rows.

## Sparse collections

```sql
DECLARE
  TYPE t_num IS TABLE OF NUMBER;
  v_ids t_num := t_num(1, 2, 3, 4);
BEGIN
  v_ids.DELETE(2);
  FORALL i IN 1..v_ids.LAST
    INSERT INTO dst VALUES (v_ids(i), 0);
EXCEPTION
  WHEN OTHERS THEN
    DBMS_OUTPUT.PUT_LINE(SUBSTR(SQLERRM, 1, 100));
    ROLLBACK;
END;
/
```

```text
ORA-22160: element at index [2] does not exist

PL/SQL procedure successfully completed.
```

```sql
DECLARE
  TYPE t_num IS TABLE OF NUMBER;
  v_ids t_num := t_num(1, 2, 3, 4);
BEGIN
  v_ids.DELETE(2);
  FORALL i IN INDICES OF v_ids
    INSERT INTO dst VALUES (v_ids(i), 0);
  DBMS_OUTPUT.PUT_LINE('inserted: ' || SQL%ROWCOUNT);
  ROLLBACK;
END;
/
```

```text
inserted: 3

PL/SQL procedure successfully completed.
```

The range `1..LAST` needs every index. `INDICES OF` takes the existing ones, `VALUES OF` takes indexes from another collection.

## What the engine does

In `FORALL` PL/SQL passes SQL an array of bind values, and one cursor runs many times without returning between rows. That is why `FORALL` allows only **one** DML statement (or `EXECUTE IMMEDIATE`, `MERGE`), and the loop variable cannot be used other than to index collections. An ordinary `FOR r IN (SELECT …)` is already fetched in batches of 100 by the PL/SQL optimiser; DML inside it does not become batched.

## Reference

| Construct | What it does |
|---|---|
| `SELECT … BULK COLLECT INTO` | all rows into a collection |
| `FETCH … BULK COLLECT INTO … LIMIT n` | batches of `n` |
| `FORALL i IN a..b` | DML for a range |
| `FORALL i IN INDICES OF c` | over the existing indexes |
| `FORALL i IN VALUES OF c` | over the values of an index collection |
| `SAVE EXCEPTIONS` | do not stop on an error |
| `SQL%BULK_ROWCOUNT(i)` | rows of an iteration |
| `SQL%BULK_EXCEPTIONS` | `ERROR_INDEX`, `ERROR_CODE` |

| `LIMIT` size | Usually |
|---|---|
| 100–1000 | a sensible start |
| more | memory grows, the gain is small |

## Gotchas

### Gotcha 1. `EXIT WHEN %NOTFOUND` after a batch

The last partial batch is lost (example above).

### Gotcha 2. Partial execution

After an error without `SAVE EXCEPTIONS` the successful iterations are not undone by themselves if the exception is caught.

### Gotcha 3. `ERROR_CODE` is positive

`SQL%BULK_EXCEPTIONS(j).ERROR_CODE` holds 2290, not -2290.

## Code review checklist

- [ ] Cannot it be replaced with one SQL statement
- [ ] `FETCH BULK COLLECT` has a `LIMIT`
- [ ] The exit is on `COUNT = 0`
- [ ] Batch errors are processed via `SQL%BULK_EXCEPTIONS`
- [ ] No `COMMIT` inside the loop without a reason
- [ ] An empty collection is handled

## Code review example 1: a row-by-row load with commits

Bad code: `INSERT` in a `FOR` loop and `COMMIT` after every row.

```sql
BEGIN
  FOR r IN (SELECT id, amount FROM src) LOOP
    INSERT INTO dst VALUES (r.id, r.amount);
    COMMIT;
  END LOOP;
END;
/
```

Reviewer remarks: an engine switch and a commit per row; on an error in the middle part of the data is already committed and a rerun fails on duplicates.

The fix is one statement:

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

## Interview questions

**1. What is a context switch?**

<details><summary>Answer</summary>

Passing control between the PL/SQL and SQL engines.

</details>

**2. `BULK COLLECT` against a `FOR` loop?**

<details><summary>Answer</summary>

An explicit `BULK COLLECT` controls the batch; a cursor `FOR` already fetches by 100.

</details>

**3. Why `LIMIT`?**

<details><summary>Answer</summary>

To bound memory.

</details>

**4. What does `FORALL` do?**

<details><summary>Answer</summary>

Runs DML for many values in one call.

</details>

**5. Trick: is it a loop?**

<details><summary>Answer</summary>

No: it holds exactly one statement, arbitrary code is impossible.

</details>

**6. What happens on an error without `SAVE EXCEPTIONS`?**

<details><summary>Answer</summary>

Execution stops; earlier iterations stay in the transaction.

</details>

**7. Where are the error codes of a batch?**

<details><summary>Answer</summary>

`SQL%BULK_EXCEPTIONS`.

</details>

**8. `BULK COLLECT` with no rows?**

<details><summary>Answer</summary>

An empty collection, no exception.

</details>

**9. When is PL/SQL not needed?**

<details><summary>Answer</summary>

When `INSERT … SELECT`, `MERGE`, `UPDATE` are enough.

</details>

**10. How to process a sparse collection?**

<details><summary>Answer</summary>

`INDICES OF`.

</details>

## Cheat sheet

```text
SQL first
FETCH c BULK COLLECT INTO v LIMIT 1000;
EXIT WHEN v.COUNT = 0;
FORALL i IN 1..v.COUNT SAVE EXCEPTIONS ...
ORA-24381 -> SQL%BULK_EXCEPTIONS
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [PL/SQL Language Reference: Bulk SQL and Bulk Binding](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-optimization-and-tuning.html)
- [PL/SQL Language Reference: FORALL Statement](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/FORALL-statement.html)
