---
title: "Tables and data types: expert theory"
lang: en
track: oracle
kind: module
doc: expert
slug: 02-tables-and-data-types
part: 1
tags: [oracle, data-types, null, sequence, identity, constraints, ddl, temporary-table]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Tables and data types: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Implicit conversions

When a character column is compared with a number, Oracle converts the **column** to a number, not the number to a string.

```sql
CREATE TABLE c (code VARCHAR2(10));
INSERT INTO c VALUES ('1');
INSERT INTO c VALUES ('A1');
SELECT COUNT(*) FROM c WHERE code = 1;
SELECT COUNT(*) AS found FROM c WHERE code = '1';
```

```text
Table created.

1 row created.

1 row created.

SELECT COUNT(*) FROM c WHERE code = 1
                             *
ERROR at line 1:
ORA-01722: unable to convert string value containing 'A' to a number: CODE
ORA-03302: (ORA-01722 details) invalid string value: A1
Help: https://docs.oracle.com/error-help/db/ora-01722/

     FOUND
----------
         1
```

Two consequences: the query fails on the first non-numeric string, and an ordinary index on `code` is not used, because the predicate applies a function to the column.

## `CHAR` is blank-padded

```sql
CREATE TABLE ch (c CHAR(5), v VARCHAR2(5));
INSERT INTO ch VALUES ('ab', 'ab');
SELECT LENGTH(c) AS len_char, LENGTH(v) AS len_varchar,
       CASE WHEN c = v THEN 'equal' ELSE 'not equal' END AS cmp,
       CASE WHEN c = 'ab' THEN 'equal' ELSE 'not equal' END AS cmp_literal
FROM ch;
```

```text
Table created.

1 row created.

  LEN_CHAR LEN_VARCHAR CMP       CMP_LITER
---------- ----------- --------- ---------
         5           2 not equal equal
```

`CHAR` is compared with a literal with blank padding, but with `VARCHAR2` character by character. In practice `CHAR` is almost never needed.

## Statement-level atomicity

```sql
CREATE TABLE a (x NUMBER CHECK (x < 3));
INSERT INTO a VALUES (0);
INSERT INTO a SELECT level FROM dual CONNECT BY level <= 5;
SELECT COUNT(*) AS rows_left FROM a;
```

```text
Table created.

1 row created.

INSERT INTO a SELECT level FROM dual CONNECT BY level <= 5
*
ERROR at line 1:
ORA-02290: check constraint (LEARN.SYS_C008889) violated
Help: https://docs.oracle.com/error-help/db/ora-02290/

 ROWS_LEFT
----------
         1
```

An error rolls back the whole statement (all rows of `INSERT … SELECT`), but not the transaction: the first insert stayed.

A failed DDL statement commits the transaction too:

```sql
CREATE TABLE f (x NUMBER);
INSERT INTO f VALUES (1);
CREATE TABLE f (x NUMBER);
ROLLBACK;
SELECT COUNT(*) AS rows_left FROM f;
```

```text
Table created.

1 row created.

CREATE TABLE f (x NUMBER)
             *
ERROR at line 1:
ORA-00955: name is already used by an existing object
Help: https://docs.oracle.com/error-help/db/ora-00955/

Rollback complete.

 ROWS_LEFT
----------
         1
```

## Reference

| Type | Use | Limits |
|---|---|---|
| `NUMBER(p,s)` | exact numbers | precision 1–38 |
| `BINARY_FLOAT`, `BINARY_DOUBLE` | binary floating point | IEEE 754 |
| `VARCHAR2(n BYTE\|CHAR)` | strings | 4000 bytes with `MAX_STRING_SIZE=STANDARD`, 32767 with `EXTENDED` |
| `CHAR(n)` | fixed-length strings | blank-padded |
| `CLOB`, `BLOB` | large objects | — |
| `DATE` | date and time to the second | — |
| `TIMESTAMP [WITH [LOCAL] TIME ZONE]` | fractions of a second, zones | up to 9 fraction digits |
| `BOOLEAN` | logical (since 23ai) | `TRUE`, `FALSE`, `NULL` |
| `JSON` | binary JSON | — |

`VARCHAR2(3)` counts **bytes** by default (parameter `NLS_LENGTH_SEMANTICS`):

```sql
CREATE TABLE u (c VARCHAR2(3), ch VARCHAR2(3 CHAR));
INSERT INTO u (ch) VALUES ('абв');
INSERT INTO u (c) VALUES ('абв');
```

