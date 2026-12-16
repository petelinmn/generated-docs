---
title: "Производительность PL/SQL: продвинутая теория"
lang: ru
track: plsql
kind: module
doc: advanced
slug: 12-performance
part: 3
tags: [plsql, performance, context-switch, result-cache, udf-pragma, nocopy, plsql-warnings]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Производительность PL/SQL: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Объекты из базовой теории:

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

## Кэш скалярного подзапроса

```sql
DECLARE
  v_n NUMBER;
BEGIN
  stats_pkg.g_calls := 0;
  SELECT COUNT((SELECT label_of(t.grp) FROM dual)) INTO v_n FROM t;
  DBMS_OUTPUT.PUT_LINE('scalar subquery caching: ' || stats_pkg.g_calls || ' calls');
END;
/
```

```text
scalar subquery caching: 10 calls

PL/SQL procedure successfully completed.
```

SQL запоминает результаты подзапроса по входным значениям: 10 вызовов вместо 100 000. Размер кэша ограничен, гарантии числа вызовов нет.

## `RESULT_CACHE`

```sql
CREATE OR REPLACE FUNCTION label_cached(p_grp NUMBER) RETURN VARCHAR2 RESULT_CACHE IS
BEGIN
  stats_pkg.g_calls := stats_pkg.g_calls + 1;
  RETURN 'group ' || p_grp;
END;
/
DECLARE
  v VARCHAR2(20);
BEGIN
  stats_pkg.g_calls := 0;
  FOR i IN 1..100000 LOOP
    v := label_cached(MOD(i, 10));
  END LOOP;
  DBMS_OUTPUT.PUT_LINE('result cache: ' || stats_pkg.g_calls || ' executions for 100000 calls');
END;
/
```

```text
Function created.

result cache: 10 executions for 100000 calls

PL/SQL procedure successfully completed.
```

Результаты хранятся в SGA и общие для сеансов; сбрасываются при изменении прочитанных таблиц. Полезно для часто читаемых и редко меняющихся данных.

## `PRAGMA UDF`

```sql
CREATE OR REPLACE FUNCTION label_udf(p_grp NUMBER) RETURN VARCHAR2 IS
  PRAGMA UDF;
BEGIN
  RETURN 'group ' || p_grp;
END;
/
DECLARE
  v_start PLS_INTEGER := DBMS_UTILITY.GET_TIME;
  v_n NUMBER;
BEGIN
  SELECT COUNT(label_udf(grp)) INTO v_n FROM t;
  DBMS_OUTPUT.PUT_LINE('with PRAGMA UDF: ' || (DBMS_UTILITY.GET_TIME - v_start) / 100 || ' s');
END;
/
```

```text
Function created.

with PRAGMA UDF: .05 s

PL/SQL procedure successfully completed.
```

Подсказка компилятору, что функция вызывается из SQL: переключение дешевле. Есть и функция в `WITH` самого запроса.

## Частые ошибки

- Настраивать `PLS_INTEGER`, когда время уходит на запросы в цикле.
- Кэшировать результат, зависящий от сеанса (языка, пользователя, времени).

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [PL/SQL Language Reference: Optimization and Tuning](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-optimization-and-tuning.html)
- [PL/SQL Packages: DBMS_HPROF](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_HPROF.html)
