---
title: "Производительность PL/SQL: базовая теория"
lang: ru
track: plsql
kind: module
doc: basics
slug: 12-performance
part: 3
tags: [plsql, performance, context-switch, result-cache, udf-pragma, nocopy, plsql-warnings]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Производительность PL/SQL: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Массовая обработка](../08-bulk-processing/basics.ru.md), [Процедуры и функции](../05-procedures-and-functions/basics.ru.md) · **Время:** ~3 ч

Модуль о том, где PL/SQL теряет время. Времена в выводе зависят от машины; важны порядки величин. Вывод скопирован из запуска в SQL\*Plus на Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) в отдельной пустой схеме. Блоки выполняются по порядку в одной сессии: следующий использует объекты предыдущих.

## Данные примера

```sql
CREATE TABLE t (id NUMBER PRIMARY KEY, grp NUMBER);
INSERT INTO t SELECT level, MOD(level, 10) FROM dual CONNECT BY level <= 100000;
COMMIT;
CREATE OR REPLACE PACKAGE stats_pkg IS
  g_calls PLS_INTEGER := 0;
END;
/
CREATE OR REPLACE FUNCTION label_of(p_grp NUMBER) RETURN VARCHAR2 IS
BEGIN
  stats_pkg.g_calls := stats_pkg.g_calls + 1;
  RETURN 'group ' || p_grp;
END;
/
```

```text
Table created.

100000 rows created.

Commit complete.

Package created.

Function created.
```

## Функция в запросе

```sql
DECLARE
  v_start PLS_INTEGER := DBMS_UTILITY.GET_TIME;
  v_n NUMBER;
BEGIN
  stats_pkg.g_calls := 0;
  SELECT COUNT(label_of(grp)) INTO v_n FROM t;
  DBMS_OUTPUT.PUT_LINE('function per row: ' || stats_pkg.g_calls || ' calls, '
    || (DBMS_UTILITY.GET_TIME - v_start) / 100 || ' s');
  v_start := DBMS_UTILITY.GET_TIME;
  SELECT COUNT('group ' || grp) INTO v_n FROM t;
  DBMS_OUTPUT.PUT_LINE('expression in SQL: ' || (DBMS_UTILITY.GET_TIME - v_start) / 100 || ' s');
END;
/
```

```text
function per row: 100000 calls, .12 s
expression in SQL: .01 s

PL/SQL procedure successfully completed.
```

Вызов PL/SQL из SQL — переключение на каждую строку. Выражение прямо в SQL на порядок быстрее.

## Типы для счётчиков

```sql
DECLARE
  v_number NUMBER := 0;
  v_int    PLS_INTEGER := 0;
  v_start  PLS_INTEGER := DBMS_UTILITY.GET_TIME;
BEGIN
  FOR i IN 1..10000000 LOOP v_number := v_number + 1; END LOOP;
  DBMS_OUTPUT.PUT_LINE('NUMBER: ' || (DBMS_UTILITY.GET_TIME - v_start) / 100 || ' s');
  v_start := DBMS_UTILITY.GET_TIME;
  FOR i IN 1..10000000 LOOP v_int := v_int + 1; END LOOP;
  DBMS_OUTPUT.PUT_LINE('PLS_INTEGER: ' || (DBMS_UTILITY.GET_TIME - v_start) / 100 || ' s');
END;
/
```

```text
NUMBER: .15 s
PLS_INTEGER: .06 s

PL/SQL procedure successfully completed.
```

`PLS_INTEGER` использует машинную арифметику, `NUMBER` — десятичную программную.

## Что запомнить

- Сначала измерить
- Дорога граница SQL и PL/SQL
- Кэшировать повторные вычисления
- `DETERMINISTIC` — обещание программиста
- `NOCOPY` меняет семантику
- Предупреждения компилятора бесплатны

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [PL/SQL Language Reference: Optimization and Tuning](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-optimization-and-tuning.html)
- [PL/SQL Packages: DBMS_HPROF](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_HPROF.html)