```text
Table created.

1 row created.

INSERT INTO u (c) VALUES ('абв')
                          *
ERROR at line 1:
ORA-12899: value too large for column "LEARN"."U"."C" (actual: 6, maximum: 3)
Help: https://docs.oracle.com/error-help/db/ora-12899/
```

## `NULL` in constraints and sorting

```sql
CREATE TABLE q (a NUMBER, b NUMBER, CONSTRAINT q_uk UNIQUE (a, b), CONSTRAINT q_ck CHECK (a > 0));
INSERT INTO q VALUES (NULL, NULL);
INSERT INTO q VALUES (NULL, NULL);
INSERT INTO q VALUES (1, NULL);
INSERT INTO q VALUES (1, NULL);
INSERT INTO q VALUES (2, 2);
SELECT a FROM q ORDER BY a;
SELECT a FROM q ORDER BY a DESC;
```

```text
Table created.

1 row created.

1 row created.

1 row created.

INSERT INTO q VALUES (1, NULL)
*
ERROR at line 1:
ORA-00001: unique constraint (LEARN.Q_UK) violated on table LEARN.Q columns (A, B)
ORA-03301: (ORA-00001 details) row with column values (A:1, B:NULL) already exists
Help: https://docs.oracle.com/error-help/db/ora-00001/

1 row created.

         A
----------
         1
         2

         A
----------

         2
         1
```

A row made only of `NULL` is not checked by a composite `UNIQUE`, but `(1, NULL)` twice is a violation. `CHECK` lets an "unknown" result through. `NULL` is treated as the largest value by default: last with `ASC`, first with `DESC`; controlled by `NULLS FIRST | LAST`.

| Constraint | Effect |
|---|---|
| `PRIMARY KEY` | uniqueness and `NOT NULL`, needs an index |
| `UNIQUE` | uniqueness, `NULL` allowed |
| `FOREIGN KEY … ON DELETE CASCADE\|SET NULL` | referential integrity; no index on the foreign key is created for you |
| `CHECK` | a condition on a row |
| `NOT NULL` | a required value |

## Gotchas

### Gotcha 1. An empty string is `NULL`

A required field that receives `''` violates `NOT NULL`, and `WHERE name <> ''` returns no rows at all: a comparison with `NULL` is "unknown".

### Gotcha 2. Length in bytes

Cyrillic letters take two bytes each in UTF-8: three of them do not fit into `VARCHAR2(3)` (example in the reference). Write `VARCHAR2(3 CHAR)`.

### Gotcha 3. Implicit conversion of the column

From the example above: `WHERE code = 1` fails with ORA-01722 as soon as the value `A1` appears in the table. Compare a string with a string.

## Code review checklist

- [ ] Dates are stored in `DATE`/`TIMESTAMP`, amounts in `NUMBER(p,s)`
- [ ] String length is given in characters (`CHAR`)
- [ ] There is a primary key, `NOT NULL`, `CHECK` and foreign keys, constraints are named
- [ ] Foreign keys are indexed where the parent is updated or deleted
- [ ] The code does not rely on gapless sequence numbers
- [ ] No column is compared with a literal of another type

## Code review example 1: a payments schema

Bad code:

```sql
CREATE TABLE payment_bad (id NUMBER, paid_on VARCHAR2(10), amount NUMBER, currency CHAR(10));
INSERT INTO payment_bad VALUES (1, '16.12.2026', 10.005, 'EUR');
INSERT INTO payment_bad VALUES (1, '2026-13-45', -5, 'eur');
SELECT id, paid_on, amount, '[' || currency || ']' AS currency FROM payment_bad ORDER BY paid_on;
```

```text
Table created.

1 row created.

1 row created.

        ID PAID_ON        AMOUNT CURRENCY
---------- ---------- ---------- ------------
         1 16.12.2026     10.005 [EUR       ]
         1 2026-13-45         -5 [eur       ]
```

Reviewer comments:

- a date in `VARCHAR2`: the value `2026-13-45` was accepted, sorting is character by character;
- no primary key: two payments with `id = 1`;
- `NUMBER` without precision and without `CHECK`: three decimals and a negative amount;
- `CHAR(10)` for the currency code pads it with spaces, the case is not checked.

Fixed code:

