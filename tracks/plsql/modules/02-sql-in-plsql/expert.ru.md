---
title: "SQL внутри PL/SQL: экспертная теория"
lang: ru
track: plsql
kind: module
doc: expert
slug: 02-sql-in-plsql
part: 1
tags: [plsql, select-into, dml, merge, sql-rowcount, type-attribute, transaction, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# SQL внутри PL/SQL: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Статический SQL

Операторы SQL в коде проверяются при компиляции: несуществующий столбец — ошибка компиляции, а не выполнения. Переменные PL/SQL в них автоматически становятся связанными переменными.

## Зависимости и инвалидация

Компилятор запоминает, от каких объектов зависит код. Изменение таблицы помечает зависимые объекты `INVALID`, и они перекомпилируются при следующем вызове.

```sql
CREATE TABLE emp (id NUMBER PRIMARY KEY, name VARCHAR2(20), salary NUMBER(8,2));
INSERT INTO emp VALUES (1, 'Ann', 100);
COMMIT;
```

```text
Table created.

1 row created.

Commit complete.
```

```sql
CREATE OR REPLACE PROCEDURE show_first IS
  v emp%ROWTYPE;
BEGIN
  SELECT * INTO v FROM emp WHERE id = 1;
  DBMS_OUTPUT.PUT_LINE(v.name);
END;
/
SELECT status FROM user_objects WHERE object_name = 'SHOW_FIRST';
ALTER TABLE emp MODIFY name VARCHAR2(50);
SELECT status FROM user_objects WHERE object_name = 'SHOW_FIRST';
EXEC show_first
SELECT status FROM user_objects WHERE object_name = 'SHOW_FIRST';
```

```text
Procedure created.

STATUS
-------
VALID

Table altered.

STATUS
-------
INVALID

Ann

PL/SQL procedure successfully completed.

STATUS
-------
VALID
```

## Атомарность вызова

```sql
CREATE OR REPLACE PROCEDURE add_two IS
BEGIN
  INSERT INTO emp VALUES (10, 'x', 1);
  INSERT INTO emp VALUES (1, 'dup', 1);
END;
/
EXEC add_two
SELECT COUNT(*) AS employees FROM emp;
```

```text
Procedure created.

BEGIN add_two; END;

*
ERROR at line 1:
ORA-00001: unique constraint (LEARN.SYS_C008903) violated on table LEARN.EMP columns (ID)
ORA-03301: (ORA-00001 details) row with column values (ID:1) already exists
ORA-06512: at "LEARN.ADD_TWO", line 4
ORA-06512: at line 1
Help: https://docs.oracle.com/error-help/db/ora-00001/

 EMPLOYEES
----------
         1
```

Необработанное исключение откатывает всё, что сделал внешний вызов. Но стоит его перехватить — и сделанное до ошибки **остаётся**:

```sql
BEGIN
  add_two;
EXCEPTION WHEN OTHERS THEN
  DBMS_OUTPUT.PUT_LINE('caught ' || SQLCODE);
END;
/
SELECT COUNT(*) AS employees FROM emp;
ROLLBACK;
```

```text
caught -1

PL/SQL procedure successfully completed.

 EMPLOYEES
----------
         2

Rollback complete.
```

## Справочник

| Конструкция | Значение |
|---|---|
| `SELECT … INTO v1, v2` | ровно одна строка |
| `SELECT … BULK COLLECT INTO coll` | все строки в коллекцию |
| `INSERT … RETURNING … INTO` | значения вставленной строки |
| `SQL%ROWCOUNT` | число строк последнего DML |
| `SQL%FOUND`, `SQL%NOTFOUND` | были ли строки |
| `UPDATE … SET ROW = record` | обновить всю строку из записи |
| `INSERT INTO t VALUES record` | вставить запись `%ROWTYPE` |
| `SAVEPOINT`, `ROLLBACK TO` | частичный откат |

| Что в статическом SQL | Можно? |
|---|---|
| DML, `SELECT`, `MERGE`, управление транзакциями | да |
| DDL (`CREATE`, `TRUNCATE`) | только через `EXECUTE IMMEDIATE` |
| переменная вместо имени таблицы | только динамический SQL |

## Подвохи

### Подвох 1. `NO_DATA_FOUND` в функции, вызванной из SQL, исчезает

SQL-движок трактует это исключение как «нет данных» и возвращает `NULL`; тот же вызов из PL/SQL падает.

```sql
CREATE TABLE emp (id NUMBER PRIMARY KEY, name VARCHAR2(20), salary NUMBER(8,2));
INSERT INTO emp VALUES (1, 'Ann', 100);
COMMIT;
```

```sql
CREATE OR REPLACE FUNCTION emp_name(p_id NUMBER) RETURN VARCHAR2 IS
  v_name emp.name%TYPE;
BEGIN
  SELECT name INTO v_name FROM emp WHERE id = p_id;
  RETURN v_name;
END;
/
SELECT NVL(emp_name(99), 'NULL, no error') AS from_sql FROM dual;
BEGIN
  DBMS_OUTPUT.PUT_LINE(emp_name(99));
END;
/
```

```text
Function created.

FROM_SQL
----------------
NULL, no error

BEGIN
*
ERROR at line 1:
ORA-01403: no data found
ORA-06512: at "LEARN.EMP_NAME", line 4
ORA-06512: at line 2
Help: https://docs.oracle.com/error-help/db/ora-01403/
```

### Подвох 2. Неудачный `SELECT INTO` не меняет переменную

Значение остаётся прежним, а не становится `NULL`. В цикле это даёт «значение с прошлой итерации».

```sql
DECLARE
  v_name emp.name%TYPE := 'before';
BEGIN
  BEGIN
    SELECT name INTO v_name FROM emp WHERE id = 99;
  EXCEPTION WHEN NO_DATA_FOUND THEN NULL;
  END;
  DBMS_OUTPUT.PUT_LINE('value is still ' || v_name);
END;
/
```

```text
value is still before

PL/SQL procedure successfully completed.
```

### Подвох 3. Переменная с именем столбца

Из продвинутой теории: условие выбирает все строки. С `DELETE` это удаление всей таблицы (пример ревью 1).

## Чек-лист code review

- [ ] Параметры и переменные не совпадают с именами столбцов
- [ ] Типы взяты через `%TYPE`/`%ROWTYPE`
- [ ] Каждый `SELECT INTO` продуман на ноль и несколько строк
- [ ] После `UPDATE`/`DELETE` проверен `SQL%ROWCOUNT`, где это важно
- [ ] Процедура не делает `COMMIT` за вызывающего
- [ ] Нет построчной логики там, где хватает одного оператора

## Пример code review 1: параметр с именем столбца

Плохой код:

```sql
CREATE TABLE emp (id NUMBER PRIMARY KEY, name VARCHAR2(20));
INSERT INTO emp VALUES (1, 'Ann');
INSERT INTO emp VALUES (2, 'Bob');
INSERT INTO emp VALUES (3, 'Eve');
COMMIT;
CREATE OR REPLACE PROCEDURE remove_emp(id NUMBER) IS
BEGIN
  DELETE FROM emp WHERE id = id;
  DBMS_OUTPUT.PUT_LINE('deleted ' || SQL%ROWCOUNT);
END;
/
EXEC remove_emp(2)
ROLLBACK;
```

```text
Table created.

1 row created.

1 row created.

1 row created.

Commit complete.

Procedure created.

deleted 3

PL/SQL procedure successfully completed.

Rollback complete.
```

Замечания: `id = id` истинно для каждой строки с непустым `id` — удалены все три.

Исправленный код:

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

```text
Procedure created.

PL/SQL procedure successfully completed.

        ID NAME
---------- --------------------------
         1 Ann
         3 Eve

BEGIN remove_emp(2); END;

*
ERROR at line 1:
ORA-20002: no employee 2
ORA-06512: at "LEARN.REMOVE_EMP", line 5
ORA-06512: at line 1

Rollback complete.
```

## Пример code review 2: «проверил — вставил» с `COMMIT`

Плохой код (компилируется и на одном пользователе работает):

```sql
CREATE OR REPLACE PROCEDURE save_emp(p_id emp.id%TYPE, p_name emp.name%TYPE) IS
  v_count NUMBER;
BEGIN
  SELECT COUNT(*) INTO v_count FROM emp WHERE id = p_id;
  IF v_count = 0 THEN
    INSERT INTO emp VALUES (p_id, p_name);
  ELSE
    UPDATE emp SET name = p_name WHERE id = p_id;
  END IF;
  COMMIT;
END;
/
```

```text
Procedure created.
```

Замечания: два сеанса оба увидят `v_count = 0`, и второй получит ORA-00001; лишний запрос; `COMMIT` фиксирует и чужую работу вызывающего.

Исправленный код:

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

```text
Procedure created.

PL/SQL procedure successfully completed.

PL/SQL procedure successfully completed.

        ID NAME
---------- --------------------------
         4 Daniel

Rollback complete.
```

`MERGE` тоже не снимает гонку полностью: при одновременной вставке одного ключа один сеанс получит ORA-00001, и его обрабатывают повтором. Но лишний запрос и `COMMIT` исчезли.

## Вопросы с собеседований

**1. Что будет, если `SELECT INTO` не нашёл строк?**

<details><summary>Ответ</summary>

`NO_DATA_FOUND`.

</details>

**2. А `SELECT MAX(x) INTO` по пустому набору?**

<details><summary>Ответ</summary>

Одна строка со значением `NULL`, исключения нет.

</details>

**3. Зачем `%TYPE`?**

<details><summary>Ответ</summary>

Тип следует за столбцом, меньше ошибок длины и переделок.

</details>

**4. Что показывает `SQL%ROWCOUNT`?**

<details><summary>Ответ</summary>

Число строк последнего SQL-оператора.

</details>

**5. Как выполнить DDL из PL/SQL?**

<details><summary>Ответ</summary>

`EXECUTE IMMEDIATE`; помните о неявном `COMMIT`.

</details>

**6. Подвох: что вернёт из `SELECT` функция, в которой случился `NO_DATA_FOUND`?**

<details><summary>Ответ</summary>

`NULL` без ошибки.

</details>

**7. Откатывается ли вставка, если исключение перехвачено?**

<details><summary>Ответ</summary>

Нет: откатывается только упавший оператор.

</details>

**8. Что такое инвалидация объектов?**

<details><summary>Ответ</summary>

После изменения зависимости объект становится `INVALID` и перекомпилируется при обращении.

</details>

**9. Почему `COMMIT` в процедуре — плохо?**

<details><summary>Ответ</summary>

Границы транзакции определяет вызывающий.

</details>

**10. Чем `MERGE` лучше двух операторов?**

<details><summary>Ответ</summary>

Один проход и одна атомарная операция, но конфликт ключей при гонке всё равно возможен.

</details>

## Шпаргалка

```text
SELECT INTO: 0 rows -> NO_DATA_FOUND, >1 -> TOO_MANY_ROWS
%TYPE / %ROWTYPE
SQL%ROWCOUNT after DML
p_ parameters, v_ variables (column wins)
RETURNING ... INTO
no COMMIT in reusable procedures
NO_DATA_FOUND is silent when called from SQL
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [PL/SQL Language Reference: Static SQL](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/static-sql.html)
- [PL/SQL Language Reference: Data Types](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-data-types.html)
- [PL/SQL Language Reference: Error Handling](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-error-handling.html)
- [PL/SQL Language Reference: Language Fundamentals (name resolution)](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-language-fundamentals.html)
