---
title: "Упражнения: производительность"
lang: ru
track: mssql
kind: module
doc: exercises
slug: 09-performance-plans
part: 2
tags: [mssql,performance,execution-plan,statistics,parameter-sniffing,query-store]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Упражнения: производительность

🌐 **Русский** · [English](exercises.en.md)

> Стенд из [базовой теории](basics.ru.md).

## 1. 🟢 Измерить

**Задача:** сравните чтения для `grp = 1` и `grp = 55000`.

<details><summary>Подсказка</summary>

`STATISTICS IO`.

</details>

<details><summary>Решение</summary>

```sql
SET STATISTICS IO ON;
SELECT MAX(pad) FROM t WHERE grp = 1;
SELECT MAX(pad) FROM t WHERE grp = 55000;
SET STATISTICS IO OFF;
```

</details>

## 2. 🟡 Один план для всех

**Задача:** сделайте так, чтобы запрос не нуждался в lookup.

<details><summary>Подсказка</summary>

`INCLUDE`.

</details>

<details><summary>Решение</summary>

```sql
CREATE INDEX ix_grp ON t (grp) INCLUDE (pad) WITH (DROP_EXISTING = ON);
SET STATISTICS IO ON;
SELECT MAX(pad) FROM t WHERE grp = 1;
SELECT MAX(pad) FROM t WHERE grp = 55000;
SET STATISTICS IO OFF;
```

Индекс становится большим: он хранит `pad`.

</details>

## 3. 🟡 Состояние статистики

<details><summary>Подсказка</summary>

`sys.dm_db_stats_properties`.

</details>

<details><summary>Решение</summary>

```sql
UPDATE t SET grp = grp WHERE id <= 1000;
SELECT s.name, p.modification_counter
FROM sys.stats s CROSS APPLY sys.dm_db_stats_properties(s.object_id, s.stats_id) p
WHERE s.object_id = OBJECT_ID('t');
```

</details>
