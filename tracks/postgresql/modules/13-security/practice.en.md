---
title: "Practicum: Security"
lang: en
track: postgresql
kind: module
doc: practice
slug: 13-security
part: 3
tags: [security,roles,privileges,row-level-security,tls,sql-injection]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# Practicum: Security

🌐 [Русский](practice.ru.md) · **English**

Roles and privileges: from the schema to a table and future objects. Theory is in the [basic](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, tasks in the [exercises](exercises.en.md).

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

## Part 1. Roles

```bash
q -d learn <<'SQL'
CREATE DATABASE app;
\c app
CREATE ROLE app_read NOLOGIN;
CREATE ROLE alice LOGIN PASSWORD 'alice-pass';
GRANT app_read TO alice;

CREATE SCHEMA shop;
CREATE TABLE shop.orders (id int PRIMARY KEY, tenant text NOT NULL, total numeric NOT NULL);
INSERT INTO shop.orders VALUES (1, 'acme', 10), (2, 'globex', 20);
SQL
```

```text
CREATE DATABASE
You are now connected to database "app" as user "postgres".
CREATE ROLE
CREATE ROLE
GRANT ROLE
CREATE SCHEMA
CREATE TABLE
INSERT 0 2
```

**Check:** The `app` database, roles and a table.

## Part 2. Privileges at each level

```bash
q -d app <<'SQL'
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
SQL
```

```text
SET
ERROR:  permission denied for schema shop
LINE 1: SELECT * FROM shop.orders;
                      ^
RESET
GRANT
SET
ERROR:  permission denied for table orders
RESET
GRANT
SET
 count
-------
     2
(1 row)

ERROR:  permission denied for table orders
RESET
```

**Check:** Both `USAGE` on the schema and a table privilege are needed.

## Part 3. Future tables

```bash
q -d app <<'SQL'
CREATE TABLE shop.later (id int);
SET ROLE alice; SELECT * FROM shop.later; RESET ROLE;

ALTER DEFAULT PRIVILEGES IN SCHEMA shop GRANT SELECT ON TABLES TO app_read;
CREATE TABLE shop.later2 (id int);
SET ROLE alice; SELECT count(*) FROM shop.later2; RESET ROLE;
SQL
```

```text
CREATE TABLE
SET
ERROR:  permission denied for table later
RESET
ALTER DEFAULT PRIVILEGES
CREATE TABLE
SET
 count
-------
     0
(1 row)

RESET
```

**Check:** Default privileges apply only to tables created after them.

## Cleaning up

```bash
docker rm -f -v pg-practice
```

## Related materials

- [Security](overview.en.md)
