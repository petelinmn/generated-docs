---
title: "Оптимизатор и статистика: базовая теория"
lang: ru
track: oracle
kind: module
doc: basics
slug: 06-optimizer-and-statistics
part: 2
tags: [oracle, optimizer, statistics, histogram, cardinality, hint, dbms-stats]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Оптимизатор и статистика: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Планы выполнения](../05-execution-plans/basics.ru.md) · **Время:** ~4 ч

Модуль о том, откуда берутся оценки в плане и как их исправлять. Вывод скопирован из запуска в SQL\*Plus на Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) в отдельной пустой схеме. Блоки выполняются по порядку в одной сессии: следующий использует объекты предыдущих.

## Данные примера

100 000 строк с двумя особенностями: `status = 'error'` всего у 100, а `city` и `country` связаны (Пермь всегда в России).

```sql
CREATE TABLE t (id NUMBER PRIMARY KEY, status VARCHAR2(10), city VARCHAR2(20), country VARCHAR2(20), pad VARCHAR2(50));
INSERT INTO t SELECT level,
  CASE WHEN level <= 100 THEN 'error' ELSE 'ok' END,
  CASE MOD(level, 10) WHEN 0 THEN 'Perm' ELSE 'Berlin' END,
  CASE MOD(level, 10) WHEN 0 THEN 'RU' ELSE 'DE' END,
  RPAD('x', 50, 'x')
FROM dual CONNECT BY level <= 100000;
COMMIT;
CREATE INDEX t_status_ix ON t (status);
```

```text
Table created.

100000 rows created.

Commit complete.

Index created.
```

## Статистика

```sql
SELECT NVL(TO_CHAR(num_rows), 'NULL') AS num_rows, NVL(TO_CHAR(last_analyzed), 'NULL') AS last_analyzed FROM user_tables WHERE table_name = 'T';
```

```text
NUM_ROWS                                 LAST_ANALY
---------------------------------------- ----------
NULL                                     NULL
```

Статистики ещё нет. Её собирает автоматическое задание в окно обслуживания или вы сами:

```sql
BEGIN DBMS_STATS.GATHER_TABLE_STATS(USER, 'T', method_opt => 'FOR ALL COLUMNS SIZE 1'); END;
/
SELECT num_rows, sample_size FROM user_tables WHERE table_name = 'T';
SELECT column_name, num_distinct, histogram FROM user_tab_col_statistics WHERE table_name = 'T' ORDER BY column_name;
EXPLAIN PLAN FOR SELECT * FROM t WHERE status = 'error';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +ROWS +COST'));
```

```text
PL/SQL procedure successfully completed.

  NUM_ROWS SAMPLE_SIZE
---------- -----------
    100000      100000

COLUMN_NAME  NUM_DISTINCT HISTOGRAM
------------ ------------ ---------------
CITY                    2 NONE
COUNTRY                 2 NONE
ID                 100000 NONE
PAD                     1 NONE
STATUS                  2 NONE

Explained.

PLAN_TABLE_OUTPUT
----------------------------------------------------------------------------------------------------------------------------------
Plan hash value: 1601196873

-------------------------------------------------------
| Id  | Operation         | Name | Rows  | Cost (%CPU)|
-------------------------------------------------------
|   0 | SELECT STATEMENT  |      | 50000 |   308   (1)|
|   1 |  TABLE ACCESS FULL| T    | 50000 |   308   (1)|
-------------------------------------------------------

8 rows selected.
```

Без гистограммы оптимизатор считает, что два значения `status` делят строки поровну: оценка 50 000 и полное сканирование, хотя строк 100.

## Гистограмма

```sql
BEGIN DBMS_STATS.GATHER_TABLE_STATS(USER, 'T', method_opt => 'FOR COLUMNS SIZE 254 status'); END;
/
SELECT column_name, num_distinct, histogram FROM user_tab_col_statistics WHERE table_name = 'T' AND column_name = 'STATUS';
EXPLAIN PLAN FOR SELECT * FROM t WHERE status = 'error';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +ROWS +COST'));
EXPLAIN PLAN FOR SELECT * FROM t WHERE status = 'ok';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +ROWS +COST'));
```

```text
PL/SQL procedure successfully completed.

COLUMN_NAME  NUM_DISTINCT HISTOGRAM
------------ ------------ ---------------
STATUS                  2 FREQUENCY

Explained.

PLAN_TABLE_OUTPUT
----------------------------------------------------------------------------------------------------------------------------------
Plan hash value: 2104519108

--------------------------------------------------------------------------------
| Id  | Operation                           | Name        | Rows  | Cost (%CPU)|
--------------------------------------------------------------------------------
|   0 | SELECT STATEMENT                    |             |   100 |     3   (0)|
|   1 |  TABLE ACCESS BY INDEX ROWID BATCHED| T           |   100 |     3   (0)|
|   2 |   INDEX RANGE SCAN                  | T_STATUS_IX |   100 |     1   (0)|
--------------------------------------------------------------------------------

9 rows selected.

Explained.

PLAN_TABLE_OUTPUT
----------------------------------------------------------------------------------------------------------------------------------
Plan hash value: 1601196873

-------------------------------------------------------
| Id  | Operation         | Name | Rows  | Cost (%CPU)|
-------------------------------------------------------
|   0 | SELECT STATEMENT  |      | 99900 |   308   (1)|
|   1 |  TABLE ACCESS FULL| T    | 99900 |   308   (1)|
-------------------------------------------------------

8 rows selected.
```

Частотная гистограмма знает распределение: для `error` — 100 строк и индекс, для `ok` — 99 900 и полное сканирование. По умолчанию (`SIZE AUTO`) Oracle строит гистограммы для столбцов, которые участвуют в условиях и имеют перекос.

## Что запомнить

- План строится по оценкам
- Перекос виден только через гистограмму
- Связанные столбцы требуют расширенной статистики
- Статистика устаревает
- Хинт — крайнее средство и может молча не сработать
- Начинайте разбор с `E-Rows` против `A-Rows`

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [SQL Tuning Guide: Optimizer Statistics Concepts](https://docs.oracle.com/en/database/oracle/oracle-database/26/tgsql/optimizer-statistics-concepts.html)
- [SQL Tuning Guide: Histograms](https://docs.oracle.com/en/database/oracle/oracle-database/26/tgsql/histograms.html)
- [PL/SQL Packages: DBMS_STATS](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_STATS.html)
