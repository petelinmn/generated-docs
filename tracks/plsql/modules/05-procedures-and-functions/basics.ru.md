---
title: "Процедуры и функции: базовая теория"
lang: ru
track: plsql
kind: module
doc: basics
slug: 05-procedures-and-functions
part: 1
tags: [plsql, procedure, function, parameter-modes, authid, deterministic]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Процедуры и функции: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Исключения](../04-exceptions/basics.ru.md) · **Время:** ~3 ч

Модуль о параметрах, функциях в SQL и правах. Вывод скопирован из запуска в SQL\*Plus на Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) в отдельной пустой схеме. Блоки выполняются по порядку в одной сессии: следующий использует объекты предыдущих.

## Данные примера

```sql
CREATE TABLE emp (id NUMBER PRIMARY KEY, name VARCHAR2(20), salary NUMBER(8,2));
INSERT INTO emp VALUES (1, 'Ann', 100);
INSERT INTO emp VALUES (2, 'Bob', 90);
COMMIT;
```

```text
Table created.

1 row created.

1 row created.

Commit complete.
```

## Процедура и параметры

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

```text
Procedure created.

default: 110
named: 135

PL/SQL procedure successfully completed.
```

`DEFAULT` делает параметр необязательным. Именованная запись `p_id => 2` не зависит от порядка. `RETURNING … INTO` отдаёт новое значение.

## Функция

```sql
CREATE OR REPLACE FUNCTION yearly(p_salary NUMBER) RETURN NUMBER DETERMINISTIC IS
BEGIN
  RETURN p_salary * 12;
END;
/
SELECT name, yearly(salary) AS per_year FROM emp ORDER BY id;
```

```text
Function created.

NAME                                 PER_YEAR
---------------------------------- ----------
Ann                                      1200
Bob                                      1080
```

Функцию можно вызвать из SQL, если она не меняет данные и работает с типами SQL.

## Что запомнить

- Функция возвращает значение, процедура действует
- `IN`, `OUT`, `IN OUT`
- Именованные аргументы читаемее
- Права по умолчанию — владельца
- Функция в SQL не меняет данные
- `DETERMINISTIC` — обещание

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [PL/SQL Language Reference: Subprograms](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-subprograms.html)
- [PL/SQL Language Reference: Invoker and Definer Rights](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-subprograms.html)
