---
title: "Dynamic SQL"
lang: en
track: plsql
kind: module
doc: overview
slug: 10-dynamic-sql
part: 2
levels: [1, 2, 3, 4]
tags: [plsql, dynamic-sql, execute-immediate, dbms-sql, sql-injection, bind-variable, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Dynamic SQL

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Dynamic SQL is a statement whose text is built at run time: `EXECUTE IMMEDIATE`, `OPEN … FOR` with a string and the `DBMS_SQL` package. It is needed for DDL and variable table names. Values are passed only with bind variables: string concatenation opens SQL injection. Names are checked with `DBMS_ASSERT` and a whitelist.

## Key ideas

- Values only through binding
- Names from a whitelist
- `DBMS_ASSERT` does not replace a permission check
- Static SQL is preferable
- DDL commits the transaction
- Literals breed cursors

## Minimal example

```sql
CREATE TABLE users_t (id NUMBER PRIMARY KEY, login VARCHAR2(30), secret VARCHAR2(30));
INSERT INTO users_t VALUES (1, 'ann', 'alpha');
INSERT INTO users_t VALUES (2, 'bob', 'bravo');
COMMIT;
```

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

```text
Procedure created.

ann / alpha

PL/SQL procedure successfully completed.

-- malicious input:
ann / alpha
bob / bravo

PL/SQL procedure successfully completed.
```

## When you need this

- **Needed:** DDL, generic utilities, a variable query structure.
- **Not needed:** when only values differ.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | `EXECUTE IMMEDIATE`, injection and binding |
| [2. Advanced](advanced.en.md) | names, `DBMS_ASSERT`, positions and `NULL` |
| [3. Expert](expert.en.md) | parsing, `DBMS_SQL`, privileges |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: triggers](../09-triggers/overview.en.md)
- [Next module: transactions](../11-transactions-in-plsql/overview.en.md)
- [Oracle: cursors and the Shared Pool](../../../oracle/modules/07-cursors-and-shared-pool/overview.en.md)
- [Application security](../../../application-security/overview.en.md)
- [Track glossary](../../glossary.en.md)
