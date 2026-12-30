---
title: "Упражнения: MVCC и VACUUM"
lang: ru
track: postgresql
kind: module
doc: exercises
slug: 06a-mvcc-and-vacuum
part: 2
tags: [postgresql, mvcc, vacuum, autovacuum, bloat]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-29
---

# Упражнения: MVCC и VACUUM

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Найти мусор

**Задача:** вывести пять таблиц с наибольшим числом мёртвых строк.

**Ожидаемый результат:** имя, живые, мёртвые, время последнего autovacuum.

<details><summary>Подсказка</summary>

`pg_stat_user_tables`.

</details>

<details><summary>Решение</summary>

```sql
SELECT relname, n_live_tup, n_dead_tup, last_autovacuum
FROM pg_stat_user_tables
ORDER BY n_dead_tup DESC
LIMIT 5;
```

</details>

## 2. 🟡 Кто держит горизонт

**Задача:** найти сеансы с самым старым снимком.

**Ожидаемый результат:** pid, состояние, возраст снимка.

<details><summary>Подсказка</summary>

`age(backend_xmin)`.

</details>

<details><summary>Решение</summary>

```sql
SELECT pid, state, age(backend_xmin) AS xmin_age, now() - xact_start AS xact_duration, query
FROM pg_stat_activity
WHERE backend_xmin IS NOT NULL
ORDER BY age(backend_xmin) DESC;
```

</details>

## 3. 🔴 Порог для горячей таблицы

**Задача:** настроить очистку `stock` после 1 % мёртвых строк и проверить настройку.

**Ожидаемый результат:** параметры видны в `reloptions`.

<details><summary>Подсказка</summary>

`ALTER TABLE ... SET`.

</details>

<details><summary>Решение</summary>

```sql
ALTER TABLE stock SET (autovacuum_vacuum_scale_factor = 0.01, autovacuum_vacuum_threshold = 1000);
SELECT relname, reloptions FROM pg_class WHERE relname = 'stock';
```

</details>
