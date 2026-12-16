---
title: "Procedures and functions"
lang: en
track: plsql
kind: module
doc: overview
slug: 05-procedures-and-functions
part: 1
levels: [1, 2, 3, 4]
tags: [plsql, procedure, function, parameter-modes, authid, deterministic]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Procedures and functions

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A stored subprogram is compiled once and called by name. A procedure performs an action, a function returns a value and can take part in SQL. Parameters are `IN`, `OUT`, `IN OUT`, a call can be positional or named, and `AUTHID` defines whose privileges are used.

## Key ideas

- A function returns a value, a procedure acts
- `IN`, `OUT`, `IN OUT`
- Named arguments read better
- By default the owner's privileges
- A function in SQL does not change data
- `DETERMINISTIC` is a promise

## Minimal example

```sql
CREATE TABLE emp (id NUMBER PRIMARY KEY, name VARCHAR2(20), salary NUMBER(8,2));
INSERT INTO emp VALUES (1, 'Ann', 100);
INSERT INTO emp VALUES (2, 'Bob', 90);
COMMIT;
```

```sql
CREATE OR REPLACE FUNCTION yearly(p_salary NUMBER) RETURN NUMBER DETERMINISTIC IS
BEGIN
  RETURN p_salary * 12;
END;
/
SELECT name, yearly(salary) AS per_year FROM emp ORDER BY id;
```

```text
Function created.

NAME                                 PER_YEAR
---------------------------------- ----------
Ann                                      1200
Bob                                      1080
```

## When you need this

- **Needed:** repeating server logic and an API to data.
- **Careful:** functions called for every row of a large query.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | procedures, functions, parameters |
| [2. Advanced](advanced.en.md) | modes, `RETURN`, calls from SQL |
| [3. Expert](expert.en.md) | `AUTHID`, `DETERMINISTIC`, local subprograms |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: exceptions](../04-exceptions/overview.en.md)
- [Next module: packages](../06-packages/overview.en.md)
- [PostgreSQL: functions (PL/pgSQL)](../../../postgresql/modules/07-views-functions/overview.en.md)
- [Oracle: security](../../../oracle/modules/14-security/overview.en.md)
- [Track glossary](../../glossary.en.md)
