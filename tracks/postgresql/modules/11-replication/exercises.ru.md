---
title: "Упражнения: репликация"
lang: ru
track: postgresql
kind: module
doc: exercises
slug: 11-replication
part: 3
tags: [replication,wal,logical-replication,failover]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Упражнения: репликация

🌐 **Русский** · [English](exercises.en.md)

> Стенд — из [базовой теории](basics.ru.md).

## 1. 🟢 Измерьте отставание

**Задача:** выведите на primary отставание standby в байтах.

<details><summary>Подсказка</summary>

`pg_wal_lsn_diff` и `pg_stat_replication.replay_lsn`.

</details>

<details><summary>Решение</summary>

```sql
SELECT application_name, pg_wal_lsn_diff(pg_current_wal_lsn(), replay_lsn) AS lag_bytes
FROM pg_stat_replication;
```

Ноль или малое число — standby догнал.

</details>

## 2. 🟡 Найдите опасные слоты

**Задача:** выведите неактивные слоты и объём удерживаемого WAL.

<details><summary>Подсказка</summary>

`pg_replication_slots`, `restart_lsn`.

</details>

<details><summary>Решение</summary>

```sql
SELECT slot_name, pg_size_pretty(pg_wal_lsn_diff(pg_current_wal_lsn(), restart_lsn)) AS retained
FROM pg_replication_slots WHERE NOT active;
```

Остановите `sby`, повторите запрос после нескольких вставок и увидите рост.

</details>

## 3. 🟡 Реплицируйте только вставки

**Задача:** опубликуйте `t` так, чтобы удаления на издателе не удаляли строки у подписчика.

<details><summary>Подсказка</summary>

Параметр `publish`.

</details>

<details><summary>Решение</summary>

```sql
CREATE PUBLICATION pub_inserts FOR TABLE t WITH (publish = 'insert');
```

Подписка на `pub_inserts` получает только `INSERT`.

</details>

## 4. 🔴 Репетиция переключения

**Задача:** перед повышением убедитесь, что standby не отстаёт, остановите primary и повысьте standby.

<details><summary>Подсказка</summary>

Сначала прекратите запись, затем сравните LSN.

</details>

<details><summary>Решение</summary>

На primary получите `SELECT pg_current_wal_lsn();`, на standby дождитесь, пока `pg_last_wal_replay_lsn()` станет не меньше. Затем `docker stop pri` (это и есть изоляция старого primary) и на standby:

```sql
SELECT pg_promote();
SELECT pg_is_in_recovery();
```

</details>
