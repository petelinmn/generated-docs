---
title: "Эксплуатация: базовая теория"
lang: ru
track: postgresql
kind: module
doc: basics
slug: 14-operations
part: 3
tags: [operations,configuration,monitoring,vacuum,extensions]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Эксплуатация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы](../01-postgresql-basics/basics.ru.md), [производительность](../09-performance-explain/basics.ru.md) · **Время:** ~2 ч

## Зачем это нужно

Сервер в production нужно настроить, наблюдать и обслуживать: знать, откуда берётся значение параметра, что сейчас выполняется, хватает ли диска и работает ли `autovacuum`.

## Параметры

Значения видны в `pg_settings`. Столбец `context` говорит, когда изменение вступает в силу:

| `context` | Как применить |
|---|---|
| `postmaster` | только перезапуск |
| `sighup` | перечитать конфигурацию |
| `superuser`, `user` | можно менять в сессии |

`ALTER SYSTEM` записывает значение в `postgresql.auto.conf`, а `pg_reload_conf()` перечитывает файлы:

```sql
ALTER SYSTEM SET work_mem = '8MB';
SELECT pg_reload_conf();
SELECT pg_sleep(1);
SHOW work_mem;

ALTER SYSTEM SET shared_buffers = '256MB';
SELECT pg_reload_conf();
SELECT pg_sleep(1);
SELECT name, setting, pending_restart FROM pg_settings WHERE name = 'shared_buffers';
```

```text
 work_mem
----------
 8MB

      name      | setting | pending_restart
----------------+---------+-----------------
 shared_buffers | 16384   | t
```

`shared_buffers` не изменился (16384 страницы по 8 КБ = 128 МБ) и ждёт перезапуска. Отмените пробные изменения:

```sql
ALTER SYSTEM RESET shared_buffers;
ALTER SYSTEM RESET work_mem;
SELECT pg_reload_conf();
```

## Что сейчас происходит

```sql
SELECT pid, state, wait_event_type, wait_event, now() - query_start AS runs, left(query, 60) AS query
FROM pg_stat_activity
WHERE backend_type = 'client backend' AND pid <> pg_backend_pid();

SELECT pg_size_pretty(pg_database_size(current_database()));
```

`pg_cancel_backend(pid)` отменяет запрос, `pg_terminate_backend(pid)` закрывает соединение. Начинайте с первого.

## Логи

В Docker сервер пишет в stderr: `docker logs learn-postgres`. Полезно включить `log_min_duration_statement` (по умолчанию `-1`, выключено) и `log_lock_waits` (`off`).

## Ошибки новичка

- ❌ Менять настройки без измерений → ✅ сначала найти узкое место.
- ❌ Отключить `autovacuum` → ✅ настраивать его.
- ❌ Не следить за диском → ✅ заполненный диск останавливает сервер.

## Связанные материалы

- [Производительность и EXPLAIN](../09-performance-explain/overview.ru.md)
- [Наблюдаемость и SLO](../../../system-design/modules/14-observability-and-slo/overview.ru.md)

## Источники

- [Setting Parameters](https://www.postgresql.org/docs/17/config-setting.html)
- [Monitoring Database Activity](https://www.postgresql.org/docs/17/monitoring-stats.html)
