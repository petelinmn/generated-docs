---
title: "Упражнения: sQL внутри PL/SQL"
lang: ru
track: plsql
kind: module
doc: exercises
slug: 02-sql-in-plsql
part: 1
tags: [plsql, select-into, dml, merge, sql-rowcount, type-attribute, transaction, code-review]
status: draft
updated: 2026-12-16
---

# Упражнения: sQL внутри PL/SQL

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Поднять зарплату

Повысьте зарплату отделу и выведите число изменённых строк.

<details><summary>Подсказка</summary>

`SQL%ROWCOUNT`.

</details>

<details><summary>Решение</summary>

```sql
DECLARE
  v_total emp.salary%TYPE;
BEGIN
  UPDATE emp SET salary = salary + 10 WHERE dept = 'dev';
  DBMS_OUTPUT.PUT_LINE('updated ' || SQL%ROWCOUNT);
  UPDATE emp SET salary = salary WHERE id = 99;
  DBMS_OUTPUT.PUT_LINE('found: ' || CASE WHEN SQL%FOUND THEN 'yes' ELSE 'no' END);
  UPDATE emp SET salary = salary + 5 WHERE id = 3 RETURNING salary INTO v_total;
  DBMS_OUTPUT.PUT_LINE('returning ' || v_total);
  ROLLBACK;
END;
/
```

</details>

## 2. Вставить или обновить

Напишите процедуру сохранения сотрудника без `COMMIT`.

<details><summary>Подсказка</summary>

`MERGE … USING (SELECT … FROM dual)`.

</details>

<details><summary>Решение</summary>

```sql
CREATE OR REPLACE PROCEDURE save_emp(p_id emp.id%TYPE, p_name emp.name%TYPE) IS
BEGIN
  MERGE INTO emp t
  USING (SELECT p_id AS id, p_name AS name FROM dual) s
  ON (t.id = s.id)
  WHEN MATCHED THEN UPDATE SET t.name = s.name
  WHEN NOT MATCHED THEN INSERT VALUES (s.id, s.name);
END;
/
EXEC save_emp(4, 'Dan')
EXEC save_emp(4, 'Daniel')
SELECT id, name FROM emp WHERE id = 4;
ROLLBACK;
```

</details>

## 3. Ошибка «не найден»

Удаление несуществующего сотрудника должно сообщать об ошибке.

<details><summary>Подсказка</summary>

`RAISE_APPLICATION_ERROR`.

</details>

<details><summary>Решение</summary>

```sql
CREATE OR REPLACE PROCEDURE remove_emp(p_id emp.id%TYPE) IS
BEGIN
  DELETE FROM emp e WHERE e.id = p_id;
  IF SQL%ROWCOUNT = 0 THEN
    RAISE_APPLICATION_ERROR(-20002, 'no employee ' || p_id);
  END IF;
END;
/
EXEC remove_emp(2)
SELECT id, name FROM emp ORDER BY id;
EXEC remove_emp(2)
ROLLBACK;
```

</details>
