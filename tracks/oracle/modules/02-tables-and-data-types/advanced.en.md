---
title: "Tables and data types: advanced theory"
lang: en
track: oracle
kind: module
doc: advanced
slug: 02-tables-and-data-types
part: 1
tags: [oracle, data-types, null, sequence, identity, constraints, ddl, temporary-table]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Tables and data types: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Sequences

```sql
CREATE SEQUENCE seq CACHE 20;
SELECT seq.NEXTVAL AS n FROM dual;
ROLLBACK;
SELECT seq.NEXTVAL AS n FROM dual;
SELECT seq.CURRVAL AS n FROM dual;
```

```text
Sequence created.

         N
----------
         1

Rollback complete.

         N
----------
         2

         N
----------
         2
```

`NEXTVAL` is not rolled back with the transaction: numbers have gaps. `CACHE` speeds up allocation, but unused cached numbers are lost on restart. A sequence guarantees uniqueness, not continuity.

## DDL commits the transaction

```sql
CREATE TABLE tx (x NUMBER);
INSERT INTO tx VALUES (1);
CREATE TABLE other (y NUMBER);
ROLLBACK;
SELECT COUNT(*) AS rows_after_rollback FROM tx;
```

```text
Table created.

1 row created.

Table created.

Rollback complete.

ROWS_AFTER_ROLLBACK
-------------------
                  1
```

Oracle issues a `COMMIT` before running DDL. A `ROLLBACK` after `CREATE TABLE` undoes nothing any more; in PostgreSQL, where DDL is transactional, it would be different.

## Deferred constraints

```sql
CREATE TABLE parent (id NUMBER PRIMARY KEY);
CREATE TABLE child (id NUMBER PRIMARY KEY, parent_id NUMBER NOT NULL
  CONSTRAINT child_fk REFERENCES parent DEFERRABLE INITIALLY DEFERRED);
INSERT INTO child VALUES (1, 10);
INSERT INTO parent VALUES (10);
COMMIT;
SELECT COUNT(*) AS children FROM child;
```

```text
Table created.

Table created.

1 row created.

1 row created.

Commit complete.

  CHILDREN
----------
         1
```

`DEFERRABLE INITIALLY DEFERRED` moves the check to `COMMIT`: the order of inserting parent and child no longer matters.

## Temporary tables

```sql
CREATE GLOBAL TEMPORARY TABLE g (x NUMBER) ON COMMIT DELETE ROWS;
INSERT INTO g VALUES (1);
SELECT COUNT(*) AS before_commit FROM g;
COMMIT;
SELECT COUNT(*) AS after_commit FROM g;
```

```text
Table created.

1 row created.

BEFORE_COMMIT
-------------
            1

Commit complete.

AFTER_COMMIT
------------
           0
```

A `GLOBAL TEMPORARY TABLE` has a permanent definition and private data in each session. `ON COMMIT DELETE ROWS` clears it on commit, `ON COMMIT PRESERVE ROWS` at the end of the session.

## New in 23ai

```sql
SELECT VALIDATE_CONVERSION('12x' AS NUMBER) AS ok, CAST('12x' AS NUMBER DEFAULT -1 ON CONVERSION ERROR) AS v FROM dual;
CREATE TABLE IF NOT EXISTS bo (flag BOOLEAN);
CREATE TABLE IF NOT EXISTS bo (flag BOOLEAN);
INSERT INTO bo VALUES (TRUE), (FALSE), (NULL);
SELECT COUNT(*) AS true_rows FROM bo WHERE flag;
SELECT 1 + 1 AS two;
```

```text
        OK          V
---------- ----------
         0         -1

Table created.

Table created.

3 rows created.

 TRUE_ROWS
----------
         1

       TWO
----------
         2
```

SQL got the `BOOLEAN` type, `IF NOT EXISTS` in DDL and `SELECT` without `FROM dual`. `VALIDATE_CONVERSION` and `DEFAULT … ON CONVERSION ERROR` (they are older) check a conversion without an exception.

## Common mistakes

- Keeping dates and numbers in `VARCHAR2`.
- Expecting `''` and `NULL` to differ.
- Treating sequence numbers as gapless document numbers.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [SQL Language Reference: Data Types](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/Data-Types.html)
- [SQL Language Reference: Nulls](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/Nulls.html)
- [SQL Language Reference: constraint](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/constraint.html)
- [SQL Language Reference: CREATE TABLE](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/CREATE-TABLE.html)
- [SQL Language Reference: CREATE SEQUENCE](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/CREATE-SEQUENCE.html)
- [Database Concepts: Tables and Table Clusters](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/tables-and-table-clusters.html)
