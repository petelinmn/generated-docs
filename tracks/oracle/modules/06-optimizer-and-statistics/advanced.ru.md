---
title: "Оптимизатор и статистика: продвинутая теория"
lang: ru
track: oracle
kind: module
doc: advanced
slug: 06-optimizer-and-statistics
part: 2
tags: [oracle, optimizer, statistics, histogram, cardinality, hint, dbms-stats]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Оптимизатор и статистика: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Таблица из базовой теории:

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

```sql
BEGIN DBMS_STATS.GATHER_TABLE_STATS(USER, 'T', method_opt => 'FOR ALL COLUMNS SIZE 1'); END;
/
SELECT num_rows, sample_size FROM user_tables WHERE table_name = 'T';
SELECT column_name, num_distinct, histogram FROM user_tab_col_statistics WHERE table_name = 'T' ORDER BY column_name;
EXPLAIN PLAN FOR SELECT * FROM t WHERE status = 'error';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +ROWS +COST'));
```

## Связанные столбцы

```sql
EXPLAIN PLAN FOR SELECT * FROM t WHERE city = 'Perm' AND country = 'RU';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +ROWS'));
```

```text
Explained.

PLAN_TABLE_OUTPUT
----------------------------------------------------------------------------------------------------------------------------------
Plan hash value: 1601196873

------------------------------------------
| Id  | Operation         | Name | Rows  |
------------------------------------------
|   0 | SELECT STATEMENT  |      | 25000 |
|   1 |  TABLE ACCESS FULL| T    | 25000 |
------------------------------------------

8 rows selected.
```

Оптимизатор считает условия независимыми: 1/2 × 1/2 × 100 000 = 25 000. Расширенная статистика по группе столбцов исправляет оценку:

```sql
DECLARE
  v VARCHAR2(100);
BEGIN
  v := DBMS_STATS.CREATE_EXTENDED_STATS(USER, 'T', '(city, country)');
  DBMS_STATS.GATHER_TABLE_STATS(USER, 'T', method_opt => 'FOR ALL COLUMNS SIZE 254');
END;
/
EXPLAIN PLAN FOR SELECT * FROM t WHERE city = 'Perm' AND country = 'RU';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +ROWS'));
```

```text
PL/SQL procedure successfully completed.

Explained.

PLAN_TABLE_OUTPUT
----------------------------------------------------------------------------------------------------------------------------------
Plan hash value: 1601196873

------------------------------------------
| Id  | Operation         | Name | Rows  |
------------------------------------------
|   0 | SELECT STATEMENT  |      | 10000 |
|   1 |  TABLE ACCESS FULL| T    | 10000 |
------------------------------------------

8 rows selected.
```

## Устаревшая статистика

```sql
INSERT INTO t SELECT level + 100000, 'new', 'Oslo', 'NO', 'x' FROM dual CONNECT BY level <= 20000;
COMMIT;
SELECT stale_stats FROM user_tab_statistics WHERE table_name = 'T';
```

```text
20000 rows created.

Commit complete.

STALE_S
-------
YES
```

Статистика помечается устаревшей после изменения заметной доли строк (по умолчанию 10%). Особенно опасны свежие значения: про `status = 'new'` статистика не знает ничего.

## Частые ошибки

- Собирать статистику после каждой загрузки «вручную и с `estimate_percent => 1`».
- Удалять статистику вместо исправления причины.
- Не собирать статистику после массовой загрузки перед отчётом.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [SQL Tuning Guide: Optimizer Statistics Concepts](https://docs.oracle.com/en/database/oracle/oracle-database/26/tgsql/optimizer-statistics-concepts.html)
- [SQL Tuning Guide: Histograms](https://docs.oracle.com/en/database/oracle/oracle-database/26/tgsql/histograms.html)
- [PL/SQL Packages: DBMS_STATS](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_STATS.html)
