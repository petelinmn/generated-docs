---
title: "Dynamic SQL: expert theory"
lang: en
track: plsql
kind: module
doc: expert
slug: 10-dynamic-sql
part: 2
tags: [plsql, dynamic-sql, execute-immediate, dbms-sql, sql-injection, bind-variable, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Dynamic SQL: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Cursors and parsing

```sql
DECLARE
  v_n NUMBER;
BEGIN
  FOR i IN 1..100 LOOP
    EXECUTE IMMEDIATE 'SELECT /* lit */ COUNT(*) FROM users_t WHERE id = ' || i INTO v_n;
    EXECUTE IMMEDIATE 'SELECT /* bnd */ COUNT(*) FROM users_t WHERE id = :id' INTO v_n USING i;
  END LOOP;
  FOR r IN (SELECT REGEXP_SUBSTR(sql_text, 'lit|bnd') AS kind, COUNT(*) AS cursors
            FROM v$sql
            WHERE sql_text LIKE 'SELECT /* lit */%' OR sql_text LIKE 'SELECT /* bnd */%'
            GROUP BY REGEXP_SUBSTR(sql_text, 'lit|bnd') ORDER BY 1) LOOP
    DBMS_OUTPUT.PUT_LINE(r.kind || ': ' || r.cursors || ' cursors');
  END LOOP;
END;
/
```

```text
bnd: 1 cursors
lit: 100 cursors

PL/SQL procedure successfully completed.
```

Literals gave a hundred different cursors and hard parses, the bind variable one.

## `DBMS_SQL`: unknown columns

```sql
DECLARE
  v_cur   INTEGER := DBMS_SQL.OPEN_CURSOR;
  v_cols  DBMS_SQL.DESC_TAB;
  v_count INTEGER;
  v_value VARCHAR2(100);
  v_line  VARCHAR2(200);
  v_rc    INTEGER;
BEGIN
  DBMS_SQL.PARSE(v_cur, 'SELECT * FROM users_t ORDER BY id', DBMS_SQL.NATIVE);
  DBMS_SQL.DESCRIBE_COLUMNS(v_cur, v_count, v_cols);
  FOR i IN 1..v_count LOOP
    DBMS_SQL.DEFINE_COLUMN(v_cur, i, v_value, 100);
    v_line := v_line || v_cols(i).col_name || ' ';
  END LOOP;
  DBMS_OUTPUT.PUT_LINE(v_line);
  v_rc := DBMS_SQL.EXECUTE(v_cur);
  WHILE DBMS_SQL.FETCH_ROWS(v_cur) > 0 LOOP
    v_line := NULL;
    FOR i IN 1..v_count LOOP
      DBMS_SQL.COLUMN_VALUE(v_cur, i, v_value);
      v_line := v_line || v_value || ' ';
    END LOOP;
    DBMS_OUTPUT.PUT_LINE(v_line);
  END LOOP;
  DBMS_SQL.CLOSE_CURSOR(v_cur);
END;
/
```

```text
ID LOGIN SECRET
1 ann alpha
2 bob bravo

PL/SQL procedure successfully completed.
```

`DBMS_SQL` is needed when the number or types of columns and parameters are not known in advance. `DBMS_SQL.TO_REFCURSOR` and `TO_CURSOR_NUMBER` convert a cursor between the two forms.

## Privileges

Dynamic SQL is parsed at run time. In a definer's rights procedure roles are not in effect: direct grants are needed, and everything runs with the owner's privileges, so an injection in such a procedure is especially dangerous. `AUTHID CURRENT_USER` runs with the caller's privileges.

DDL in PL/SQL commits the transaction implicitly.

## Reference

| Task | Means |
|---|---|
| one statement, known parameters | `EXECUTE IMMEDIATE` |
| many rows | `OPEN cur FOR … USING`, `BULK COLLECT INTO` |
| bulk DML | `FORALL` + `EXECUTE IMMEDIATE` |
| unknown columns | `DBMS_SQL` |

| `DBMS_ASSERT` | Checks |
|---|---|
| `SIMPLE_SQL_NAME` | a simple name |
| `QUALIFIED_SQL_NAME` | a name with qualifiers |
| `SQL_OBJECT_NAME` | the object exists |
| `SCHEMA_NAME` | the schema exists |
| `ENQUOTE_NAME` | wraps in double quotes |
| `ENQUOTE_LITERAL` | wraps in apostrophes |

| What | How |
|---|---|
| a value | a bind variable |
| an object name | whitelist + `DBMS_ASSERT` |
| `ASC`/`DESC`, an operator | a choice from a list in code |

## Gotchas

### Gotcha 1. A repeated parameter name

In dynamic SQL binding is positional: every occurrence needs a value. In a dynamic PL/SQL block a name is bound once.

### Gotcha 2. No dependencies

Dropping or changing a table does not invalidate the procedure: the error shows up at run time.

### Gotcha 3. DDL commits the transaction

`EXECUTE IMMEDIATE 'CREATE …'` performs an implicit `COMMIT`.

## Code review checklist

- [ ] Values only through `USING`
- [ ] Object names are from a whitelist and checked
- [ ] No concatenation of dates and numbers
- [ ] Dynamic SQL is really needed
- [ ] Privileges and `AUTHID` are considered
- [ ] The statement text can be logged without secrets

## Code review example 1: a search with a concatenated condition

Bad code:

```sql
CREATE OR REPLACE PROCEDURE find_user(p_login VARCHAR2) IS
  v_cur SYS_REFCURSOR;
  v_row users_t%ROWTYPE;
BEGIN
  OPEN v_cur FOR 'SELECT * FROM users_t WHERE login = ''' || p_login || '''';
  LOOP
    FETCH v_cur INTO v_row;
    EXIT WHEN v_cur%NOTFOUND;
    DBMS_OUTPUT.PUT_LINE(v_row.login || ' / ' || v_row.secret);
  END LOOP;
  CLOSE v_cur;
END;
/
EXEC find_user('ann')
PROMPT -- malicious input:
EXEC find_user('x'' OR ''1''=''1')
```

Reviewer remarks: the input is inserted into the statement text; a secret is printed; the cursor is not closed on an exception; every login is a new cursor.

The fix is binding (and here dynamic SQL is not needed at all, static is enough):

```sql
CREATE OR REPLACE PROCEDURE find_user(p_login VARCHAR2) IS
  v_cur SYS_REFCURSOR;
  v_row users_t%ROWTYPE;
  v_n   PLS_INTEGER := 0;
BEGIN
  OPEN v_cur FOR 'SELECT * FROM users_t WHERE login = :login' USING p_login;
  LOOP
    FETCH v_cur INTO v_row;
    EXIT WHEN v_cur%NOTFOUND;
    v_n := v_n + 1;
  END LOOP;
  CLOSE v_cur;
  DBMS_OUTPUT.PUT_LINE('rows found: ' || v_n);
END;
/
EXEC find_user('ann')
EXEC find_user('x'' OR ''1''=''1')
```

```text
Procedure created.

rows found: 1

PL/SQL procedure successfully completed.

rows found: 0

PL/SQL procedure successfully completed.
```

## Interview questions

**1. When is dynamic SQL needed?**

<details><summary>Answer</summary>

DDL, variable names, a variable set of conditions.

</details>

**2. `EXECUTE IMMEDIATE` against `DBMS_SQL`?**

<details><summary>Answer</summary>

Simple and fast against flexible for an unknown structure.

</details>

**3. How to prevent injection?**

<details><summary>Answer</summary>

Bind variables and name checks.

</details>

**4. Can a table name be bound?**

<details><summary>Answer</summary>

No.

</details>

**5. What does `DBMS_ASSERT.SQL_OBJECT_NAME` check?**

<details><summary>Answer</summary>

That the object exists.

</details>

**6. Trick: is that enough for security?**

<details><summary>Answer</summary>

No: an existing table can be someone else's or secret.

</details>

**7. How are repeated names bound?**

<details><summary>Answer</summary>

By position in SQL, by name in a PL/SQL block.

</details>

**8. How to pass `NULL`?**

<details><summary>Answer</summary>

With an uninitialised variable.

</details>

**9. Why are literals bad for performance?**

<details><summary>Answer</summary>

A hard parse for every value.

</details>

**10. What about the transaction after dynamic DDL?**

<details><summary>Answer</summary>

It is committed.

</details>

## Cheat sheet

```text
EXECUTE IMMEDIATE stmt INTO v USING a, b;
OPEN cur FOR stmt USING a;
values: binds; names: whitelist + DBMS_ASSERT
unknown columns: DBMS_SQL
DDL commits
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [PL/SQL Language Reference: Dynamic SQL](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/dynamic-sql.html)
- [PL/SQL Packages: DBMS_ASSERT](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_ASSERT.html)
- [PL/SQL Packages: DBMS_SQL](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_SQL.html)
