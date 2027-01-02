---
title: "Cursors and the Shared Pool"
lang: en
track: oracle
kind: module
doc: overview
slug: 07-cursors-and-shared-pool
part: 2
levels: [1, 2, 3, 4]
tags: [oracle, shared-pool, parsing, bind-variable, adaptive-cursor-sharing, cursor-sharing]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2027-01-02
---

# Cursors and the Shared Pool

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A parsed statement lives in the Shared Pool as a **cursor** and is reused on an exact text match. Bind variables give one cursor for all values, literals a cursor per value. For skewed data Oracle has **adaptive cursor sharing**: several plans for one statement.

## Key ideas

- A cursor is reused on exact text
- Bind variables are the default
- A hard parse does not scale
- The first parse peeks at the value
- One statement can have several plans
- DDL invalidates cursors

## Minimal example

```sql
CREATE TABLE t (id NUMBER PRIMARY KEY, status VARCHAR2(10), pad VARCHAR2(50));
INSERT INTO t SELECT level, CASE WHEN level <= 100 THEN 'error' ELSE 'ok' END, RPAD('x', 50, 'x')
FROM dual CONNECT BY level <= 100000;
COMMIT;
CREATE INDEX t_status_ix ON t (status);
BEGIN DBMS_STATS.GATHER_TABLE_STATS(USER, 'T', method_opt => 'FOR COLUMNS SIZE 254 status'); END;
/
```

```sql
SELECT COUNT(*) FROM t WHERE id = 1;
select count(*) from t where id = 1;
SELECT COUNT(*)  FROM t WHERE id = 1;
SELECT sql_text, executions FROM v$sql
WHERE UPPER(sql_text) LIKE 'SELECT COUNT(*)%FROM T WHERE ID = 1' AND parsing_schema_name = 'LEARN'
ORDER BY sql_text;
```

```text
  COUNT(*)
----------
         1

  COUNT(*)
----------
         1

  COUNT(*)
----------
         1

SQL_TEXT                         EXECUTIONS
-------------------------------- ----------
SELECT COUNT(*)  FROM t WHERE id          1
 = 1

SELECT COUNT(*) FROM t WHERE id           1
= 1

select count(*) from t where id           1
= 1
```

## When you need this

- **Needed:** OLTP applications with many short queries.
- **Especially:** with high CPU and `library cache` / `shared pool` waits.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | cursors and bind variables |
| [2. Advanced](advanced.en.md) | bind peeking and adaptive cursor sharing |
| [3. Expert](expert.en.md) | kinds of parse, `CURSOR_SHARING`, invalidation |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [Previous module: optimizer](../06-optimizer-and-statistics/overview.en.md)
- [Next module: partitioning](../08-partitioning/overview.en.md)
- [PL/SQL: cursors](../../../plsql/modules/03-cursors/overview.en.md)
- [PL/SQL: dynamic SQL](../../../plsql/modules/10-dynamic-sql/overview.en.md)
- [SQL: SQL in applications](../../../sql/modules/16-sql-in-applications/overview.en.md)
- [Track glossary](../../glossary.en.md)
