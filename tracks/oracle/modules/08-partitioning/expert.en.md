---
title: "Partitioning: expert theory"
lang: en
track: oracle
kind: module
doc: expert
slug: 08-partitioning
part: 2
tags: [oracle, partitioning, partition-pruning, local-index, global-index, interval-partitioning]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Partitioning: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## List and hash

```sql
CREATE TABLE c (id NUMBER, country VARCHAR2(2))
PARTITION BY LIST (country)
(PARTITION p_ru VALUES ('RU'), PARTITION p_de VALUES ('DE'));
INSERT INTO c VALUES (1, 'RU');
INSERT INTO c VALUES (2, 'FR');
ALTER TABLE c ADD PARTITION p_other VALUES (DEFAULT);
INSERT INTO c VALUES (2, 'FR');
```

```text
Table created.

1 row created.

INSERT INTO c VALUES (2, 'FR')
            *
ERROR at line 1:
ORA-14400: no partition found in table LEARN.C for inserted partition key "FR"
Help: https://docs.oracle.com/error-help/db/ora-14400/

Table altered.

1 row created.
```

Without a `DEFAULT` partition a row with an unknown value is rejected.

```sql
CREATE TABLE h (id NUMBER) PARTITION BY HASH (id) PARTITIONS 4;
INSERT INTO h SELECT level FROM dual CONNECT BY level <= 10000;
BEGIN DBMS_STATS.GATHER_TABLE_STATS(USER, 'H'); END;
/
SELECT partition_position AS pos, num_rows FROM user_tab_partitions WHERE table_name = 'H' ORDER BY 1;
```

```text
Table created.

10000 rows created.

PL/SQL procedure successfully completed.

       POS   NUM_ROWS
---------- ----------
         1       2471
         2       2527
         3       2521
         4       2481
```

Hashing spreads rows evenly; take a power of two as the number of partitions.

## Changing the key

```sql
CREATE TABLE sales (id NUMBER, sold DATE NOT NULL, region VARCHAR2(10), amount NUMBER)
PARTITION BY RANGE (sold) INTERVAL (NUMTOYMINTERVAL(1, 'MONTH'))
(PARTITION p0 VALUES LESS THAN (DATE '2026-01-01'));
INSERT INTO sales
SELECT level, DATE '2026-01-01' + MOD(level, 90), CASE MOD(level, 2) WHEN 0 THEN 'EU' ELSE 'US' END, 1
FROM dual CONNECT BY level <= 9000;
COMMIT;
BEGIN DBMS_STATS.GATHER_TABLE_STATS(USER, 'SALES'); END;
/
SET LONG 20
SELECT partition_position AS pos, num_rows, high_value FROM user_tab_partitions WHERE table_name = 'SALES' ORDER BY partition_position;
SET LONG 80
```

```sql
UPDATE sales SET sold = DATE '2026-05-05' WHERE id = 62;
ALTER TABLE sales ENABLE ROW MOVEMENT;
UPDATE sales SET sold = DATE '2026-05-05' WHERE id = 62;
ROLLBACK;
```

```text
UPDATE sales SET sold = DATE '2026-05-05' WHERE id = 62
       *
ERROR at line 1:
ORA-14402: updating partition key column would cause a partition change
Help: https://docs.oracle.com/error-help/db/ora-14402/

Table altered.

1 row updated.

Rollback complete.
```

A row cannot move to another partition until `ROW MOVEMENT` is enabled: moving changes its `ROWID`.

## Reference

| Kind | Key | When |
|---|---|---|
| range | ranges | dates, archiving |
| interval | range with auto creation | a continuous flow |
| list | a set of values | region, status |
| hash | a hash function | even spread, no natural range |
| composite | two levels, for example range-hash | very large tables |
| reference | by the foreign key of the parent | parent and child together |

| Operation | What it does |
|---|---|
| `ADD`, `DROP`, `TRUNCATE PARTITION` | manage partitions |
| `SPLIT`, `MERGE` | split and join |
| `MOVE PARTITION` | rebuild a segment |
| `EXCHANGE PARTITION` | swap with a table |

| Index | Pros | Cons |
|---|---|---|
| local | survives partition operations | a search not by the key walks all partitions |
| global | one walk | needs maintenance |

A unique local index must include the partitioning key.

## Gotchas

### Gotcha 1. A function over the key

`TO_CHAR(sold, …)` reads all partitions (example above). Write a range on the column itself.

### Gotcha 2. An `UNUSABLE` global index

Queries get an error or fall back to a full scan, and a unique index forbids DML.

### Gotcha 3. Partitioning does not speed up everything

A search by a non-key column through a local index checks every partition.

## Code review checklist

- [ ] The partitioning key takes part in frequent queries
- [ ] Conditions are written on the key itself
- [ ] Local indexes are chosen where possible
- [ ] Partition operations use `UPDATE GLOBAL INDEXES`
- [ ] There is a plan for creating and dropping partitions
- [ ] The licence for the option is checked

## Interview questions

**1. What is partition pruning?**

<details><summary>Answer</summary>

Reading only the partitions that match the condition.

</details>

**2. A local against a global index?**

<details><summary>Answer</summary>

Split with the table against a single one.

</details>

**3. What is interval partitioning?**

<details><summary>Answer</summary>

Automatic creation of partitions by an interval.

</details>

**4. Why `EXCHANGE PARTITION`?**

<details><summary>Answer</summary>

Instant load and archiving.

</details>

**5. Trick: can the partitioning key be updated?**

<details><summary>Answer</summary>

Only with `ENABLE ROW MOVEMENT` if the row changes partition.

</details>

**6. What happens to a global index on `DROP PARTITION`?**

<details><summary>Answer</summary>

It becomes `UNUSABLE` without `UPDATE GLOBAL INDEXES`.

</details>

**7. When to choose hash?**

<details><summary>Answer</summary>

When an even spread and removal of hot blocks are needed.

</details>

**8. How to see that pruning worked?**

<details><summary>Answer</summary>

`Pstart`/`Pstop` in the plan.

</details>

**9. Does partitioning speed up OLTP?**

<details><summary>Answer</summary>

Usually not by itself: manageability is the main gain.

</details>

**10. Is a licence needed?**

<details><summary>Answer</summary>

In Enterprise Edition it is a separate option.

</details>

## Cheat sheet

```text
RANGE [INTERVAL] / LIST / HASH / composite
prune: condition on the key itself
local index by default
partition DDL: UPDATE GLOBAL INDEXES
EXCHANGE PARTITION for bulk load/archive
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [VLDB and Partitioning Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/vldbg/index.html)
- [SQL Language Reference: ALTER TABLE](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/ALTER-TABLE.html)
