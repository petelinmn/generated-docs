---
title: "Tables and data types: basics"
lang: en
track: oracle
kind: module
doc: basics
slug: 02-tables-and-data-types
part: 1
tags: [oracle, data-types, null, sequence, identity, constraints, ddl, temporary-table]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Tables and data types: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Oracle architecture](../01-architecture/basics.en.md) · **Time:** ~3 h

The module is about choosing types and constraints and about the places where Oracle does not behave as you expect. The output is copied from a run in SQL\*Plus on Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) in a separate empty schema. The blocks run in order in one session: each one uses the objects of the previous ones.

## Numbers

```sql
CREATE TABLE n (a NUMBER, b NUMBER(5,2), c NUMBER(3), d BINARY_DOUBLE);
INSERT INTO n VALUES (1234567.891, 123.456, 999, 0.1);
SELECT * FROM n;
INSERT INTO n (c) VALUES (1000);
SELECT 0.1 + 0.2 AS dec_sum, CASE WHEN 0.1d + 0.2d = 0.3d THEN 'equal' ELSE 'not equal' END AS bin_cmp FROM dual;
```

```text
Table created.

1 row created.

         A          B          C          D
---------- ---------- ---------- ----------
1234567.89     123.46        999   1.0E-001

INSERT INTO n (c) VALUES (1000)
                          *
ERROR at line 1:
ORA-01438: value 1000 greater than specified precision (3, 0) for column
Help: https://docs.oracle.com/error-help/db/ora-01438/

   DEC_SUM BIN_CMP
---------- ---------
        .3 not equal
```

`NUMBER` without parameters stores any number with up to 38 significant digits. `NUMBER(5,2)` is 5 digits in total, 2 after the point: extra decimals are **rounded**, extra integer digits raise an error. `NUMBER` is decimal, so `0.1 + 0.2` equals `0.3`; `BINARY_DOUBLE` is binary and there is no equality.

## Strings and the empty string

```sql
CREATE TABLE s (id NUMBER, v VARCHAR2(10));
INSERT INTO s VALUES (1, '');
INSERT INTO s VALUES (2, ' ');
SELECT id, NVL2(v, 'not null', 'NULL') AS state, LENGTH(v) AS len FROM s ORDER BY id;
SELECT COUNT(*) AS eq_empty FROM s WHERE v = '';
SELECT 'a' || NULL || 'b' AS concat_null FROM dual;
```

```text
Table created.

1 row created.

1 row created.

        ID STATE           LEN
---------- -------- ----------
         1 NULL
         2 not null          1

  EQ_EMPTY
----------
         0

CO
--
ab
```

The empty string `''` is stored as `NULL`. So `WHERE v = ''` finds nothing, while concatenation with `NULL` does not give `NULL`, unlike most databases.

## Dates

```sql
SELECT DATE '2026-03-31' + 1 AS next_day,
       ADD_MONTHS(DATE '2026-02-28', 1) AS end_of_month,
       DATE '2026-03-31' - DATE '2026-03-01' AS days
FROM dual;
ALTER SESSION SET nls_date_format = 'YYYY-MM-DD HH24:MI:SS';
CREATE TABLE d (happened DATE);
INSERT INTO d VALUES (TO_DATE('2026-12-16 14:30', 'YYYY-MM-DD HH24:MI'));
SELECT happened FROM d;
SELECT COUNT(*) AS found FROM d WHERE happened = DATE '2026-12-16';
SELECT COUNT(*) AS found FROM d WHERE happened >= DATE '2026-12-16' AND happened < DATE '2026-12-17';
ALTER SESSION SET nls_date_format = 'YYYY-MM-DD';
```

```text
NEXT_DAY   END_OF_MON       DAYS
---------- ---------- ----------
2026-04-01 2026-03-31         30

Session altered.

Table created.

1 row created.

HAPPENED
-------------------
2026-12-16 14:30:00

     FOUND
----------
         0

     FOUND
----------
         1

Session altered.
```

`DATE` stores the date **and time** to the second. The comparison `happened = DATE '2026-12-16'` looks for midnight exactly, so a whole day is written as a half-open interval `>= … AND < …`. The difference of two `DATE` values is a number of days. `ADD_MONTHS` from the last day of a month gives the last day of a month.

## Keys and constraints

```sql
CREATE TABLE orders (
  id NUMBER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  status VARCHAR2(10) DEFAULT 'new' NOT NULL,
  total NUMBER(10,2) CONSTRAINT orders_total_ck CHECK (total >= 0)
);
INSERT INTO orders (total) VALUES (10);
INSERT INTO orders (total) VALUES (-1);
INSERT INTO orders (total) VALUES (20);
SELECT id, status, total FROM orders ORDER BY id;
INSERT INTO orders (id, total) VALUES (100, 1);
```

```text
Table created.

1 row created.

INSERT INTO orders (total) VALUES (-1)
*
ERROR at line 1:
ORA-02290: check constraint (LEARN.ORDERS_TOTAL_CK) violated
Help: https://docs.oracle.com/error-help/db/ora-02290/

1 row created.

        ID STATUS          TOTAL
---------- ---------- ----------
         1 new                10
         3 new                20

INSERT INTO orders (id, total) VALUES (100, 1)
                    *
ERROR at line 1:
ORA-32795: cannot insert into a generated always identity column
Help: https://docs.oracle.com/error-help/db/ora-32795/
```

Better name your constraints: `ORDERS_TOTAL_CK` tells at once what was violated. `GENERATED ALWAYS` does not let you set the value by hand.

## What to remember

- An empty string is `NULL`
- `DATE` stores the time
- `NUMBER` is decimal and exact
- DDL commits the transaction
- A sequence does not give gapless numbering
- Data rules belong in constraints

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [SQL Language Reference: Data Types](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/Data-Types.html)
- [SQL Language Reference: Nulls](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/Nulls.html)
- [SQL Language Reference: constraint](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/constraint.html)
- [SQL Language Reference: CREATE TABLE](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/CREATE-TABLE.html)
- [SQL Language Reference: CREATE SEQUENCE](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/CREATE-SEQUENCE.html)
- [Database Concepts: Tables and Table Clusters](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/tables-and-table-clusters.html)
