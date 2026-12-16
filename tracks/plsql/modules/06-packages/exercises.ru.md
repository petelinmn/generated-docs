---
title: "Упражнения: пакеты"
lang: ru
track: plsql
kind: module
doc: exercises
slug: 06-packages
part: 2
tags: [plsql, package, encapsulation, package-state, overloading, dependency]
status: draft
updated: 2026-12-16
---

# Упражнения: пакеты

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. API таблицы

Напишите пакет с повышением зарплаты и суммой.

<details><summary>Подсказка</summary>

Приватная проверка в теле.

</details>

<details><summary>Решение</summary>

```sql
CREATE TABLE emp (id NUMBER PRIMARY KEY, name VARCHAR2(20), salary NUMBER(8,2));
INSERT INTO emp VALUES (1, 'Ann', 100);
INSERT INTO emp VALUES (2, 'Bob', 90);
COMMIT;
CREATE OR REPLACE PACKAGE emp_api IS
  c_max_raise CONSTANT NUMBER := 50;
  e_too_much EXCEPTION;
  PROCEDURE raise_salary(p_id emp.id%TYPE, p_percent NUMBER);
  FUNCTION total RETURN NUMBER;
END emp_api;
/
```

```sql
CREATE OR REPLACE PACKAGE BODY emp_api IS
  PROCEDURE check_percent(p_percent NUMBER) IS  -- private: not in the specification
  BEGIN
    IF p_percent > c_max_raise THEN
      RAISE e_too_much;
    END IF;
  END;

  PROCEDURE raise_salary(p_id emp.id%TYPE, p_percent NUMBER) IS
  BEGIN
    check_percent(p_percent);
    UPDATE emp SET salary = salary * (1 + p_percent / 100) WHERE id = p_id;
  END;

  FUNCTION total RETURN NUMBER IS
    v NUMBER;
  BEGIN
    SELECT SUM(salary) INTO v FROM emp;
    RETURN v;
  END;
END emp_api;
/
BEGIN
  emp_api.raise_salary(1, 10);
  DBMS_OUTPUT.PUT_LINE('total ' || emp_api.total);
  emp_api.raise_salary(1, 80);
EXCEPTION
  WHEN emp_api.e_too_much THEN DBMS_OUTPUT.PUT_LINE('raise is above ' || emp_api.c_max_raise);
END;
/
ROLLBACK;
```

</details>

## 2. Состояние

Покажите, что счётчик не откатывается.

<details><summary>Подсказка</summary>

Переменная в теле.

</details>

<details><summary>Решение</summary>

```sql
CREATE OR REPLACE PACKAGE counter IS
  PROCEDURE hit;
  FUNCTION hits RETURN NUMBER;
END;
/
CREATE OR REPLACE PACKAGE BODY counter IS
  g_hits NUMBER := 0;
  PROCEDURE hit IS BEGIN g_hits := g_hits + 1; END;
  FUNCTION hits RETURN NUMBER IS BEGIN RETURN g_hits; END;
END;
/
EXEC counter.hit
EXEC counter.hit
ROLLBACK;
SELECT counter.hits AS hits FROM dual;
```

</details>

## 3. Перегрузка

Одна функция `show` для числа, даты и строки.

<details><summary>Подсказка</summary>

Разные типы параметра.

</details>

<details><summary>Решение</summary>

```sql
CREATE OR REPLACE PACKAGE fmt IS
  FUNCTION show(p NUMBER) RETURN VARCHAR2;
  FUNCTION show(p DATE) RETURN VARCHAR2;
  FUNCTION show(p VARCHAR2) RETURN VARCHAR2;
END;
/
CREATE OR REPLACE PACKAGE BODY fmt IS
  FUNCTION show(p NUMBER) RETURN VARCHAR2 IS BEGIN RETURN 'number ' || p; END;
  FUNCTION show(p DATE) RETURN VARCHAR2 IS BEGIN RETURN 'date ' || TO_CHAR(p, 'DD.MM.YYYY'); END;
  FUNCTION show(p VARCHAR2) RETURN VARCHAR2 IS BEGIN RETURN 'string ' || p; END;
END;
/
BEGIN
  DBMS_OUTPUT.PUT_LINE(fmt.show(5));
  DBMS_OUTPUT.PUT_LINE(fmt.show(DATE '2026-12-16'));
  DBMS_OUTPUT.PUT_LINE(fmt.show('5'));
  DBMS_OUTPUT.PUT_LINE(fmt.show(NULL));
END;
/
```

</details>
