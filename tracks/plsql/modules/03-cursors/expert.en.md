---
title: "Cursors: expert theory"
lang: en
track: plsql
kind: module
doc: expert
slug: 03-cursors
part: 1
tags: [plsql, cursor, cursor-for-loop, ref-cursor, for-update, open-cursors, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Cursors: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Array fetching

```sql
CREATE TABLE t (id NUMBER);
INSERT INTO t SELECT level FROM dual CONNECT BY level <= 1000;
COMMIT;
```

```text
Table created.

1000 rows created.

Commit complete.
```

```sql
DECLARE
  v_n NUMBER := 0;
  v_id NUMBER;
  CURSOR c IS SELECT id FROM t open_fetch_q;
BEGIN
  FOR r IN (SELECT id FROM t for_loop_q) LOOP
    v_n := v_n + 1;
  END LOOP;
  OPEN c;
  LOOP
    FETCH c INTO v_id;
    EXIT WHEN c%NOTFOUND;
  END LOOP;
  CLOSE c;
END;
/
SELECT sql_text, executions, fetches, rows_processed FROM v$sql
WHERE (sql_text LIKE 'SELECT ID FROM T FOR%' OR sql_text LIKE 'SELECT ID FROM T OPEN%')
  AND parsing_schema_name = 'LEARN'
ORDER BY 1;
```

```text
PL/SQL procedure successfully completed.

SQL_TEXT                         EXECUTIONS    FETCHES ROWS_PROCESSED
-------------------------------- ---------- ---------- --------------
SELECT ID FROM T FOR_LOOP_Q               1         11           1000
SELECT ID FROM T OPEN_FETCH_Q             1       1001           1000
```

For a thousand rows the `FOR` loop made 11 fetch calls and `OPEN`/`FETCH` made 1001: with `PLSQL_OPTIMIZE_LEVEL` 2 (the default) the compiler reads 100 rows at a time in a `FOR` loop. Changes inside the loop still go one by one; `FORALL` exists for them.

## The limit of open cursors

```sql
DECLARE
  v_opened PLS_INTEGER := 0;
  PROCEDURE open_one IS
    v_rc SYS_REFCURSOR;
  BEGIN
    OPEN v_rc FOR SELECT id FROM t;
    v_opened := v_opened + 1;
    open_one;  -- the outer cursors are still open
  END;
BEGIN
  open_one;
EXCEPTION WHEN OTHERS THEN
  DBMS_OUTPUT.PUT_LINE(SUBSTR(SQLERRM, 1, 44));
  DBMS_OUTPUT.PUT_LINE('opened before the error: ' || v_opened);
END;
/
```

```text
ORA-01000: maximum open cursors for session
opened before the error: 297

PL/SQL procedure successfully completed.
```

Every unclosed cursor takes session memory; the limit is set by `OPEN_CURSORS` (300 on this server). ORA-01000 in an application almost always means a leak: a cursor or statement is not closed.

## Reference

| Kind | Declaration | Who opens and closes |
|---|---|---|
| implicit | any DML, `SELECT INTO` | Oracle |
| loop over a query | `FOR r IN (SELECT …)` | the loop |
| loop over a cursor | `FOR r IN c(p)` | the loop |
| explicit | `CURSOR c(p type) IS SELECT …` | you |
| cursor variable | `v SYS_REFCURSOR; OPEN v FOR …` | the opener and the reader |

| Error | Cause |
|---|---|
| ORA-01001 `INVALID_CURSOR` | `FETCH` or `CLOSE` of a cursor that is not open |
| ORA-06511 `CURSOR_ALREADY_OPEN` | a second `OPEN` |
| ORA-01000 | `OPEN_CURSORS` exceeded |
| ORA-01002 | fetch out of sequence, for example after a `COMMIT` with `FOR UPDATE` |

Attribute values in edge cases:

```sql
DECLARE
  CURSOR c IS SELECT id FROM t WHERE id <= 2;
BEGIN
  OPEN c;
  DBMS_OUTPUT.PUT_LINE(CASE WHEN c%NOTFOUND IS NULL THEN 'before the first fetch %NOTFOUND is NULL' END);
  CLOSE c;
END;
/
```

```text
before the first fetch %NOTFOUND is NULL

PL/SQL procedure successfully completed.
```

```sql
BEGIN
  FOR r IN (SELECT id FROM t WHERE id <= 3) LOOP
    NULL;
  END LOOP;
  DBMS_OUTPUT.PUT_LINE('SQL%ROWCOUNT after loop: ' || NVL(TO_CHAR(SQL%ROWCOUNT), 'NULL'));
  UPDATE t SET id = id WHERE id <= 3;
  COMMIT;
  DBMS_OUTPUT.PUT_LINE('after commit: ' || SQL%ROWCOUNT);
END;
/
```

```text
SQL%ROWCOUNT after loop: NULL
after commit: 0

PL/SQL procedure successfully completed.
```

## Gotchas

### Gotcha 1. `%NOTFOUND` is `NULL` before the first fetch

From the reference: an `EXIT WHEN c%NOTFOUND` placed before `FETCH` does not leave the loop on the first pass and reports no error.

### Gotcha 2. `SQL%ROWCOUNT` does not describe an explicit loop

After a `FOR` loop over a query it is `NULL`, after `COMMIT` it is 0. Count the rows yourself or read the counter right after the DML.

### Gotcha 3. The last row is processed twice

When the processing stands between `FETCH` and `EXIT WHEN` (review example 1).

## Code review checklist

- [ ] There is no loop where one SQL statement is enough
- [ ] Plain reading uses a `FOR` loop, not `OPEN`/`FETCH`
- [ ] An explicit cursor is closed on every path, exceptions included
- [ ] `EXIT WHEN` stands right after `FETCH`
- [ ] No `COMMIT` inside a cursor loop
- [ ] For a returned `REF CURSOR` it is clear who closes it

## Code review example 1: processing before checking `%NOTFOUND`

Bad code (table `item` with prices 10 and 20):

```sql
CREATE TABLE item (id NUMBER PRIMARY KEY, price NUMBER(8,2));
INSERT INTO item VALUES (1, 10);
INSERT INTO item VALUES (2, 20);
COMMIT;
DECLARE
  CURSOR c IS SELECT id, price FROM item ORDER BY id;
  r c%ROWTYPE;
  v_total NUMBER := 0;
BEGIN
  OPEN c;
  LOOP
    FETCH c INTO r;
    v_total := v_total + r.price;
    EXIT WHEN c%NOTFOUND;
  END LOOP;
  CLOSE c;
  DBMS_OUTPUT.PUT_LINE('total=' || v_total);
END;
/
```

```text
Table created.

1 row created.

1 row created.

Commit complete.

total=50

PL/SQL procedure successfully completed.
```

Comments: the sum is 50 instead of 30, the last row is counted twice; the whole loop is replaced by an aggregate.

Fixed code:

```sql
DECLARE
  v_total NUMBER;
BEGIN
  SELECT COALESCE(SUM(price), 0) INTO v_total FROM item;
  DBMS_OUTPUT.PUT_LINE('total=' || v_total);
END;
/
```

```text
total=30

PL/SQL procedure successfully completed.
```

## Code review example 2: row-by-row `UPDATE` with `COMMIT`

Bad code:

```sql
BEGIN
  FOR r IN (SELECT id FROM item) LOOP
    UPDATE item SET price = price * 1.1 WHERE id = r.id;
    COMMIT;
  END LOOP;
END;
/
SELECT id, price FROM item ORDER BY id;
```

```text
PL/SQL procedure successfully completed.

        ID      PRICE
---------- ----------
         1         11
         2         22
```

Comments: a context switch on every row; a `COMMIT` in the loop means a failure halfway leaves half of the prices raised, and a long fetch risks ORA-01555.

Fixed code:

```sql
UPDATE item SET price = price * 1.1;
SELECT id, price FROM item ORDER BY id;
ROLLBACK;
```

```text
2 rows updated.

        ID      PRICE
---------- ----------
         1       12.1
         2       24.2

Rollback complete.
```

## Interview questions

**1. Explicit or implicit cursor?**

<details><summary>Answer</summary>

An explicit one is declared and managed by the code; an implicit one is created by Oracle for every SQL statement.

</details>

**2. Why is a `FOR` loop usually better?**

<details><summary>Answer</summary>

Shorter, never forgets `CLOSE`, reads 100 rows at a time.

</details>

**3. What is a `REF CURSOR`?**

<details><summary>Answer</summary>

A variable referring to an open cursor; it lets a result be returned.

</details>

**4. How does `SYS_REFCURSOR` differ from your own `REF CURSOR` type?**

<details><summary>Answer</summary>

It is a ready weakly typed type; your own type with `RETURN` checks the row shape at compilation.

</details>

**5. Does a cursor see changes made after `OPEN`?**

<details><summary>Answer</summary>

No, the result corresponds to the moment of opening.

</details>

**6. What does `WHERE CURRENT OF` do?**

<details><summary>Answer</summary>

Changes the row just fetched by a `FOR UPDATE` cursor.

</details>

**7. Trick: what is `c%NOTFOUND` before the first `FETCH`?**

<details><summary>Answer</summary>

`NULL`.

</details>

**8. Where does ORA-01000 come from?**

<details><summary>Answer</summary>

Cursors are not closed.

</details>

**9. Which is faster: a loop with `UPDATE` or a single `UPDATE`?**

<details><summary>Answer</summary>

A single statement: no context switch per row.

</details>

**10. Can you `COMMIT` inside a `FOR UPDATE` cursor loop?**

<details><summary>Answer</summary>

No: the next `FETCH` raises ORA-01002.

</details>

## Cheat sheet

```text
FOR r IN (SELECT ...) LOOP ... END LOOP;   -- default choice
OPEN -> FETCH -> EXIT WHEN %NOTFOUND -> CLOSE
FOR UPDATE + WHERE CURRENT OF
SYS_REFCURSOR returns a result set
one SQL statement beats a loop
no COMMIT inside the loop
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [PL/SQL Language Reference: Static SQL (cursors)](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/static-sql.html)
- [PL/SQL Language Reference: Processing Query Result Sets](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/processing-query-result-sets.html)
- [PL/SQL Language Reference: Cursor Variables](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/cursor-variables.html)
- [Database Reference: OPEN_CURSORS](https://docs.oracle.com/en/database/oracle/oracle-database/26/refrn/OPEN_CURSORS.html)
- [Database Reference: PLSQL_OPTIMIZE_LEVEL](https://docs.oracle.com/en/database/oracle/oracle-database/26/refrn/PLSQL_OPTIMIZE_LEVEL.html)
