---
title: "Секционирование: базовая теория"
lang: ru
track: oracle
kind: module
doc: basics
slug: 08-partitioning
part: 2
tags: [oracle, partitioning, partition-pruning, local-index, global-index, interval-partitioning]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Секционирование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Планы выполнения](../05-execution-plans/basics.ru.md), [Индексы](../04-indexes/basics.ru.md) · **Время:** ~3 ч

Модуль о видах секционирования и операциях с секциями. В Enterprise Edition секционирование — отдельно лицензируемая опция; в Free оно доступно. Вывод скопирован из запуска в SQL\*Plus на Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) в отдельной пустой схеме. Блоки выполняются по порядку в одной сессии: следующий использует объекты предыдущих.

## Секционирование по диапазону с интервалом

```sql
CREATE TABLE sales (id NUMBER, sold DATE NOT NULL, region VARCHAR2(10), amount NUMBER)
PARTITION BY RANGE (sold) INTERVAL (NUMTOYMINTERVAL(1, 'MONTH'))
(PARTITION p0 VALUES LESS THAN (DATE '2026-01-01'));
INSERT INTO sales
SELECT level, DATE '2026-01-01' + MOD(level, 90), CASE MOD(level, 2) WHEN 0 THEN 'EU' ELSE 'US' END, 1
FROM dual CONNECT BY level <= 9000;
COMMIT;
BEGIN DBMS_STATS.GATHER_TABLE_STATS(USER, 'SALES'); END;
/
SET LONG 20
SELECT partition_position AS pos, num_rows, high_value FROM user_tab_partitions WHERE table_name = 'SALES' ORDER BY partition_position;
SET LONG 80
```

```text
Table created.

9000 rows created.

Commit complete.

PL/SQL procedure successfully completed.

       POS   NUM_ROWS HIGH_VALUE
---------- ---------- ----------------------------------
         1          0 TO_DATE(' 2026-01-01
         2       3100 TO_DATE(' 2026-02-01
         3       2800 TO_DATE(' 2026-03-01
         4       3100 TO_DATE(' 2026-04-01
```

`INTERVAL` создаёт секции сам по мере поступления данных. `HIGH_VALUE` — верхняя граница, не включительно.

## Отсечение секций

```sql
EXPLAIN PLAN FOR SELECT SUM(amount) FROM sales WHERE sold >= DATE '2026-02-01' AND sold < DATE '2026-03-01';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +PARTITION'));
EXPLAIN PLAN FOR SELECT SUM(amount) FROM sales WHERE TO_CHAR(sold, 'YYYY-MM') = '2026-02';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +PARTITION'));
```

```text
Explained.

PLAN_TABLE_OUTPUT
----------------------------------------------------------------------------------------------------------------------------------
Plan hash value: 642363238

---------------------------------------------------------
| Id  | Operation               | Name  | Pstart| Pstop |
---------------------------------------------------------
|   0 | SELECT STATEMENT        |       |       |       |
|   1 |  SORT AGGREGATE         |       |       |       |
|   2 |   PARTITION RANGE SINGLE|       |     3 |     3 |
|   3 |    TABLE ACCESS FULL    | SALES |     3 |     3 |
---------------------------------------------------------

10 rows selected.

Explained.

PLAN_TABLE_OUTPUT
----------------------------------------------------------------------------------------------------------------------------------
Plan hash value: 3519235612

------------------------------------------------------
| Id  | Operation            | Name  | Pstart| Pstop |
------------------------------------------------------
|   0 | SELECT STATEMENT     |       |       |       |
|   1 |  SORT AGGREGATE      |       |       |       |
|   2 |   PARTITION RANGE ALL|       |     1 |1048575|
|   3 |    TABLE ACCESS FULL | SALES |     1 |1048575|
------------------------------------------------------

10 rows selected.
```

`Pstart`/`Pstop` показывают читаемые секции. Условие по самому ключу оставило одну. Функция над ключом отключила отсечение: читаются все.

К секции можно обратиться и напрямую:

```sql
SELECT COUNT(*) AS february FROM sales PARTITION FOR (DATE '2026-02-15');
```

```text
  FEBRUARY
----------
      2800
```

## Что запомнить

- Одна таблица — несколько сегментов
- Отсечение работает по условию на ключ
- Операции с секциями быстрее DML
- Локальные индексы проще в обслуживании
- Глобальные требуют `UPDATE GLOBAL INDEXES`
- Опция лицензируется отдельно

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [VLDB and Partitioning Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/vldbg/index.html)
- [SQL Language Reference: ALTER TABLE](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/ALTER-TABLE.html)
