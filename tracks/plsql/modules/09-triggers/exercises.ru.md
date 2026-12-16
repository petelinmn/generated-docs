---
title: "Упражнения: триггеры"
lang: ru
track: plsql
kind: module
doc: exercises
slug: 09-triggers
part: 2
tags: [plsql, trigger, compound-trigger, mutating-table, instead-of, audit, code-review]
status: draft
updated: 2026-12-16
---

# Упражнения: триггеры

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Нормализация

Приведите имя к виду с заглавной буквы до записи.

<details><summary>Подсказка</summary>

`BEFORE … FOR EACH ROW`.

</details>

<details><summary>Решение</summary>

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

</details>

## 2. Аудит

Записывайте действие и зарплату до и после.

<details><summary>Подсказка</summary>

Действие — в переменную.

</details>

<details><summary>Решение</summary>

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

</details>

## 3. Бюджет отдела

Запретите сумму зарплат отдела больше 500 без ORA-04091.

<details><summary>Подсказка</summary>

Составной триггер.

</details>

<details><summary>Решение</summary>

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

</details>
