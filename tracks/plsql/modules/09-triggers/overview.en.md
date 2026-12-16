---
title: "Triggers"
lang: en
track: plsql
kind: module
doc: overview
slug: 09-triggers
part: 2
levels: [1, 2, 3, 4]
tags: [plsql, trigger, compound-trigger, mutating-table, instead-of, audit, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Triggers

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A trigger is code that the database runs by itself when a table changes. It can fix values before the write (`BEFORE … FOR EACH ROW`), record an audit after it (`AFTER`) or make a view updatable (`INSTEAD OF`). Triggers act unnoticed by the author of a statement, so they are kept short and without commits.

## Key ideas

- The database runs a trigger by itself
- `:NEW` is changed only in `BEFORE`
- It is part of the transaction
- Compound solves mutation
- Constraints beat triggers
- No commits, no swallowed errors

## Minimal example

```sql
CREATE TABLE emp (id NUMBER PRIMARY KEY, name VARCHAR2(30), dept NUMBER, salary NUMBER, updated DATE);
CREATE TABLE emp_audit (action VARCHAR2(1), emp_id NUMBER, old_salary NUMBER, new_salary NUMBER);
INSERT INTO emp VALUES (1, 'Ann', 10, 100, NULL);
INSERT INTO emp VALUES (2, 'Bob', 10, 200, NULL);
INSERT INTO emp VALUES (3, 'Cid', 20, 300, NULL);
COMMIT;
```

```sql
CREATE OR REPLACE TRIGGER emp_bri
BEFORE INSERT OR UPDATE ON emp
FOR EACH ROW
BEGIN
  :NEW.name := INITCAP(TRIM(:NEW.name));
  :NEW.updated := DATE '2026-01-15';
END;
/
INSERT INTO emp (id, name, dept, salary) VALUES (4, '  dan  ', 20, 400);
SELECT id, name, updated FROM emp WHERE id = 4;
```

```text
Trigger created.

1 row created.

        ID NAME                                          UPDATED
---------- --------------------------------------------- ----------
         4 Dan                                           2026-01-15
```

## When you need this

- **Needed:** audit and invariants that constraints cannot express.
- **Not needed:** what constraints, `DEFAULT` and application code can do.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | `BEFORE`, `AFTER`, `:OLD`/`:NEW` |
| [2. Advanced](advanced.en.md) | levels, mutation, compound, `INSTEAD OF` |
| [3. Expert](expert.en.md) | order, status, reference |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: bulk processing](../08-bulk-processing/overview.en.md)
- [Next module: dynamic SQL](../10-dynamic-sql/overview.en.md)
- [Transactions in PL/SQL](../11-transactions-in-plsql/overview.en.md)
- [PostgreSQL: functions and triggers](../../../postgresql/overview.en.md)
- [Track glossary](../../glossary.en.md)
