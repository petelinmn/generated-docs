---
title: "Triggers: basics"
lang: en
track: plsql
kind: module
doc: basics
slug: 09-triggers
part: 2
tags: [plsql, trigger, compound-trigger, mutating-table, instead-of, audit, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Triggers: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Exceptions](../04-exceptions/basics.en.md), [SQL inside PL/SQL](../02-sql-in-plsql/basics.en.md) · **Time:** ~3 h

The module is about kinds of triggers, `:OLD`/`:NEW`, the mutating table and compound triggers. The output is copied from a run in SQL\*Plus on Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) in a separate empty schema. The blocks run in order in one session: each one uses the objects of the previous ones.

## Sample data

```sql
CREATE TABLE emp (id NUMBER PRIMARY KEY, name VARCHAR2(30), dept NUMBER, salary NUMBER, updated DATE);
CREATE TABLE emp_audit (action VARCHAR2(1), emp_id NUMBER, old_salary NUMBER, new_salary NUMBER);
INSERT INTO emp VALUES (1, 'Ann', 10, 100, NULL);
INSERT INTO emp VALUES (2, 'Bob', 10, 200, NULL);
INSERT INTO emp VALUES (3, 'Cid', 20, 300, NULL);
COMMIT;
```

```text
Table created.

Table created.

1 row created.

1 row created.

1 row created.

Commit complete.
```

## `BEFORE`: fix the row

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

`:NEW` is the values that will be written; a `BEFORE` trigger can change them.

## `AFTER`: audit

```sql
CREATE OR REPLACE TRIGGER emp_audit_trg
AFTER INSERT OR UPDATE OF salary OR DELETE ON emp
FOR EACH ROW
DECLARE
  v_action emp_audit.action%TYPE := 'D';
BEGIN
  IF INSERTING THEN v_action := 'I';
  ELSIF UPDATING THEN v_action := 'U';
  END IF;
  INSERT INTO emp_audit VALUES (v_action, NVL(:NEW.id, :OLD.id), :OLD.salary, :NEW.salary);
END;
/
UPDATE emp SET salary = salary + 10 WHERE dept = 10;
UPDATE emp SET name = 'Annie' WHERE id = 1;
DELETE FROM emp WHERE id = 4;
SELECT * FROM emp_audit ORDER BY emp_id;
```

```text
Trigger created.

2 rows updated.

1 row updated.

1 row deleted.

ACTION           EMP_ID OLD_SALARY NEW_SALARY
------------ ---------- ---------- ----------
U                     1        100        110
U                     2        200        210
D                     4        400
```

`:OLD` is the previous values (`NULL` on insert), `:NEW` the new ones (`NULL` on delete). `UPDATE OF salary` did not fire on a name change. `INSERTING`, `UPDATING`, `DELETING` are PL/SQL predicates: they cannot be used inside the text of a SQL statement, so the action is put into a variable first.

## A trigger is part of the transaction

```sql
ROLLBACK;
SELECT COUNT(*) AS audit_rows FROM emp_audit;
```

```text
Rollback complete.

AUDIT_ROWS
----------
         0
```

The rollback undid both the changes and the audit rows.

## What to remember

- The database runs a trigger by itself
- `:NEW` is changed only in `BEFORE`
- It is part of the transaction
- Compound solves mutation
- Constraints beat triggers
- No commits, no swallowed errors

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [PL/SQL Language Reference: Triggers](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-triggers.html)
- [SQL Language Reference: CREATE TRIGGER](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/CREATE-TRIGGER.html)
