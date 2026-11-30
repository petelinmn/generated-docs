---
title: "Безопасная конфигурация: для production"
lang: ru
track: postgresql
kind: recipe
doc: advanced
slug: configuration
part: 3
tags: [configuration,connection-string,roles,security,secrets]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Безопасная конфигурация: для production

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Две роли: `migrator` владеет схемой, `app` только работает с данными. Выполняйте суперпользователем в базе `learn`; пароли — для стенда.

```sql
CREATE ROLE migrator LOGIN PASSWORD 'm';
CREATE ROLE app LOGIN PASSWORD 'a' CONNECTION LIMIT 20;
CREATE SCHEMA s AUTHORIZATION migrator;
REVOKE ALL ON DATABASE learn FROM PUBLIC;
GRANT CONNECT ON DATABASE learn TO migrator, app;
GRANT USAGE ON SCHEMA s TO app;
ALTER DEFAULT PRIVILEGES FOR ROLE migrator IN SCHEMA s
    GRANT SELECT, INSERT, UPDATE, DELETE ON TABLES TO app;
ALTER DEFAULT PRIVILEGES FOR ROLE migrator IN SCHEMA s
    GRANT USAGE, SELECT ON SEQUENCES TO app;
ALTER ROLE app SET search_path = s;
ALTER ROLE migrator SET search_path = s;
ALTER ROLE app SET statement_timeout = '5s';
```

Проверка: приложение пишет данные, но не меняет схему.

```sql
SET ROLE migrator;
CREATE TABLE s.t (id serial PRIMARY KEY, v text);
RESET ROLE;
SET ROLE app;
INSERT INTO s.t (v) VALUES ('ok') RETURNING id;
DROP TABLE s.t;
CREATE TABLE s.x (i int);
RESET ROLE;
```

```text
 id
----
  1
ERROR:  must be owner of table t
ERROR:  permission denied for schema s
```

## Параметры соединения

- `sslmode=verify-full` и корневой сертификат (`sslrootcert`).
- `connect_timeout` — не ждать бесконечно.
- `application_name` — чтобы видеть сервис в `pg_stat_activity`.
- `statement_timeout` и другие таймауты — на роли.

## Частые ошибки

- ❌ `serial` без права на последовательность → ✅ default privileges на `SEQUENCES`.
- ❌ Default privileges без `FOR ROLE` → ✅ они относятся к тому, кто создаёт объекты.

## Источники

- [ALTER DEFAULT PRIVILEGES](https://www.postgresql.org/docs/17/sql-alterdefaultprivileges.html)
- [ALTER ROLE](https://www.postgresql.org/docs/17/sql-alterrole.html)
