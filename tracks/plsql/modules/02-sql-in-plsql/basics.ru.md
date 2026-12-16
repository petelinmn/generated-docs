---
title: "SQL внутри PL/SQL: базовая теория"
lang: ru
track: plsql
kind: module
doc: basics
slug: 02-sql-in-plsql
part: 1
tags: [plsql, select-into, dml, merge, sql-rowcount, type-attribute, transaction, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# SQL внутри PL/SQL: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Основы языка PL/SQL](../01-language-basics/basics.ru.md), [SQL: изменение данных](../../../sql/modules/05-data-modification/basics.ru.md) · **Время:** ~3 ч

Модуль о том, как получать и менять данные из блока. Вывод скопирован из запуска в SQL\*Plus на Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) в отдельной пустой схеме. Блоки выполняются по порядку в одной сессии: следующий использует объекты предыдущих.

## Данные примера

```sql
CREATE TABLE emp (id NUMBER PRIMARY KEY, name VARCHAR2(20), dept VARCHAR2(10), salary NUMBER(8,2));
INSERT INTO emp VALUES (1, 'Ann', 'dev', 100);
INSERT INTO emp VALUES (2, 'Bob', 'dev', 90);
INSERT INTO emp VALUES (3, 'Eve', 'ops', 80);
COMMIT;
```

```text
Table created.

1 row created.

1 row created.

1 row created.

Commit complete.
```

## SELECT INTO

```sql
DECLARE
  v_name emp.name%TYPE;
  v_row  emp%ROWTYPE;
BEGIN
  SELECT name INTO v_name FROM emp WHERE id = 1;
  SELECT * INTO v_row FROM emp WHERE id = 2;
  DBMS_OUTPUT.PUT_LINE(v_name || ', ' || v_row.name || ' earns ' || v_row.salary);
END;
/
```

```text
Ann, Bob earns 90

PL/SQL procedure successfully completed.
```

`%TYPE` берёт тип столбца, `%ROWTYPE` — всей строки: изменится таблица — код менять не придётся.

## Ровно одна строка

```sql
DECLARE
  v_name emp.name%TYPE;
BEGIN
  BEGIN
    SELECT name INTO v_name FROM emp WHERE id = 99;
  EXCEPTION WHEN NO_DATA_FOUND THEN DBMS_OUTPUT.PUT_LINE('no row');
  END;
  BEGIN
    SELECT name INTO v_name FROM emp WHERE dept = 'dev';
  EXCEPTION WHEN TOO_MANY_ROWS THEN DBMS_OUTPUT.PUT_LINE('more than one row');
  END;
  SELECT MAX(name) INTO v_name FROM emp WHERE id = 99;
  DBMS_OUTPUT.PUT_LINE('aggregate returns ' || NVL(v_name, 'NULL'));
END;
/
```

```text
no row
more than one row
aggregate returns NULL

PL/SQL procedure successfully completed.
```

Нет строк — `NO_DATA_FOUND`, больше одной — `TOO_MANY_ROWS`. Агрегат без `GROUP BY` всегда возвращает одну строку, поэтому исключения нет, а значение — `NULL`.

## DML и его результат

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

```text
updated 2
found: no
returning 85

PL/SQL procedure successfully completed.
```

`SQL%ROWCOUNT` и `SQL%FOUND` относятся к **последнему** SQL-оператору. `UPDATE` без подходящих строк не ошибка — проверяйте счётчик сами. `RETURNING … INTO` отдаёт новое значение без второго запроса.

## Что запомнить

- `SELECT INTO` — ровно одна строка
- Типы берите через `%TYPE`
- Результат DML — в `SQL%ROWCOUNT`
- Столбец побеждает переменную с тем же именем
- Транзакцией управляет вызывающий
- Один оператор лучше «проверил и изменил»

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [PL/SQL Language Reference: Static SQL](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/static-sql.html)
- [PL/SQL Language Reference: Data Types](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-data-types.html)
- [PL/SQL Language Reference: Error Handling](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-error-handling.html)
- [PL/SQL Language Reference: Language Fundamentals (name resolution)](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-language-fundamentals.html)
