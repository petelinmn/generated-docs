---
title: "Практикум: Эксплуатация и наблюдаемость"
lang: ru
track: postgresql
kind: module
doc: practice
slug: 14-operations
part: 3
tags: [operations,configuration,monitoring,vacuum,extensions]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# Практикум: Эксплуатация и наблюдаемость

🌐 **Русский** · [English](practice.en.md)

Настройки, активность и размеры. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужен Docker. Сервер запускается в отдельном контейнере `pg-practice` без открытых портов, а команды выполняет `psql` внутри него. Функция `q` передаёт SQL из терминала в `psql`.

```bash
export MSYS_NO_PATHCONV=1      # Git Bash на Windows: не переписывать пути внутри контейнеров
docker run -d --name pg-practice -e POSTGRES_PASSWORD=learn -e POSTGRES_DB=learn postgres:17-alpine > /dev/null
until docker exec pg-practice pg_isready -q -h 127.0.0.1 -U postgres -d learn; do sleep 1; done; echo "server is ready"
q() { docker exec -i pg-practice sh -c 'exec psql -U postgres -X "$@" 2>&1' psql "$@"; }
```

```text
server is ready
```

## Часть 1. Параметры

```bash
q -d learn <<'SQL'
ALTER SYSTEM SET work_mem = '8MB';
SELECT pg_reload_conf();
SELECT pg_sleep(1);
SHOW work_mem;

ALTER SYSTEM SET shared_buffers = '256MB';
SELECT pg_reload_conf();
SELECT pg_sleep(1);
SELECT name, setting, pending_restart FROM pg_settings WHERE name = 'shared_buffers';
SQL
```

```text
ALTER SYSTEM
 pg_reload_conf
----------------
 t
(1 row)

 pg_sleep
----------

(1 row)

 work_mem
----------
 8MB
(1 row)

ALTER SYSTEM
 pg_reload_conf
----------------
 t
(1 row)

…
```

**Проверка:** `work_mem` применился сразу, `shared_buffers` ждёт перезапуска.

```bash
q -d learn <<'SQL'
ALTER SYSTEM RESET shared_buffers;
ALTER SYSTEM RESET work_mem;
SELECT pg_reload_conf();
SQL
```

```text
ALTER SYSTEM
ALTER SYSTEM
 pg_reload_conf
----------------
 t
(1 row)
```

**Проверка:** Настройки возвращены.

## Часть 2. Что сейчас происходит

```bash
q -d learn <<'SQL'
SELECT pid, state, wait_event_type, wait_event, now() - query_start AS runs, left(query, 60) AS query
FROM pg_stat_activity
WHERE backend_type = 'client backend' AND pid <> pg_backend_pid();

SELECT pg_size_pretty(pg_database_size(current_database()));
SQL
```

```text
 pid | state | wait_event_type | wait_event | runs | query
-----+-------+-----------------+------------+------+-------
(0 rows)

 pg_size_pretty
----------------
 7590 kB
(1 row)
```

**Проверка:** Долгих запросов сейчас нет; видны размеры.

## Убрать за собой

```bash
docker rm -f -v pg-practice
```

## Связанные материалы

- [Эксплуатация и наблюдаемость](overview.ru.md)