```sql
CREATE TABLE payment (
  id       NUMBER GENERATED ALWAYS AS IDENTITY CONSTRAINT payment_pk PRIMARY KEY,
  paid_on  DATE NOT NULL,
  amount   NUMBER(12,2) NOT NULL CONSTRAINT payment_amount_ck CHECK (amount > 0),
  currency VARCHAR2(3 CHAR) NOT NULL CONSTRAINT payment_currency_ck CHECK (REGEXP_LIKE(currency, '^[A-Z]{3}$', 'c'))
);
INSERT INTO payment (paid_on, amount, currency) VALUES (DATE '2026-12-16', 10.005, 'EUR');
INSERT INTO payment (paid_on, amount, currency) VALUES (DATE '2026-12-16', -5, 'EUR');
INSERT INTO payment (paid_on, amount, currency) VALUES (DATE '2026-12-16', 5, 'eur');
SELECT id, paid_on, amount, currency FROM payment;
```

```text
Table created.

1 row created.

INSERT INTO payment (paid_on, amount, currency) VALUES (DATE '2026-12-16', -5, 'EUR')
*
ERROR at line 1:
ORA-02290: check constraint (LEARN.PAYMENT_AMOUNT_CK) violated
Help: https://docs.oracle.com/error-help/db/ora-02290/

INSERT INTO payment (paid_on, amount, currency) VALUES (DATE '2026-12-16', 5, 'eur')
*
ERROR at line 1:
ORA-02290: check constraint (LEARN.PAYMENT_CURRENCY_CK) violated
Help: https://docs.oracle.com/error-help/db/ora-02290/

        ID PAID_ON        AMOUNT CURRENCY
---------- ---------- ---------- ------------
         1 2026-12-16      10.01 EUR
```

Note that `10.005` was rounded to `10.01` silently. If extra decimals are an error, check it before the insert.

## Interview questions

**1. How does Oracle treat an empty string?**

<details><summary>Answer</summary>

As `NULL` (for `VARCHAR2`).

</details>

**2. What does `DATE` store?**

<details><summary>Answer</summary>

Date and time to the second, without a time zone.

</details>

**3. How does `NUMBER` differ from `BINARY_DOUBLE`?**

<details><summary>Answer</summary>

Exact decimal against binary IEEE 754: the latter computes faster, but `0.1 + 0.2` is not `0.3`.

</details>

**4. Identity or a sequence?**

<details><summary>Answer</summary>

Identity is a column with its own sequence; a separate sequence is needed when numbers are shared between tables or needed before the insert.

</details>

**5. Why are there gaps in the numbers?**

<details><summary>Answer</summary>

Rollbacks, failed statements, lost cache; `NEXTVAL` is not transactional.

</details>

**6. What happens to the transaction on DDL?**

<details><summary>Answer</summary>

It is committed before the DDL runs, even if the DDL then fails.

</details>

**7. Trick: can two rows `(NULL, NULL)` be inserted into a table with `UNIQUE(a, b)`?**

<details><summary>Answer</summary>

Yes: keys made entirely of `NULL` do not take part in the check. Two `(1, NULL)` cannot.

</details>

**8. When is a deferred constraint useful?**

<details><summary>Answer</summary>

Circular references, mass renumbering, loading in any order.

</details>

**9. `CHAR` against `VARCHAR2`?**

<details><summary>Answer</summary>

`CHAR` pads with spaces to the length; a comparison with `VARCHAR2` then does not match.

</details>

**10. Why is implicit type conversion dangerous?**

<details><summary>Answer</summary>

Errors on dirty data, dependence on `NLS` settings and an unused index.

</details>

## Cheat sheet

```text
''  is  NULL
DATE has time: use  >= d AND < d + 1
NUMBER(p,s) rounds extra decimals, rejects extra digits
VARCHAR2(n CHAR), not bytes
DDL commits
sequence: unique, not gapless
NULL sorts last in ASC, first in DESC
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [SQL Language Reference: Data Types](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/Data-Types.html)
- [SQL Language Reference: Nulls](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/Nulls.html)
- [SQL Language Reference: constraint](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/constraint.html)
- [SQL Language Reference: CREATE TABLE](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/CREATE-TABLE.html)
- [SQL Language Reference: CREATE SEQUENCE](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/CREATE-SEQUENCE.html)
- [Database Concepts: Tables and Table Clusters](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/tables-and-table-clusters.html)
