---
title: "Секционирование: продвинутая теория"
lang: ru
track: oracle
kind: module
doc: advanced
slug: 08-partitioning
part: 2
tags: [oracle, partitioning, partition-pruning, local-index, global-index, interval-partitioning]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Секционирование: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Таблица `sales` из базовой теории:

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

## Локальные и глобальные индексы

```sql
CREATE INDEX sales_region_local ON sales (region) LOCAL;
CREATE INDEX sales_id_global ON sales (id);
SELECT index_name, partitioned, status FROM user_indexes WHERE table_name = 'SALES' ORDER BY 1;
```

```text
Index created.

Index created.

INDEX_NAME         PAR STATUS
------------------ --- --------
SALES_ID_GLOBAL    NO  VALID
SALES_REGION_LOCAL YES N/A
```

**Локальный** индекс разбит так же, как таблица. **Глобальный** — один на всю таблицу.

## Удаление секции

```sql
ALTER TABLE sales DROP PARTITION FOR (DATE '2026-01-15');
SELECT index_name, status, orphaned_entries FROM user_indexes WHERE table_name = 'SALES' ORDER BY 1;
```

```text
Table altered.

INDEX_NAME         STATUS   ORP
------------------ -------- ---
SALES_ID_GLOBAL    UNUSABLE NO
SALES_REGION_LOCAL N/A      NO
```

`DROP PARTITION` мгновенно удаляет месяц данных, но глобальный индекс стал `UNUSABLE`.

```sql
ALTER INDEX sales_id_global REBUILD;
ALTER TABLE sales DROP PARTITION FOR (DATE '2026-02-15') UPDATE GLOBAL INDEXES;
SELECT index_name, status, orphaned_entries FROM user_indexes WHERE table_name = 'SALES' ORDER BY 1;
SELECT COUNT(*) AS rows_left FROM sales;
```

```text
Index altered.

Table altered.

INDEX_NAME         STATUS   ORP
------------------ -------- ---
SALES_ID_GLOBAL    VALID    YES
SALES_REGION_LOCAL N/A      NO

 ROWS_LEFT
----------
      3100
```

С `UPDATE GLOBAL INDEXES` индекс остаётся рабочим; записи удалённой секции вычищаются позже (`orphaned_entries = YES`).

## Обмен секцией

```sql
CREATE TABLE stage FOR EXCHANGE WITH TABLE sales;
INSERT INTO stage VALUES (100000, DATE '2026-04-10', 'EU', 5);
COMMIT;
INSERT INTO sales VALUES (0, DATE '2026-04-01', 'EU', 0);
DELETE FROM sales WHERE id = 0;
COMMIT;
ALTER TABLE sales EXCHANGE PARTITION FOR (DATE '2026-04-10') WITH TABLE stage;
SELECT COUNT(*) AS april FROM sales PARTITION FOR (DATE '2026-04-10');
SELECT COUNT(*) AS stage_rows FROM stage;
```

```text
Table created.

1 row created.

Commit complete.

1 row created.

1 row deleted.

Commit complete.

Table altered.

     APRIL
----------
         1

STAGE_ROWS
----------
         0
```

`EXCHANGE PARTITION` меняет местами сегменты секции и обычной таблицы без копирования строк: так загружают и архивируют большие объёмы.

## Частые ошибки

- Ключ секционирования, которого нет в условиях запросов.
- Забытый `UPDATE GLOBAL INDEXES` при операциях с секциями.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [VLDB and Partitioning Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/vldbg/index.html)
- [SQL Language Reference: ALTER TABLE](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/ALTER-TABLE.html)
