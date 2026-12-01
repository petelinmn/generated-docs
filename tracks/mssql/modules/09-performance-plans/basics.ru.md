---
title: "Производительность и планы: базовая теория"
lang: ru
track: mssql
kind: module
doc: basics
slug: 09-performance-plans
part: 2
tags: [mssql,performance,execution-plan,statistics,parameter-sniffing,query-store]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Производительность и планы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [индексы](../05-indexes/basics.ru.md) · **Время:** ~3 ч

## План выполнения

Оптимизатор по статистике выбирает способ выполнить запрос. Это и есть план.

| Как посмотреть | Что даёт |
|---|---|
| `SET SHOWPLAN_TEXT ON` | оценочный план текстом, запрос не выполняется |
| «Actual Execution Plan» в SSMS, `SET STATISTICS XML ON` | фактический план с реальным числом строк |
| `SET STATISTICS IO ON` | прочитанные страницы |
| `SET STATISTICS TIME ON` | время компиляции и выполнения |

## Стенд с перекосом данных

```sql
CREATE TABLE t (id int IDENTITY PRIMARY KEY, grp int NOT NULL, pad char(200) NOT NULL DEFAULT 'x');
INSERT t (grp) SELECT CASE WHEN value <= 50000 THEN 1 ELSE value END FROM GENERATE_SERIES(1, 60000);
CREATE INDEX ix_grp ON t (grp);
UPDATE STATISTICS t WITH FULLSCAN;
```

50 000 строк имеют `grp = 1`, остальные значения уникальны. Для `grp = 55000` выгоден поиск по индексу с обращением к таблице, для `grp = 1` — полное сканирование:

| Запрос `SELECT MAX(pad) FROM t WHERE grp = ...` | Оператор |
|---|---|
| `1` | Clustered Index Scan |
| `55000` | Index Seek + Key Lookup |

## С чего начинать разбор

1. Измерить (`STATISTICS IO`, время).
2. Посмотреть фактический план: самые дорогие операторы, расхождение оценки и факта.
3. Исправить причину: индекс, условие, статистика.
4. Измерить снова.

## Ошибки новичка

- ❌ Доверять «проценту стоимости»: это оценка.
- ❌ Создавать все индексы, предложенные в плане, без проверки.

## Источники

- [Execution plan overview](https://learn.microsoft.com/sql/relational-databases/performance/execution-plans?view=sql-server-ver16)
- [Statistics](https://learn.microsoft.com/sql/relational-databases/statistics/statistics?view=sql-server-ver16)

## Связанные материалы

- [PostgreSQL: EXPLAIN](../../../postgresql/modules/09-performance-explain/overview.ru.md)
