---
title: "Упражнения: секционирование"
lang: ru
track: mssql
kind: module
doc: exercises
slug: 10-partitioning
part: 3
tags: [mssql,partitioning,partition-switch,sliding-window]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Упражнения: секционирование

🌐 **Русский** · [English](exercises.en.md)

> Таблица `events` из [базовой теории](basics.ru.md).

## 1. 🟢 Где лежит строка

**Задача:** выведите номер секции каждой строки.

<details><summary>Подсказка</summary>

`$PARTITION`.

</details>

<details><summary>Решение</summary>

```sql
SELECT day, $PARTITION.pf_month(day) AS part FROM events ORDER BY day;
```

</details>

## 2. 🟡 Новый месяц

**Задача:** добавьте границу на апрель 2026.

<details><summary>Подсказка</summary>

Сначала `NEXT USED`.

</details>

<details><summary>Решение</summary>

```sql
ALTER PARTITION SCHEME ps_month NEXT USED [PRIMARY];
ALTER PARTITION FUNCTION pf_month() SPLIT RANGE ('2026-04-01');
SELECT COUNT(*) FROM sys.partitions WHERE object_id = OBJECT_ID('events') AND index_id = 1;
```

</details>

## 3. 🟡 Убрать старое

**Задача:** переместите декабрь 2025 в архивную таблицу.

<details><summary>Подсказка</summary>

Структура и ключ должны совпадать.

</details>

<details><summary>Решение</summary>

```sql
CREATE TABLE old_events (id int NOT NULL, day date NOT NULL, v int,
    CONSTRAINT pk_old PRIMARY KEY (day, id));
ALTER TABLE events SWITCH PARTITION 1 TO old_events;
SELECT COUNT(*) FROM old_events;
```

</details>
