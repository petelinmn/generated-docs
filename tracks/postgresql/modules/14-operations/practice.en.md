---
title: "Practicum: Operations and observability"
lang: en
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

# Practicum: Operations and observability

🌐 [Русский](practice.ru.md) · **English**

Settings, activity and sizes. Theory is in the [basic](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, tasks in the [exercises](exercises.en.md).

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

Docker is needed. The server runs in its own `pg-practice` container with no published ports, and `psql` inside it runs the commands. The `q` function passes SQL from the terminal to `psql`.

```bash
export MSYS_NO_PATHCONV=1      # Git Bash on Windows: do not rewrite paths inside containers
docker run -d --name pg-practice -e POSTGRES_PASSWORD=learn -e POSTGRES_DB=learn postgres:17-alpine > /dev/null
until docker exec pg-practice pg_isready -q -h 127.0.0.1 -U postgres -d learn; do sleep 1; done; echo "server is ready"
q() { docker exec -i pg-practice sh -c 'exec psql -U postgres -X "$@" 2>&1' psql "$@"; }
```

```text
server is ready
```

## Part 1. Settings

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

**Check:** `work_mem` applied at once, `shared_buffers` waits for a restart.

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

**Check:** The settings are reset.

## Part 2. What is happening now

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

**Check:** No long queries right now; sizes are shown.

## Cleaning up

```bash
docker rm -f -v pg-practice
```

## Related materials

- [Operations and observability](overview.en.md)
