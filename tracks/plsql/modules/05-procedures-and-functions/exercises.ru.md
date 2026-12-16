---
title: "Упражнения: процедуры и функции"
lang: ru
track: plsql
kind: module
doc: exercises
slug: 05-procedures-and-functions
part: 1
tags: [plsql, procedure, function, parameter-modes, authid, deterministic]
status: draft
updated: 2026-12-16
---

# Упражнения: процедуры и функции

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Значения по умолчанию

Напишите процедуру повышения зарплаты с процентом по умолчанию и новым значением в `OUT`.

<details><summary>Подсказка</summary>

`RETURNING … INTO`.

</details>

<details><summary>Решение</summary>

```sql
CREATE OR REPLACE PROCEDURE raise_salary(
  p_id      IN  emp.id%TYPE,
  p_percent IN  NUMBER DEFAULT 10,
  p_new     OUT emp.salary%TYPE) IS
BEGIN
  UPDATE emp SET salary = salary * (1 + p_percent / 100) WHERE id = p_id
  RETURNING salary INTO p_new;
END;
/
DECLARE
  v NUMBER;
BEGIN
  raise_salary(1, p_new => v);
  DBMS_OUTPUT.PUT_LINE('default: ' || v);
  raise_salary(p_new => v, p_id => 2, p_percent => 50);
  DBMS_OUTPUT.PUT_LINE('named: ' || v);
  ROLLBACK;
END;
/
```

</details>

## 2. Функция в SQL

Верните годовую зарплату в запросе.

<details><summary>Подсказка</summary>

`DETERMINISTIC`.

</details>

<details><summary>Решение</summary>

```sql
CREATE OR REPLACE FUNCTION yearly(p_salary NUMBER) RETURN NUMBER DETERMINISTIC IS
BEGIN
  RETURN p_salary * 12;
END;
/
SELECT name, yearly(salary) AS per_year FROM emp ORDER BY id;
```

</details>

## 3. Взаимная рекурсия

Напишите `is_even` и `is_odd`.

<details><summary>Подсказка</summary>

Предварительное объявление.

</details>

<details><summary>Решение</summary>

```sql
DECLARE
  FUNCTION is_even(n PLS_INTEGER) RETURN BOOLEAN;
  FUNCTION is_odd(n PLS_INTEGER) RETURN BOOLEAN IS
  BEGIN
    RETURN n <> 0 AND is_even(n - 1);
  END;
  FUNCTION is_even(n PLS_INTEGER) RETURN BOOLEAN IS
  BEGIN
    RETURN n = 0 OR is_odd(n - 1);
  END;
BEGIN
  DBMS_OUTPUT.PUT_LINE(CASE WHEN is_even(10) THEN '10 is even' ELSE '10 is odd' END);
END;
/
```

</details>
