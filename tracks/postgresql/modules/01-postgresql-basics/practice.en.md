---
title: "Practicum: PostgreSQL basics"
lang: en
track: postgresql
kind: module
doc: practice
slug: 01-postgresql-basics
part: 1
tags: [postgresql, architecture, client-server, database, schema, table, psql]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# Practicum: PostgreSQL basics

🌐 [Русский](practice.ru.md) · **English**

A schema, a table and the search path in psql. Theory is in the [basic](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, tasks in the [exercises](exercises.en.md).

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

## Part 1. The first table

```bash
q -d learn <<'SQL'
CREATE SCHEMA app;
CREATE TABLE app.users (
    id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name text NOT NULL
);
INSERT INTO app.users (name) VALUES ('Ada'), ('Linus') RETURNING *;
SQL
```

```text
CREATE SCHEMA
CREATE TABLE
 id | name
----+-------
  1 | Ada
  2 | Linus
(2 rows)

INSERT 0 2
```

**Check:** The `app` schema holds a table with two rows.

```bash
q -d learn <<'SQL'
SELECT * FROM users;
-- ERROR:  relation "users" does not exist
SELECT * FROM app.users;   -- работает
SQL
```

```text
ERROR:  relation "users" does not exist
LINE 1: SELECT * FROM users;
                      ^
 id | name
----+-------
  1 | Ada
  2 | Linus
(2 rows)
```

**Check:** Without the schema the name is not found until the schema is in `search_path`.

## Cleaning up

```bash
docker rm -f -v pg-practice
```

## Related materials

- [PostgreSQL basics](overview.en.md)
