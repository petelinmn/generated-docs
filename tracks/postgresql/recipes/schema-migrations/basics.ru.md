---
title: "Миграции схемы: минимальное решение"
lang: ru
track: postgresql
kind: recipe
doc: basics
slug: schema-migrations
part: 2
tags: [schema-migrations,ddl,locks,zero-downtime]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Миграции схемы: минимальное решение

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [DDL](../../modules/03-data-modeling-ddl/basics.ru.md), [транзакции](../../modules/06-transactions/basics.ru.md) · **Время:** ~1 ч

Миграция — версионированное изменение схемы, которое применяется ровно один раз и лежит в репозитории. В PostgreSQL большинство DDL транзакционно, поэтому изменение и отметку о нём фиксируют вместе.

```sql
CREATE TABLE schema_migrations (version text PRIMARY KEY, applied_at timestamptz NOT NULL DEFAULT now());
CREATE TABLE users (id int PRIMARY KEY, name text);
INSERT INTO users SELECT g, 'u' || g FROM generate_series(1, 1000) g;

BEGIN;
SET LOCAL lock_timeout = '2s';
ALTER TABLE users ADD COLUMN email text;
INSERT INTO schema_migrations (version) VALUES ('001_add_email');
COMMIT;
```

- Первичный ключ по `version` не даст записать миграцию дважды: вставка упадёт и откатит всю транзакцию.
- `lock_timeout` не позволит миграции долго стоять в очереди за блокировкой, задерживая все следующие запросы.

В проектах используют готовые инструменты: Alembic (рядом с [SQLAlchemy](../../libraries/sqlalchemy/overview.ru.md)), Flyway, Liquibase, [миграции EF Core](../../../csharp/modules/15-ef-core/overview.ru.md).

## Связанные материалы

- [DDL](../../modules/03-data-modeling-ddl/overview.ru.md)

## Источники

- [ALTER TABLE](https://www.postgresql.org/docs/17/sql-altertable.html)
- [Client defaults: lock_timeout](https://www.postgresql.org/docs/17/runtime-config-client.html)
