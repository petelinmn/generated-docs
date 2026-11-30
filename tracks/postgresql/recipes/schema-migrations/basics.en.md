---
title: "Schema migrations: the minimal solution"
lang: en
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

# Schema migrations: the minimal solution

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [DDL](../../modules/03-data-modeling-ddl/basics.en.md), [transactions](../../modules/06-transactions/basics.en.md) · **Time:** ~1 h

A migration is a versioned schema change, applied exactly once and kept in the repository. In PostgreSQL most DDL is transactional, so the change and its record commit together.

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

- The primary key on `version` prevents recording a migration twice: the insert fails and rolls back the whole transaction.
- `lock_timeout` stops a migration from queueing for a lock for long and stalling every later query.

Projects use ready tools: Alembic (next to [SQLAlchemy](../../libraries/sqlalchemy/overview.en.md)), Flyway, Liquibase, [EF Core migrations](../../../csharp/modules/15-ef-core/overview.en.md).

## Related materials

- [DDL](../../modules/03-data-modeling-ddl/overview.en.md)

## Sources

- [ALTER TABLE](https://www.postgresql.org/docs/17/sql-altertable.html)
- [Client defaults: lock_timeout](https://www.postgresql.org/docs/17/runtime-config-client.html)
