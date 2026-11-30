---
title: "Упражнения: эксплуатация"
lang: ru
track: postgresql
kind: module
doc: exercises
slug: 14-operations
part: 3
tags: [operations,configuration,monitoring,vacuum,extensions]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Упражнения: эксплуатация

🌐 **Русский** · [English](exercises.en.md)

> Работайте суперпользователем в пустой базе стенда.

## 1. 🟢 Где перезапуск?

**Задача:** выведите контекст `shared_buffers`, `work_mem`, `max_connections`.

<details><summary>Подсказка</summary>

`pg_settings`.

</details>

<details><summary>Решение</summary>

```sql
SELECT name, setting, unit, context FROM pg_settings
WHERE name IN ('shared_buffers', 'work_mem', 'max_connections');
```

`postmaster` — у `shared_buffers` и `max_connections`.

</details>

## 2. 🟢 Крупнейшие таблицы

**Задача:** пять крупнейших таблиц вместе с индексами.

<details><summary>Подсказка</summary>

`pg_total_relation_size`.

</details>

<details><summary>Решение</summary>

```sql
SELECT relname, pg_size_pretty(pg_total_relation_size(relid)) AS total
FROM pg_stat_user_tables ORDER BY pg_total_relation_size(relid) DESC LIMIT 5;
```

В пустой базе результат пуст; создайте таблицу и повторите.

</details>

## 3. 🟡 Кто кого блокирует

**Задача:** выведите заблокированные сессии и тех, кто их держит.

<details><summary>Подсказка</summary>

`pg_blocking_pids`.

</details>

<details><summary>Решение</summary>

```sql
SELECT pid, pg_blocking_pids(pid) AS blocked_by, left(query, 60) AS query
FROM pg_stat_activity WHERE cardinality(pg_blocking_pids(pid)) > 0;
```

Чтобы увидеть строку, заблокируйте строку в одной сессии (`BEGIN; UPDATE ...`) и обновите её из другой.

</details>

## 4. 🟡 Защитите роль приложения

**Задача:** задайте роли `webapp` три таймаута.

<details><summary>Подсказка</summary>

`ALTER ROLE ... SET`.

</details>

<details><summary>Решение</summary>

```sql
CREATE ROLE webapp LOGIN;
ALTER ROLE webapp SET statement_timeout = '5s';
ALTER ROLE webapp SET lock_timeout = '2s';
ALTER ROLE webapp SET idle_in_transaction_session_timeout = '30s';
SELECT rolconfig FROM pg_roles WHERE rolname = 'webapp';
```

Значения действуют при новых подключениях этой роли и могут быть изменены самой сессией.

</details>

## 5. 🔴 Таблицы, ждущие vacuum

**Задача:** выведите таблицы с долей мёртвых строк больше 10 %.

<details><summary>Подсказка</summary>

`n_dead_tup` и `n_live_tup`.

</details>

<details><summary>Решение</summary>

```sql
SELECT relname, n_dead_tup, n_live_tup, last_autovacuum
FROM pg_stat_user_tables
WHERE n_dead_tup > 0.1 * greatest(n_live_tup, 1)
ORDER BY n_dead_tup DESC;
```

Это счётчики-оценки, а не точный размер раздутости (bloat).

</details>
