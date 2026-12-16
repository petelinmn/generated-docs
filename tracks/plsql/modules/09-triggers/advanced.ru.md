---
title: "Триггеры: продвинутая теория"
lang: ru
track: plsql
kind: module
doc: advanced
slug: 09-triggers
part: 2
tags: [plsql, trigger, compound-trigger, mutating-table, instead-of, audit, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Триггеры: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Таблицы из базовой теории:

```sql
CREATE TABLE emp (id NUMBER PRIMARY KEY, name VARCHAR2(30), dept NUMBER, salary NUMBER, updated DATE);
CREATE TABLE emp_audit (action VARCHAR2(1), emp_id NUMBER, old_salary NUMBER, new_salary NUMBER);
INSERT INTO emp VALUES (1, 'Ann', 10, 100, NULL);
INSERT INTO emp VALUES (2, 'Bob', 10, 200, NULL);
INSERT INTO emp VALUES (3, 'Cid', 20, 300, NULL);
COMMIT;
```

## Строчные и операторные

```sql
CREATE OR REPLACE TRIGGER emp_stmt
AFTER UPDATE ON emp
BEGIN
  DBMS_OUTPUT.PUT_LINE('statement trigger');
END;
/
CREATE OR REPLACE TRIGGER emp_row
AFTER UPDATE ON emp
FOR EACH ROW
WHEN (NEW.salary > 200)
BEGIN
  DBMS_OUTPUT.PUT_LINE('row trigger: ' || :NEW.name);
END;
/
UPDATE emp SET salary = salary + 1;
PROMPT -- no rows:
UPDATE emp SET salary = salary WHERE id = 0;
ROLLBACK;
DROP TRIGGER emp_stmt;
DROP TRIGGER emp_row;
```

```text
Trigger created.

Trigger created.

row trigger: Bob
row trigger: Cid
row trigger: Dan
statement trigger

4 rows updated.

-- no rows:
statement trigger

0 rows updated.

Rollback complete.

Trigger dropped.

Trigger dropped.
```

Операторный триггер срабатывает один раз — даже если строк ноль. Строчный — для каждой строки, `WHEN` отсеивает строки до запуска тела.

## Мутирующая таблица

```sql
CREATE OR REPLACE TRIGGER emp_limit
AFTER UPDATE OF salary ON emp
FOR EACH ROW
DECLARE
  v_total NUMBER;
BEGIN
  SELECT SUM(salary) INTO v_total FROM emp WHERE dept = :NEW.dept;
END;
/
UPDATE emp SET salary = salary + 1 WHERE dept = 10;
```

```text
Trigger created.

UPDATE emp SET salary = salary + 1 WHERE dept = 10
       *
ERROR at line 1:
ORA-04091: table LEARN.EMP is mutating, trigger/function may not see it
ORA-06512: at "LEARN.EMP_LIMIT", line 4
ORA-04088: error during execution of trigger 'LEARN.EMP_LIMIT'
Help: https://docs.oracle.com/error-help/db/ora-04091/
```

Строчный триггер не может читать таблицу, которую сейчас меняет оператор: её состояние промежуточное.

## Составной триггер

```sql
CREATE OR REPLACE TRIGGER emp_limit
FOR INSERT OR UPDATE OF salary, dept ON emp
COMPOUND TRIGGER
  TYPE t_depts IS TABLE OF BOOLEAN INDEX BY PLS_INTEGER;
  g_depts t_depts;

  AFTER EACH ROW IS
  BEGIN
    g_depts(:NEW.dept) := TRUE;
  END AFTER EACH ROW;

  AFTER STATEMENT IS
    v_dept  PLS_INTEGER := g_depts.FIRST;
    v_total NUMBER;
  BEGIN
    WHILE v_dept IS NOT NULL LOOP
      SELECT SUM(salary) INTO v_total FROM emp WHERE dept = v_dept;
      IF v_total > 500 THEN
        RAISE_APPLICATION_ERROR(-20020, 'budget of department ' || v_dept || ' exceeded: ' || v_total);
      END IF;
      v_dept := g_depts.NEXT(v_dept);
    END LOOP;
  END AFTER STATEMENT;
END;
/
UPDATE emp SET salary = salary + 10 WHERE dept = 10;
UPDATE emp SET salary = salary + 500 WHERE dept = 10;
SELECT id, salary FROM emp ORDER BY id;
ROLLBACK;
```

```text
Trigger created.

2 rows updated.

UPDATE emp SET salary = salary + 500 WHERE dept = 10
       *
ERROR at line 1:
ORA-20020: budget of department 10 exceeded: 1320
ORA-06512: at "LEARN.EMP_LIMIT", line 17
ORA-04088: error during execution of trigger 'LEARN.EMP_LIMIT'

        ID     SALARY
---------- ----------
         1        110
         2        210
         3        300
         4        400

Rollback complete.
```

`COMPOUND TRIGGER` собирает затронутые отделы построчно, а проверяет после оператора, когда таблица устойчива. Учтите: проверка не защищает от двух одновременных транзакций — каждая видит только свои изменения. Для правил между строками нужна блокировка (например, `SELECT … FOR UPDATE` строки отдела).

## `INSTEAD OF`

```sql
DROP TRIGGER emp_limit;
CREATE TABLE dept (id NUMBER PRIMARY KEY, title VARCHAR2(20));
INSERT INTO dept VALUES (10, 'Sales');
INSERT INTO dept VALUES (20, 'IT');
CREATE OR REPLACE VIEW emp_view AS
  SELECT e.id, e.name, d.title FROM emp e JOIN dept d ON d.id = e.dept;
CREATE OR REPLACE TRIGGER emp_view_ins
INSTEAD OF INSERT ON emp_view
FOR EACH ROW
DECLARE
  v_dept dept.id%TYPE;
BEGIN
  SELECT id INTO v_dept FROM dept WHERE title = :NEW.title;
  INSERT INTO emp (id, name, dept, salary) VALUES (:NEW.id, :NEW.name, v_dept, 0);
END;
/
INSERT INTO emp_view VALUES (5, 'eva', 'IT');
SELECT * FROM emp_view WHERE id = 5;
ROLLBACK;
```

```text
Trigger dropped.

Table created.

1 row created.

1 row created.

View created.

Trigger created.

1 row created.

        ID NAME                                          TITLE
---------- --------------------------------------------- --------------------
         5 Eva                                           IT

Rollback complete.
```

## Частые ошибки

- Бизнес-логика, спрятанная в триггерах: запрос делает больше, чем написано.
- Цепочки триггеров, меняющих друг друга.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [PL/SQL Language Reference: Triggers](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-triggers.html)
- [SQL Language Reference: CREATE TRIGGER](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/CREATE-TRIGGER.html)
