---
title: "Коллекции и записи: базовая теория"
lang: ru
track: plsql
kind: module
doc: basics
slug: 07-collections-and-records
part: 2
tags: [plsql, collection, associative-array, nested-table, varray, record, multiset]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Коллекции и записи: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [SQL внутри PL/SQL](../02-sql-in-plsql/basics.ru.md), [Пакеты](../06-packages/basics.ru.md) · **Время:** ~4 ч

Модуль о составных типах. Вывод скопирован из запуска в SQL\*Plus на Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) в отдельной пустой схеме. Блоки выполняются по порядку в одной сессии: следующий использует объекты предыдущих.

## Записи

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

```text
Table created.

1 row created.

1 row created.

Commit complete.

Kim Lee 0

PL/SQL procedure successfully completed.
```

Запись копируется присваиванием целиком. Поле может иметь значение по умолчанию.

## Ассоциативный массив

```sql
DECLARE
  TYPE t_stock IS TABLE OF PLS_INTEGER INDEX BY VARCHAR2(20);
  v_stock t_stock;
  v_key   VARCHAR2(20);
BEGIN
  v_stock('pear') := 3;
  v_stock('apple') := 10;
  v_stock('apple') := v_stock('apple') + 1;
  v_key := v_stock.FIRST;
  WHILE v_key IS NOT NULL LOOP
    DBMS_OUTPUT.PUT_LINE(v_key || '=' || v_stock(v_key));
    v_key := v_stock.NEXT(v_key);
  END LOOP;
  DBMS_OUTPUT.PUT_LINE('has plum: ' || CASE WHEN v_stock.EXISTS('plum') THEN 'yes' ELSE 'no' END);
END;
/
```

```text
apple=11
pear=3
has plum: no

PL/SQL procedure successfully completed.
```

Словарь «ключ → значение»; ключ — строка или `PLS_INTEGER`. Обход `FIRST`/`NEXT` идёт по порядку ключей.

## Nested table

```sql
DECLARE
  TYPE t_names IS TABLE OF VARCHAR2(10);
  v t_names := t_names('a', 'b', 'c');
BEGIN
  v.DELETE(2);
  DBMS_OUTPUT.PUT_LINE('count=' || v.COUNT || ' last=' || v.LAST);
  FOR i IN 1..v.LAST LOOP
    IF v.EXISTS(i) THEN DBMS_OUTPUT.PUT_LINE(i || ': ' || v(i)); END IF;
  END LOOP;
  v.EXTEND;
  v(v.LAST) := 'd';
  DBMS_OUTPUT.PUT_LINE('count=' || v.COUNT || ' last=' || v.LAST);
END;
/
```

```text
count=2 last=3
1: a
3: c
count=3 last=4

PL/SQL procedure successfully completed.
```

После `DELETE(2)` в индексах дыра: перебор `1..v.LAST` обязан проверять `EXISTS`.

## Что запомнить

- Запись — разные поля, коллекция — один тип
- Три вида коллекций
- Индексы могут быть с дырами
- Nested table и `VARRAY` требуют инициализации
- Схемный тип делает коллекцию доступной SQL
- Коллекции занимают PGA

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [PL/SQL Language Reference: Collections and Records](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-collections-and-records.html)
