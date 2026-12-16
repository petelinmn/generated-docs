---
title: "Коллекции и записи: продвинутая теория"
lang: ru
track: plsql
kind: module
doc: advanced
slug: 07-collections-and-records
part: 2
tags: [plsql, collection, associative-array, nested-table, varray, record, multiset]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Коллекции и записи: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## `VARRAY`

```sql
DECLARE
  TYPE t_three IS VARRAY(3) OF NUMBER;
  v t_three := t_three(1, 2);
BEGIN
  v.EXTEND;
  v(3) := 3;
  DBMS_OUTPUT.PUT_LINE('limit=' || v.LIMIT || ' count=' || v.COUNT);
  v.EXTEND;
END;
/
```

```text
limit=3 count=3
DECLARE
*
ERROR at line 1:
ORA-06532: subscript outside of limit
ORA-06512: at line 8
Help: https://docs.oracle.com/error-help/db/ora-06532/
```

Предел задан в типе: расширить сверх него нельзя.

## Ошибки коллекций

```sql
DECLARE
  TYPE t IS TABLE OF NUMBER;
  v_null t;
  v_one  t := t(1);
  TYPE a IS TABLE OF NUMBER INDEX BY PLS_INTEGER;
  v_a a;
BEGIN
  BEGIN v_null.EXTEND;
  EXCEPTION WHEN COLLECTION_IS_NULL THEN DBMS_OUTPUT.PUT_LINE('COLLECTION_IS_NULL'); END;
  BEGIN v_one(2) := 2;
  EXCEPTION WHEN SUBSCRIPT_BEYOND_COUNT THEN DBMS_OUTPUT.PUT_LINE('SUBSCRIPT_BEYOND_COUNT'); END;
  BEGIN DBMS_OUTPUT.PUT_LINE(v_a(1));
  EXCEPTION WHEN NO_DATA_FOUND THEN DBMS_OUTPUT.PUT_LINE('NO_DATA_FOUND'); END;
  DBMS_OUTPUT.PUT_LINE('empty FIRST is ' || NVL(TO_CHAR(v_a.FIRST), 'NULL'));
END;
/
```

```text
COLLECTION_IS_NULL
SUBSCRIPT_BEYOND_COUNT
NO_DATA_FOUND
empty FIRST is NULL

PL/SQL procedure successfully completed.
```

Nested table и `VARRAY` до инициализации конструктором равны `NULL`; ассоциативный массив инициализировать не нужно.

## Коллекции в SQL

Таблица `emp` из базовой теории:

```sql
CREATE TABLE emp (id NUMBER PRIMARY KEY, name VARCHAR2(20), dept VARCHAR2(10));
INSERT INTO emp VALUES (1, 'Ann', 'dev');
INSERT INTO emp VALUES (2, 'Bob', 'ops');
COMMIT;
DECLARE
  TYPE t_person IS RECORD (name emp.name%TYPE, age PLS_INTEGER := 0);
  a t_person;
  b t_person;
BEGIN
  a.name := 'Kim';
  b := a;
  b.name := 'Lee';
  DBMS_OUTPUT.PUT_LINE(a.name || ' ' || b.name || ' ' || b.age);
END;
/
```

```sql
CREATE OR REPLACE TYPE t_ids AS TABLE OF NUMBER;
/
DECLARE
  v_ids t_ids := t_ids(2, 1);
BEGIN
  FOR r IN (SELECT e.name FROM emp e JOIN TABLE(v_ids) x ON x.COLUMN_VALUE = e.id ORDER BY e.name) LOOP
    DBMS_OUTPUT.PUT_LINE(r.name);
  END LOOP;
  FOR r IN (SELECT name FROM emp WHERE id MEMBER OF v_ids AND dept = 'dev') LOOP
    DBMS_OUTPUT.PUT_LINE('member: ' || r.name);
  END LOOP;
END;
/
```

```text
Type created.

Ann
Bob
member: Ann

PL/SQL procedure successfully completed.
```

Тип, созданный в схеме (`CREATE TYPE`), можно передать в SQL: `TABLE(…)` разворачивает его в строки. Это способ передать список в запрос без склейки строк.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [PL/SQL Language Reference: Collections and Records](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-collections-and-records.html)
