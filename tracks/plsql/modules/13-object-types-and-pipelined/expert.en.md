---
title: "Object types and pipelined functions: expert theory"
lang: en
track: plsql
kind: module
doc: expert
slug: 13-object-types-and-pipelined
part: 3
tags: [plsql, object-type, pipelined-function, table-function, inheritance, no-data-needed]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Object types and pipelined functions: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Inheritance

```sql
CREATE OR REPLACE TYPE shape_t AS OBJECT (
  name VARCHAR2(10),
  NOT INSTANTIABLE MEMBER FUNCTION area RETURN NUMBER,
  MEMBER FUNCTION describe RETURN VARCHAR2
) NOT INSTANTIABLE NOT FINAL;
/
CREATE OR REPLACE TYPE BODY shape_t AS
  MEMBER FUNCTION describe RETURN VARCHAR2 IS
  BEGIN
    RETURN name || ': area ' || SELF.area();
  END;
END;
/
CREATE OR REPLACE TYPE square_t UNDER shape_t (
  side NUMBER,
  OVERRIDING MEMBER FUNCTION area RETURN NUMBER
);
/
CREATE OR REPLACE TYPE BODY square_t AS
  OVERRIDING MEMBER FUNCTION area RETURN NUMBER IS
  BEGIN
    RETURN side * side;
  END;
END;
/
DECLARE
  v_shape shape_t := square_t('square', 3);
BEGIN
  DBMS_OUTPUT.PUT_LINE(v_shape.describe);
END;
/
```

```text
Type created.

Type body created.

Type created.

Type body created.

square: area 9

PL/SQL procedure successfully completed.
```

`NOT FINAL` allows subtypes, `NOT INSTANTIABLE` forbids creating the type itself, `OVERRIDING` replaces a method. A variable of the base type calls the method of the actual type.

## Dependencies

The type and the table:

```sql
CREATE OR REPLACE TYPE money_t AS OBJECT (
  amount   NUMBER,
  currency VARCHAR2(3),
  MEMBER FUNCTION show RETURN VARCHAR2,
  MEMBER FUNCTION add_money(p money_t) RETURN money_t,
  MAP MEMBER FUNCTION sort_key RETURN NUMBER
);
/
CREATE OR REPLACE TYPE BODY money_t AS
  MEMBER FUNCTION show RETURN VARCHAR2 IS
  BEGIN
    RETURN amount || ' ' || currency;
  END;
  MEMBER FUNCTION add_money(p money_t) RETURN money_t IS
  BEGIN
    IF p.currency <> SELF.currency THEN
      RAISE_APPLICATION_ERROR(-20030, 'currencies differ');
    END IF;
    RETURN money_t(SELF.amount + p.amount, SELF.currency);
  END;
  MAP MEMBER FUNCTION sort_key RETURN NUMBER IS
  BEGIN
    RETURN amount;
  END;
END;
/
DECLARE
  v_total money_t := money_t(10, 'EUR');
BEGIN
  v_total := v_total.add_money(money_t(5, 'EUR'));
  DBMS_OUTPUT.PUT_LINE(v_total.show);
END;
/
```

```sql
CREATE TABLE price (item VARCHAR2(10), cost money_t);
INSERT INTO price VALUES ('pen', money_t(2, 'EUR'));
INSERT INTO price VALUES ('book', money_t(12, 'EUR'));
SELECT p.item, p.cost.show() AS shown, p.cost.amount AS amount FROM price p ORDER BY p.cost;
```

```sql
CREATE OR REPLACE TYPE money_t AS OBJECT (amount NUMBER);
/
```

```text
CREATE OR REPLACE TYPE money_t AS OBJECT (amount NUMBER);
*
ERROR at line 1:
ORA-02303: Cannot DROP or REPLACE a type with type or table dependents.
Help: https://docs.oracle.com/error-help/db/ora-02303/
```

A type that tables or other types depend on cannot be re-created: it is changed with `ALTER TYPE … CASCADE`, which is harder than changing a table. So object columns in tables are used rarely; types are more useful as a PL/SQL interface.

## Parallel table functions

`PARALLEL_ENABLE` with `PARTITION p BY ANY` over a `SYS_REFCURSOR` lets several servers process the input stream.

## Reference

| Construct | Meaning |
|---|---|
| `CREATE TYPE … AS OBJECT` | an object type |
| `MEMBER`, `STATIC` | a method of the object or the type |
| `MAP`, `ORDER MEMBER` | comparing objects |
| `CONSTRUCTOR FUNCTION` | your own constructor |
| `UNDER` | a subtype |
| `NOT FINAL`, `NOT INSTANTIABLE` | inheritance, abstractness |
| `AS TABLE OF`, `VARRAY` | schema collections |
| `TABLE(…)` | a collection as a row source |
| `PIPELINED`, `PIPE ROW` | a stream of rows |
| `MEMBER OF`, `MULTISET UNION` | collection operations |

| Way to return a set | When |
|---|---|
| a view | pure SQL |
| a SQL macro | a reusable query fragment |
| `SYS_REFCURSOR` | a result to the client |
| a pipelined function | row logic, a source for SQL |

## Gotchas

### Gotcha 1. The optimiser does not know the size

For `TABLE(f())` the number of rows is guessed, the plan can be poor.

### Gotcha 2. `NO_DATA_NEEDED`

It is not an error; catching it with `OTHERS` without `RAISE` breaks the behaviour.

### Gotcha 3. A `NULL` object

An uninitialised object is `NULL`: calling a method gives an error, assigning an attribute gives ORA-06530.

## Code review checklist

- [ ] A type is really needed rather than a package record
- [ ] There is `MAP`/`ORDER` if objects are sorted
- [ ] The pipelined function does not accumulate rows
- [ ] `NO_DATA_NEEDED` is handled correctly
- [ ] Resources are closed on an early stop
- [ ] The difficulty of changing a type is considered

## Interview questions

**1. What is an object type?**

<details><summary>Answer</summary>

A schema type with attributes and methods.

</details>

**2. A `MAP` against an `ORDER` method?**

<details><summary>Answer</summary>

A sort key against comparing two objects.

</details>

**3. What is a table function?**

<details><summary>Answer</summary>

A function returning a collection read as a table.

</details>

**4. What does `PIPELINED` give?**

<details><summary>Answer</summary>

Rows as they are ready and less memory.

</details>

**5. What is `NO_DATA_NEEDED`?**

<details><summary>Answer</summary>

A signal that the consumer has enough.

</details>

**6. Trick: can a type used in a table be re-created?**

<details><summary>Answer</summary>

No, ORA-02303.

</details>

**7. Is there inheritance?**

<details><summary>Answer</summary>

Yes, single, through `UNDER`.

</details>

**8. What is `SELF`?**

<details><summary>Answer</summary>

The current instance.

</details>

**9. Where to declare a type to use it in SQL?**

<details><summary>Answer</summary>

At schema level.

</details>

**10. When is a pipelined function not needed?**

<details><summary>Answer</summary>

When SQL solves the task.

</details>

## Cheat sheet

```text
CREATE TYPE t AS OBJECT (...) + TYPE BODY
CREATE TYPE list AS TABLE OF ...
SELECT * FROM TABLE(f());
PIPELINED: PIPE ROW(x); RETURN;
WHEN NO_DATA_NEEDED THEN cleanup; RAISE;
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Object-Relational Developer's Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/adobj/index.html)
- [PL/SQL Language Reference: Pipelined and Parallel Table Functions](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-optimization-and-tuning.html)
