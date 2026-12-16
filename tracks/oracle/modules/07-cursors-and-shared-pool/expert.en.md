---
title: "Cursors and the Shared Pool: expert theory"
lang: en
track: oracle
kind: module
doc: expert
slug: 07-cursors-and-shared-pool
part: 2
tags: [oracle, shared-pool, parsing, bind-variable, adaptive-cursor-sharing, cursor-sharing]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Cursors and the Shared Pool: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Soft, hard and "no" parse

1. **Hard**: there is no cursor: syntax, privileges, optimisation.
2. **Soft**: the cursor is found, privileges are checked.
3. No parse: the session keeps the cursor open and only executes. PL/SQL caches cursors of static SQL by itself.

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

## CURSOR_SHARING

```sql
ALTER SESSION SET cursor_sharing = FORCE;
SELECT COUNT(*) FROM t WHERE id = 111;
SELECT sql_text FROM v$sql WHERE sql_text LIKE 'SELECT COUNT(*) FROM t WHERE id = :"SYS%' AND parsing_schema_name = 'LEARN';
ALTER SESSION SET cursor_sharing = EXACT;
```

```text
Session altered.

  COUNT(*)
----------
         1

SQL_TEXT
--------------------------------
SELECT COUNT(*) FROM t WHERE id
= :"SYS_B_0"

Session altered.
```

`FORCE` replaces literals with system variables `:"SYS_B_0"`. It is a plaster for an application that cannot be fixed: plans can get worse.

## Invalidation

```sql
SELECT COUNT(*) FROM t WHERE id = 1;
SELECT invalidations, loads FROM v$sql WHERE sql_text = 'SELECT COUNT(*) FROM t WHERE id = 1';
ALTER TABLE t ADD note VARCHAR2(10);
SELECT COUNT(*) FROM t WHERE id = 1;
SELECT invalidations, loads FROM v$sql WHERE sql_text = 'SELECT COUNT(*) FROM t WHERE id = 1';
```

```text
  COUNT(*)
----------
         1

INVALIDATIONS      LOADS
------------- ----------
            0          1

Table altered.

  COUNT(*)
----------
         1

INVALIDATIONS      LOADS
------------- ----------
            1          2
```

DDL on a table invalidates dependent cursors: the next run parses again (`invalidations` and `loads` grew). Mass DDL and statistics gathering in working hours cause a burst of hard parses.

## Reference

| View | What it shows |
|---|---|
| `V$SQLAREA` | a statement summed over all child cursors |
| `V$SQL` | each child cursor |
| `V$SQL_SHARED_CURSOR` | why an existing cursor was not reused |
| `V$SQL_CS_HISTOGRAM`, `V$SQL_CS_SELECTIVITY` | adaptive cursor sharing |
| `V$MYSTAT` + `V$STATNAME` | `parse count (hard)` of the session |

| `CURSOR_SHARING` | Behaviour |
|---|---|
| `EXACT` (default) | exact text only |
| `FORCE` | literals are replaced with variables |

| Parameter | Meaning |
|---|---|
| `SESSION_CACHED_CURSORS` | how many closed cursors a session keeps for quick reopening |
| `OPEN_CURSORS` | limit of open cursors of a session |
| `SHARED_POOL_SIZE` | pool size (a minimum under automatic management) |

## Gotchas

### Gotcha 1. A space changes the cursor

From the basics: three variants of one query are three cursors.

### Gotcha 2. The first call defines the plan

Bind peeking builds a plan for the value that happened to come first after invalidation; hence "it was fast yesterday".

### Gotcha 3. A dynamic `IN` list

`IN (:1, :2, …)` of different lengths gives different texts and cursors. Pass a collection or round the number of variables to a few fixed sizes.

## Code review checklist

- [ ] Values are passed as bind variables
- [ ] The statement text is built consistently
- [ ] No generation of an unlimited number of SQL variants
- [ ] The length of `IN` lists is limited to a set of sizes
- [ ] DDL and mass statistics gathering do not run at peak
- [ ] `CURSOR_SHARING=FORCE` is not used instead of a fix

## Interview questions

**1. What is a hard parse?**

<details><summary>Answer</summary>

A full parse with optimisation when there is no suitable cursor.

</details>

**2. Why are literals harmful?**

<details><summary>Answer</summary>

Many cursors, hard parses, latches, injections.

</details>

**3. What is bind peeking?**

<details><summary>Answer</summary>

Looking at the value of a variable during a hard parse.

</details>

**4. What is adaptive cursor sharing?**

<details><summary>Answer</summary>

Several child cursors with different plans for different ranges of values.

</details>

**5. What is a child cursor?**

<details><summary>Answer</summary>

A variant of execution of the same text: another plan, environment or variable types.

</details>

**6. Trick: are `SELECT 1 FROM t` and `select 1 from t` the same?**

<details><summary>Answer</summary>

No, they are different cursors.

</details>

**7. When does `CURSOR_SHARING=FORCE` help?**

<details><summary>Answer</summary>

When a third-party application sends literals and cannot be changed.

</details>

**8. What causes invalidation?**

<details><summary>Answer</summary>

DDL, changes of statistics or privileges of objects.

</details>

**9. What is `ORA-04031`?**

<details><summary>Answer</summary>

Not enough memory in the Shared Pool, often because of thousands of cursors with literals.

</details>

**10. Are bind variables needed in a data warehouse?**

<details><summary>Answer</summary>

For rare heavy queries literals are acceptable: an exact plan matters more than the parse cost.

</details>

## Cheat sheet

```text
same text (case, spaces) -> same cursor
binds -> one cursor; literals -> hard parse each time
bind peeking: first value shapes the plan
adaptive cursor sharing: several children
DDL invalidates cursors
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [SQL Tuning Guide: Improving Real-World Performance Through Cursor Sharing](https://docs.oracle.com/en/database/oracle/oracle-database/26/tgsql/improving-rwp-cursor-sharing.html)
- [Database Concepts: Memory Architecture (Shared Pool)](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/memory-architecture.html)
- [Database Reference: CURSOR_SHARING](https://docs.oracle.com/en/database/oracle/oracle-database/26/refrn/CURSOR_SHARING.html)
