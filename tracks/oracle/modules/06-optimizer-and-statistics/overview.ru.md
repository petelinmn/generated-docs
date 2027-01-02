---
title: "Оптимизатор и статистика"
lang: ru
track: oracle
kind: module
doc: overview
slug: 06-optimizer-and-statistics
part: 2
levels: [1, 2, 3, 4]
tags: [oracle, optimizer, statistics, histogram, cardinality, hint, dbms-stats]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2027-01-02
---

# Оптимизатор и статистика

🌐 **Русский** · [English](overview.en.md)

## Коротко

Стоимостный оптимизатор выбирает план по **статистике**: числу строк, блоков, различных значений и гистограммам. Ошибка в оценке числа строк (cardinality) ведёт к плохому плану. Перекос данных лечат гистограммы, связанные столбцы — расширенная статистика; хинты — крайнее средство.

## Ключевые идеи

- План строится по оценкам
- Перекос виден только через гистограмму
- Связанные столбцы требуют расширенной статистики
- Статистика устаревает
- Хинт — крайнее средство и может молча не сработать
- Начинайте разбор с `E-Rows` против `A-Rows`

## Минимальный пример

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

## Когда это нужно

- **Нужно:** когда план плох, а индексы есть.
- **Сначала статистика, потом хинты.**

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | статистика и гистограммы |
| [2. Продвинутая](advanced.ru.md) | связанные столбцы, устаревшая статистика |
| [3. Экспертная](expert.ru.md) | формулы оценки, хинты, вопросы |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [Предыдущий модуль: планы выполнения](../05-execution-plans/overview.ru.md)
- [Следующий модуль: курсоры и Shared Pool](../07-cursors-and-shared-pool/overview.ru.md)
- [Устройство баз данных: соединения и оптимизатор](../../../databases-internals/modules/09-joins-and-optimizer/overview.ru.md)
- [PostgreSQL: EXPLAIN](../../../postgresql/modules/09-performance-explain/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
