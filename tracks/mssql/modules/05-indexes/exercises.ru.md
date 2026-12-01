---
title: "Упражнения: индексы"
lang: ru
track: mssql
kind: module
doc: exercises
slug: 05-indexes
part: 2
tags: [mssql,indexes,clustered-index,covering-index,columnstore,sargability]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Упражнения: индексы

🌐 **Русский** · [English](exercises.en.md)

> Используйте стенд из [базовой теории](basics.ru.md).

## 1. 🟢 Найти и покрыть

**Задача:** ускорьте `SELECT created, amount FROM sales WHERE customer_id = 7` без обращения к кластерному индексу.

<details><summary>Подсказка</summary>

Ключ и `INCLUDE`.

</details>

<details><summary>Решение</summary>

```sql
CREATE INDEX ix_cust_cover ON sales (customer_id) INCLUDE (created, amount);
SET STATISTICS IO ON;
SELECT created, amount FROM sales WHERE customer_id = 7;
SET STATISTICS IO OFF;
```

</details>

## 2. 🟡 Переписать под seek

**Задача:** перепишите `WHERE YEAR(created) = 2025 AND MONTH(created) = 3`.

<details><summary>Подсказка</summary>

Полуоткрытый диапазон дат.

</details>

<details><summary>Решение</summary>

```sql
CREATE INDEX ix_created ON sales (created);
SELECT COUNT(*) FROM sales WHERE created >= '20250301' AND created < '20250401';
```

</details>

## 3. 🟡 Индекс только для открытых

<details><summary>Подсказка</summary>

`WHERE` в `CREATE INDEX`.

</details>

<details><summary>Решение</summary>

```sql
CREATE INDEX ix_open_customer ON sales (customer_id) INCLUDE (amount) WHERE status = 'open';
SELECT customer_id, SUM(amount) FROM sales WHERE status = 'open' GROUP BY customer_id;
```

</details>

## 4. 🔴 Найти неиспользуемые

**Задача:** перечислите некластерные индексы таблицы и число поисков и обновлений по ним.

<details><summary>Подсказка</summary>

`sys.indexes` и `sys.dm_db_index_usage_stats`.

</details>

<details><summary>Решение</summary>

```sql
SELECT i.name, COALESCE(s.user_seeks, 0) AS seeks, COALESCE(s.user_updates, 0) AS updates
FROM sys.indexes i
LEFT JOIN sys.dm_db_index_usage_stats s
  ON s.object_id = i.object_id AND s.index_id = i.index_id AND s.database_id = DB_ID()
WHERE i.object_id = OBJECT_ID('sales') AND i.type_desc = 'NONCLUSTERED';
```

Статистика использования сбрасывается при перезапуске сервера: делайте выводы после достаточного периода.

</details>
