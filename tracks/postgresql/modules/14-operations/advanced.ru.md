---
title: "Эксплуатация: продвинутая теория"
lang: ru
track: postgresql
kind: module
doc: advanced
slug: 14-operations
part: 3
tags: [operations,configuration,monitoring,vacuum,extensions]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Эксплуатация: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Уровни настройки

Параметр можно задать для сервера, базы, роли или сессии; более узкий уровень побеждает. Настройки базы и роли действуют с нового подключения (`\c` переподключает `psql`):

```sql
ALTER DATABASE postgres SET statement_timeout = '5s';
\c
SELECT pg_sleep(6);
ALTER DATABASE postgres RESET statement_timeout;
\c
```

```text
ERROR:  canceling statement due to statement timeout
```

Для приложения задавайте `statement_timeout`, `lock_timeout` и `idle_in_transaction_session_timeout` (все по умолчанию `0`) — лучше на роли, чем глобально.

## pg_stat_statements

Расширение накапливает статистику по нормализованным запросам. Его библиотека загружается при старте: контейнер запускают с `-c shared_preload_libraries=pg_stat_statements`.

```sql
CREATE EXTENSION pg_stat_statements;
CREATE TABLE t AS SELECT g AS id, g % 10 AS k FROM generate_series(1, 100000) g;
SELECT pg_stat_statements_reset() IS NOT NULL;
SELECT count(*) FROM t WHERE k = 1;
SELECT count(*) FROM t WHERE k = 2;
SELECT calls, rows, query FROM pg_stat_statements WHERE query LIKE 'SELECT count%';
```

```text
 calls | rows |               query
-------+------+-----------------------------------
     2 |    2 | SELECT count(*) FROM t WHERE k = $1
```

Два запроса объединены в один с `$1`. Сортируйте по `total_exec_time`, чтобы найти самые дорогие суммарно. Подробнее — [модуль 09](../09-performance-explain/expert.ru.md).

## VACUUM и autovacuum

`UPDATE` и `DELETE` оставляют мёртвые версии строк (MVCC, см. [Транзакции](../06-transactions/overview.ru.md)).

```sql
UPDATE t SET k = k + 1 WHERE id <= 20000;
SELECT pg_stat_force_next_flush();
SELECT pg_sleep(1);
SELECT n_live_tup, n_dead_tup FROM pg_stat_user_tables WHERE relname = 't';
VACUUM t;
SELECT pg_stat_force_next_flush();
SELECT pg_sleep(1);
SELECT n_dead_tup, last_vacuum IS NOT NULL AS vacuumed FROM pg_stat_user_tables WHERE relname = 't';
```

```text
 n_live_tup | n_dead_tup
------------+------------
     100000 |      20000

 n_dead_tup | vacuumed
------------+----------
          0 | t
```

Autovacuum запускается, когда мёртвых строк больше `autovacuum_vacuum_threshold` (50) плюс `autovacuum_vacuum_scale_factor` (0,2) от числа строк; для `ANALYZE` доля 0,1. На большой таблице 20 % — это очень много, поэтому долю уменьшают для неё:

```sql
ALTER TABLE t SET (autovacuum_vacuum_scale_factor = 0.01);
```

Обычный `VACUUM` освобождает место для повторного использования, но обычно не уменьшает файл; `VACUUM FULL` переписывает таблицу и берёт `ACCESS EXCLUSIVE`.

## Соединения

Каждое соединение — отдельный процесс; `max_connections` по умолчанию 100. `work_mem` (4 МБ) выделяется на **каждую** операцию сортировки или хэша, поэтому много соединений с большим `work_mem` исчерпывают память. Для множества клиентов ставят пулер (PgBouncer) или пул в приложении.

## Лучшие практики

- Алерты: свободный диск, отставание реплик, возраст `datfrozenxid`, долгие транзакции, неуспешное архивирование, доля занятых соединений.
- Держите конфигурацию в репозитории.
- Обновляйте минорные версии; мажорные — через `pg_upgrade`, дамп или логическую репликацию.

## Частые ошибки

- ❌ Долгая открытая транзакция → ✅ таймаут: она мешает `VACUUM`.
- ❌ `VACUUM FULL` по расписанию → ✅ настроить autovacuum.
- ❌ Тысячи прямых соединений → ✅ пул.

## Сравнение с другими треками

В [Kubernetes](../../../kubernetes/overview.ru.md) эти задачи берёт на себя оператор, а метрики и алерты — общая [наблюдаемость](../../../system-design/modules/14-observability-and-slo/overview.ru.md).

## Связанные материалы

- [Транзакции и MVCC](../06-transactions/overview.ru.md)
- [Репликация](../11-replication/overview.ru.md)

## Источники

- [pg_stat_statements](https://www.postgresql.org/docs/17/pgstatstatements.html)
- [Routine Vacuuming](https://www.postgresql.org/docs/17/routine-vacuuming.html)
- [Resource Consumption](https://www.postgresql.org/docs/17/runtime-config-resource.html)
