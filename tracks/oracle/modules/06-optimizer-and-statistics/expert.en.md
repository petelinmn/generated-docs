---
title: "Optimizer and statistics: expert theory"
lang: en
track: oracle
kind: module
doc: expert
slug: 06-optimizer-and-statistics
part: 2
tags: [oracle, optimizer, statistics, histogram, cardinality, hint, dbms-stats]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Optimizer and statistics: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## How the number of rows is estimated

For equality without a histogram it is `num_rows / num_distinct`. For several conditions the selectivities are multiplied. For a join it is the product of the sets divided by the larger number of distinct key values. The cost combines the expected block reads and CPU work.

```sql
SELECT name, value FROM v$parameter
WHERE name IN ('optimizer_mode', 'optimizer_adaptive_plans', 'optimizer_adaptive_statistics') ORDER BY name;
```

```text
NAME                               VALUE
---------------------------------- --------------------
optimizer_adaptive_plans           TRUE
optimizer_adaptive_statistics      FALSE
optimizer_mode                     ALL_ROWS
```

## Hints

```sql
CREATE TABLE t (id NUMBER PRIMARY KEY, status VARCHAR2(10), city VARCHAR2(20), country VARCHAR2(20), pad VARCHAR2(50));
INSERT INTO t SELECT level,
  CASE WHEN level <= 100 THEN 'error' ELSE 'ok' END,
  CASE MOD(level, 10) WHEN 0 THEN 'Perm' ELSE 'Berlin' END,
  CASE MOD(level, 10) WHEN 0 THEN 'RU' ELSE 'DE' END,
  RPAD('x', 50, 'x')
FROM dual CONNECT BY level <= 100000;
COMMIT;
CREATE INDEX t_status_ix ON t (status);
```

```sql
EXPLAIN PLAN FOR SELECT /*+ FULL(t) */ * FROM t WHERE id = 1;
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC'));
EXPLAIN PLAN FOR SELECT /*+ FULL(typo) */ * FROM t WHERE id = 1;
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +HINT_REPORT'));
```

```text
Explained.

PLAN_TABLE_OUTPUT
----------------------------------------------------------------------------------------------------------------------------------
Plan hash value: 1601196873

----------------------------------
| Id  | Operation         | Name |
----------------------------------
|   0 | SELECT STATEMENT  |      |
|   1 |  TABLE ACCESS FULL| T    |
----------------------------------

8 rows selected.

Explained.

PLAN_TABLE_OUTPUT
----------------------------------------------------------------------------------------------------------------------------------
Plan hash value: 3743549303

---------------------------------------------------
| Id  | Operation                   | Name        |
---------------------------------------------------
|   0 | SELECT STATEMENT            |             |
|   1 |  TABLE ACCESS BY INDEX ROWID| T           |
|   2 |   INDEX UNIQUE SCAN         | SYS_C008935 |
---------------------------------------------------

Hint Report (identified by operation id / Query Block Name / Object Alias):
Total hints for statement: 1 (N - Unresolved (1))
---------------------------------------------------------------------------

   1 -  SEL$1
         N -  FULL(typo)

16 rows selected.
```

A hint is an instruction inside a `/*+ … */` comment. A wrong hint is **silently ignored**; the `+HINT_REPORT` shows what was not applied. The right way to keep plans stable is SQL Plan Baselines, not hints all over the code.

## Reference

| View | What it shows |
|---|---|
| `USER_TABLES` | `num_rows`, `blocks`, `last_analyzed` |
| `USER_TAB_COL_STATISTICS` | `num_distinct`, `num_nulls`, `histogram` |
| `USER_TAB_STATISTICS` | `stale_stats` |
| `USER_STAT_EXTENSIONS` | column groups |

| `DBMS_STATS` | Action |
|---|---|
| `GATHER_TABLE_STATS`, `GATHER_SCHEMA_STATS` | collect |
| `CREATE_EXTENDED_STATS` | statistics for a group or expression |
| `LOCK_TABLE_STATS` | freeze |
| `RESTORE_TABLE_STATS` | bring back the previous ones |
| `SET_TABLE_PREFS` | table settings, for example `STALE_PERCENT` |

| Histogram | When |
|---|---|
| frequency | few distinct values |
| top-frequency | a few values cover almost everything |
| height-balanced, hybrid | many values |

| Hint | What it asks for |
|---|---|
| `FULL(t)`, `INDEX(t ix)` | access method |
| `LEADING`, `USE_NL`, `USE_HASH` | join order and method |
| `FIRST_ROWS(n)` | return the first rows fast |

## Gotchas

### Gotcha 1. A wrong hint raises no error

A typo in the table name and the hint is ignored (example above). Check `+HINT_REPORT`.

### Gotcha 2. A hint by table name when there is an alias

If the table has an alias in the query, the hint must name the alias: `INDEX(o …)`, not `INDEX(orders …)`.

### Gotcha 3. "No rows" statistics on a temporary or freshly loaded table

Statistics gathered on an empty table make it look tiny and lead to nested loops.

## Code review checklist

- [ ] Statistics are gathered after bulk loads
- [ ] `method_opt` does not disable histograms without a reason
- [ ] Correlated columns have extended statistics
- [ ] Every hint is explained in a comment and checked with `HINT_REPORT`
- [ ] Skewed columns are taken into account
- [ ] Changes of statistics settings are agreed

## Interview questions

**1. What are cardinality and selectivity?**

<details><summary>Answer</summary>

The estimated number of rows and the share of rows passing a condition.

</details>

**2. Why histograms?**

<details><summary>Answer</summary>

To estimate skewed values.

</details>

**3. Why is the optimizer wrong on correlated columns?**

<details><summary>Answer</summary>

It multiplies selectivities as if independent.

</details>

**4. How to fix it?**

<details><summary>Answer</summary>

Extended statistics on a column group.

</details>

**5. When are statistics stale?**

<details><summary>Answer</summary>

After a change of more than `STALE_PERCENT` of rows (10% by default).

</details>

**6. Trick: what happens with a mistake in a hint?**

<details><summary>Answer</summary>

Nothing visible: the hint is ignored.

</details>

**7. What is `OPTIMIZER_MODE`?**

<details><summary>Answer</summary>

`ALL_ROWS` minimises total time, `FIRST_ROWS_n` returns the first rows faster.

</details>

**8. How to keep a good plan?**

<details><summary>Answer</summary>

SQL Plan Management (baselines), SQL Profile.

</details>

**9. What are dynamic statistics?**

<details><summary>Answer</summary>

Sampling a table during parsing when ordinary statistics are not enough.

</details>

**10. Can old statistics be restored?**

<details><summary>Answer</summary>

Yes, `DBMS_STATS.RESTORE_TABLE_STATS`.

</details>

## Cheat sheet

```text
bad estimate -> bad plan: check E-Rows vs A-Rows first
skew -> histogram
correlated columns -> extended statistics
stale after ~10% changes
wrong hint is silently ignored (+HINT_REPORT)
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [SQL Tuning Guide: Optimizer Statistics Concepts](https://docs.oracle.com/en/database/oracle/oracle-database/26/tgsql/optimizer-statistics-concepts.html)
- [SQL Tuning Guide: Histograms](https://docs.oracle.com/en/database/oracle/oracle-database/26/tgsql/histograms.html)
- [PL/SQL Packages: DBMS_STATS](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_STATS.html)
