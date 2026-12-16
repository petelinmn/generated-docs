---
title: "Пакеты: продвинутая теория"
lang: ru
track: plsql
kind: module
doc: advanced
slug: 06-packages
part: 2
tags: [plsql, package, encapsulation, package-state, overloading, dependency]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Пакеты: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Пакет `emp_api` из базовой теории:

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

## Состояние сеанса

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

```text
Package created.

Package body created.

PL/SQL procedure successfully completed.

PL/SQL procedure successfully completed.

Rollback complete.

      HITS
----------
         2
```

Переменная пакета хранит значение между вызовами и **не откатывается** `ROLLBACK`. У каждого сеанса своя копия.

```sql
CREATE OR REPLACE PACKAGE BODY counter IS
  g_hits NUMBER := 0;
  PROCEDURE hit IS BEGIN g_hits := g_hits + 2; END;
  FUNCTION hits RETURN NUMBER IS BEGIN RETURN g_hits; END;
END;
/
SELECT counter.hits AS hits FROM dual;
```

```text
Package body created.

      HITS
----------
         0
```

После перекомпиляции тела состояние потеряно. В пулах соединений это даёт и обратную проблему: значения «прошлого пользователя» достаются следующему запросу.

## Перегрузка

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

```text
Package created.

Package body created.

  DBMS_OUTPUT.PUT_LINE(fmt.show(NULL));
                       *
ERROR at line 5:
ORA-06550: line 5, column 24:
PLS-00307: too many declarations of 'SHOW' match this call
ORA-06550: line 5, column 3:
PL/SQL: Statement ignored
Help: https://docs.oracle.com/error-help/db/ora-06550/
```

Одно имя с разными типами параметров. Вызов с `NULL` неоднозначен — нужен `CAST`.

## Инициализация

```sql
CREATE OR REPLACE PACKAGE settings IS
  FUNCTION rate RETURN NUMBER;
END;
/
CREATE OR REPLACE PACKAGE BODY settings IS
  g_rate NUMBER;
  FUNCTION rate RETURN NUMBER IS BEGIN RETURN g_rate; END;
BEGIN
  DBMS_OUTPUT.PUT_LINE('initializing once per session');
  g_rate := 0.2;
END;
/
BEGIN
  DBMS_OUTPUT.PUT_LINE(settings.rate);
  DBMS_OUTPUT.PUT_LINE(settings.rate);
END;
/
```

```text
Package created.

Package body created.

initializing once per session
.2
.2

PL/SQL procedure successfully completed.
```

Блок в конце тела выполняется один раз за сессию, при первом обращении к пакету.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [PL/SQL Language Reference: Packages](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-packages.html)
