---
title: "Triggers: expert theory"
lang: en
track: plsql
kind: module
doc: expert
slug: 09-triggers
part: 2
tags: [plsql, trigger, compound-trigger, mutating-table, instead-of, audit, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Triggers: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## The firing order

1. `BEFORE` statement.
2. For each row: `BEFORE … FOR EACH ROW`, the change, `AFTER … FOR EACH ROW`.
3. `AFTER` statement.

The order between triggers of the same level is undefined unless `FOLLOWS` or `PRECEDES` is given.

## Enabling and status

```sql
ALTER TRIGGER emp_audit_trg DISABLE;
SELECT trigger_name, trigger_type, status FROM user_triggers ORDER BY trigger_name;
ALTER TRIGGER emp_audit_trg ENABLE;
```

```text
Trigger altered.

TRIGGER_NAME     TRIGGER_TYPE       STATUS
---------------- ------------------ --------
EMP_AUDIT_TRG    AFTER EACH ROW     DISABLED
EMP_BRI          BEFORE EACH ROW    ENABLED
EMP_VIEW_INS     INSTEAD OF         ENABLED

Trigger altered.
```

A trigger with a compilation error is created anyway and **breaks every DML** on the table with ORA-04098. After `CREATE` check `SHOW ERRORS` or `USER_ERRORS`.

## What else exists

Triggers on DDL (`ON SCHEMA`) and on database events (`AFTER LOGON`). `MERGE` fires insert and update triggers by the actual actions; a direct-path load (`APPEND`) with enabled triggers goes the ordinary way.

## Reference

| Timing | Level | Typical use |
|---|---|---|
| `BEFORE` | row | values by rules, keys |
| `AFTER` | row | audit |
| `BEFORE`/`AFTER` | statement | forbidding by time, summary checks |
| `INSTEAD OF` | row of a view | updatable views |
| compound | all four | avoiding mutation, batched audit |

| Variable | Insert | Update | Delete |
|---|---|---|---|
| `:OLD` | `NULL` | previous | previous |
| `:NEW` | new | new | `NULL` |

| Instead of a trigger | Means |
|---|---|
| a default value | `DEFAULT`, identity |
| a row check | `CHECK` |
| a link between tables | `FOREIGN KEY` |
| a computed column | virtual column |
| access audit | Unified Auditing |

## Gotchas

### Gotcha 1. An autonomous audit

A trigger with `AUTONOMOUS_TRANSACTION` commits the record even if the change is rolled back (review example).

### Gotcha 2. An invalid trigger

Every DML on the table fails with ORA-04098.

### Gotcha 3. Firing again

The server can restart a statement (write consistency), and a row trigger fires twice: side effects outside the transaction double.

## Code review checklist

- [ ] Cannot it be replaced with a constraint or `DEFAULT`
- [ ] No `COMMIT` or autonomous transactions for business data
- [ ] No `WHEN OTHERS THEN NULL`
- [ ] The body is short, logic is in a package
- [ ] Multi-row statements and mutation are considered
- [ ] No external side effects

## Code review example 1: an audit that lies

Bad code:

```sql
CREATE OR REPLACE TRIGGER emp_log
AFTER UPDATE OF salary ON emp
FOR EACH ROW
DECLARE
  PRAGMA AUTONOMOUS_TRANSACTION;
BEGIN
  INSERT INTO emp_audit VALUES ('U', :NEW.id, :OLD.salary, :NEW.salary);
  COMMIT;
EXCEPTION
  WHEN OTHERS THEN NULL;
END;
/
ALTER TRIGGER emp_audit_trg DISABLE;
UPDATE emp SET salary = 999 WHERE id = 1;
ROLLBACK;
SELECT salary FROM emp WHERE id = 1;
SELECT action, emp_id, new_salary FROM emp_audit;
```

```text
Trigger created.

Trigger altered.

1 row updated.

Rollback complete.

    SALARY
----------
       100

ACTION           EMP_ID NEW_SALARY
------------ ---------- ----------
U                     1        999
```

Reviewer remarks: the change was rolled back but the audit says the salary became 999; `WHEN OTHERS THEN NULL` hides write failures; rows without a change are not filtered out.

The fix:

```sql
DELETE FROM emp_audit;
COMMIT;
CREATE OR REPLACE TRIGGER emp_log
AFTER UPDATE OF salary ON emp
FOR EACH ROW
WHEN (NEW.salary <> OLD.salary)
BEGIN
  INSERT INTO emp_audit VALUES ('U', :NEW.id, :OLD.salary, :NEW.salary);
END;
/
UPDATE emp SET salary = 999 WHERE id = 1;
ROLLBACK;
SELECT COUNT(*) AS audit_rows FROM emp_audit;
```

```text
1 row deleted.

Commit complete.

Trigger created.

1 row updated.

Rollback complete.

AUDIT_ROWS
----------
         0
```

## Interview questions

**1. Row against statement trigger?**

<details><summary>Answer</summary>

For every row against once per statement.

</details>

**2. What are `:OLD` and `:NEW`?**

<details><summary>Answer</summary>

Previous and new values of the row.

</details>

**3. When can `:NEW` be changed?**

<details><summary>Answer</summary>

In a `BEFORE` row trigger.

</details>

**4. What is a mutating table?**

<details><summary>Answer</summary>

A table being changed which a row trigger cannot read (ORA-04091).

</details>

**5. How to get around it?**

<details><summary>Answer</summary>

With a compound trigger.

</details>

**6. Trick: does a statement trigger fire with zero rows?**

<details><summary>Answer</summary>

Yes.

</details>

**7. What is `INSTEAD OF` for?**

<details><summary>Answer</summary>

Changing data through a view.

</details>

**8. Is `COMMIT` allowed in a trigger?**

<details><summary>Answer</summary>

No, only in an autonomous transaction, which is usually a mistake.

</details>

**9. In what order do two triggers of the same kind run?**

<details><summary>Answer</summary>

Undefined without `FOLLOWS`/`PRECEDES`.

</details>

**10. What is bad about triggers?**

<details><summary>Answer</summary>

Hidden logic and unexpected effects.

</details>

## Cheat sheet

```text
BEFORE row: change :NEW
AFTER row: audit (:OLD, :NEW)
INSERTING/UPDATING/DELETING: PL/SQL only
ORA-04091 -> compound trigger
no COMMIT, no WHEN OTHERS THEN NULL
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [PL/SQL Language Reference: Triggers](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-triggers.html)
- [SQL Language Reference: CREATE TRIGGER](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/CREATE-TRIGGER.html)
