---
title: "Секционирование"
lang: ru
track: oracle
kind: module
doc: overview
slug: 08-partitioning
part: 2
levels: [1, 2, 3, 4]
tags: [oracle, partitioning, partition-pruning, local-index, global-index, interval-partitioning]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2027-01-02
---

# Секционирование

🌐 **Русский** · [English](overview.en.md)

## Коротко

Секционированная таблица — одна логическая таблица из нескольких сегментов. Запрос с условием по ключу читает только нужные секции (**partition pruning**), а старые данные удаляются или подменяются операцией над секцией вместо миллионов `DELETE`. Глобальные индексы при этом требуют внимания.

## Ключевые идеи

- Одна таблица — несколько сегментов
- Отсечение работает по условию на ключ
- Операции с секциями быстрее DML
- Локальные индексы проще в обслуживании
- Глобальные требуют `UPDATE GLOBAL INDEXES`
- Опция лицензируется отдельно

## Минимальный пример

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

## Когда это нужно

- **Нужно:** очень большие таблицы с удалением или загрузкой по периодам.
- **Не нужно:** небольшие таблицы.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | диапазоны, интервал, отсечение |
| [2. Продвинутая](advanced.ru.md) | индексы, удаление и обмен секций |
| [3. Экспертная](expert.ru.md) | list, hash, перемещение строк |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [Предыдущий модуль: курсоры и Shared Pool](../07-cursors-and-shared-pool/overview.ru.md)
- [Следующий модуль: redo и восстановление](../09-redo-and-recovery/overview.ru.md)
- [PostgreSQL: секционирование](../../../postgresql/modules/10-partitioning/overview.ru.md)
- [Устройство баз данных: секционирование и шардинг](../../../databases-internals/modules/12-partitioning-and-sharding/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
