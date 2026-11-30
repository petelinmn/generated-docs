---
title: "Security: basics"
lang: en
track: postgresql
kind: module
doc: basics
slug: 13-security
part: 3
tags: [security,roles,privileges,row-level-security,tls,sql-injection]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](../01-postgresql-basics/basics.en.md), [DDL](../03-data-modeling-ddl/basics.en.md) · **Time:** ~2 h

## Why it matters

If an application connects as a superuser, any bug or SQL injection reaches everything. Least privilege: each role gets exactly what it needs.

Protection is layered: who may connect (`pg_hba.conf`), who they are (authentication), what they may do (privileges), which rows they see (RLS), and whether the channel is encrypted (TLS).

## Roles

In PostgreSQL both users and groups are roles. A role with `LOGIN` may connect; a group role is usually `NOLOGIN`. The passwords here are for a lab only. Run as a superuser.

```sql
CREATE DATABASE app;
\c app
CREATE ROLE app_read NOLOGIN;
CREATE ROLE alice LOGIN PASSWORD 'alice-pass';
GRANT app_read TO alice;

CREATE SCHEMA shop;
CREATE TABLE shop.orders (id int PRIMARY KEY, tenant text NOT NULL, total numeric NOT NULL);
INSERT INTO shop.orders VALUES (1, 'acme', 10), (2, 'globex', 20);
```

## Privileges at each level

Reading a table needs rights on both the schema and the table. `SET ROLE` lets you check without reconnecting:

```sql
SET ROLE alice;
SELECT * FROM shop.orders;
RESET ROLE;

GRANT USAGE ON SCHEMA shop TO app_read;
SET ROLE alice;
SELECT * FROM shop.orders;
RESET ROLE;

GRANT SELECT ON ALL TABLES IN SCHEMA shop TO app_read;
SET ROLE alice;
SELECT count(*) FROM shop.orders;
DELETE FROM shop.orders;
RESET ROLE;
```

```text
ERROR:  permission denied for schema shop
ERROR:  permission denied for table orders
 count
-------
     2
ERROR:  permission denied for table orders
```

## Future tables

`ALL TABLES` covers only existing ones. Set default privileges for new ones:

```sql
CREATE TABLE shop.later (id int);
SET ROLE alice; SELECT * FROM shop.later; RESET ROLE;

ALTER DEFAULT PRIVILEGES IN SCHEMA shop GRANT SELECT ON TABLES TO app_read;
CREATE TABLE shop.later2 (id int);
SET ROLE alice; SELECT count(*) FROM shop.later2; RESET ROLE;
```

```text
ERROR:  permission denied for table later
 count
-------
     0
```

`ALTER DEFAULT PRIVILEGES` affects objects created by **the role that ran the command** (or the one named in `FOR ROLE`).

Since version 15 `PUBLIC` has no `CREATE` right in the `public` schema.

## SQL injection

Never concatenate SQL from user input: pass values as parameters. Every driver supports this, for example [psycopg](../../overview.en.md#libraries-and-tools).

## Beginner mistakes

- ❌ The application running as `postgres` → ✅ a dedicated role without extra rights.
- ❌ Granting directly to users → ✅ group roles.
- ❌ A password in code or the repository → ✅ environment variables, a secret store.

## Related materials

- [Identity and security: system design](../../../system-design/modules/15-security-architecture/overview.en.md)
- [DDL](../03-data-modeling-ddl/overview.en.md)

## Sources

- [Database Roles](https://www.postgresql.org/docs/17/user-manag.html)
- [Privileges](https://www.postgresql.org/docs/17/ddl-priv.html)
