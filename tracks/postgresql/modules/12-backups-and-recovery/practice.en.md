---
title: "Practicum: Backups and recovery"
lang: en
track: postgresql
kind: module
doc: practice
slug: 12-backups-and-recovery
part: 3
tags: [backup,pg-dump,pg-basebackup,point-in-time-recovery,wal]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# Practicum: Backups and recovery

🌐 [Русский](practice.ru.md) · **English**

Logical backups: dump, restore and roles. Theory is in the [basic](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, tasks in the [exercises](exercises.en.md).

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

Docker is needed. The server runs in its own `pg-practice` container with no published ports, and `psql` inside it runs the commands.

```bash
export MSYS_NO_PATHCONV=1      # Git Bash on Windows: do not rewrite paths inside containers
docker run -d --name pg-practice -e POSTGRES_PASSWORD=learn -e POSTGRES_DB=learn postgres:17-alpine > /dev/null
until docker exec pg-practice pg_isready -q -h 127.0.0.1 -U postgres -d learn; do sleep 1; done; echo "server is ready"
```

```text
server is ready
```

## Part 1. Dump and restore

```bash
docker exec -i pg-practice sh -c 'exec sh 2>&1' <<'EOF'
createdb -U postgres shop
psql -U postgres -d shop -c "CREATE TABLE c (id int PRIMARY KEY, name text);
  CREATE TABLE o (id int PRIMARY KEY, c int REFERENCES c);
  INSERT INTO c VALUES (1,'a'),(2,'b'); INSERT INTO o VALUES (1,1)"

pg_dump -U postgres -d shop -f /tmp/shop.sql        # plain SQL
pg_dump -U postgres -Fc -d shop -f /tmp/shop.dump   # custom format

createdb -U postgres restored
pg_restore -U postgres -d restored /tmp/shop.dump
psql -U postgres -d restored -c "SELECT count(*) FROM c"
EOF
```

```text
CREATE TABLE
CREATE TABLE
INSERT 0 2
INSERT 0 1
 count
-------
     2
(1 row)
```

**Check:** The restored database has two rows.

## Part 2. What is inside a dump

```bash
docker exec -i pg-practice sh -c 'exec sh 2>&1' <<'EOF'
grep -c '^COPY' /tmp/shop.sql
pg_restore -l /tmp/shop.dump | grep -E 'TABLE|CONSTRAINT' | sed 's/^[0-9]*; [0-9]* [0-9]* //'
EOF
```

```text
2
TABLE public c postgres
TABLE public o postgres
TABLE DATA public c postgres
TABLE DATA public o postgres
CONSTRAINT public c c_pkey postgres
CONSTRAINT public o o_pkey postgres
FK CONSTRAINT public o o_c_fkey postgres
```

**Check:** The custom format's table of contents allows selective restore.

## Part 3. Restoring from SQL

```bash
docker exec -i pg-practice sh -c 'exec sh 2>&1' <<'EOF'
createdb -U postgres restored_sql
psql -U postgres -d restored_sql -X -v ON_ERROR_STOP=1 --single-transaction -f /tmp/shop.sql
psql -U postgres -d restored_sql -X -v ON_ERROR_STOP=1 --single-transaction -f /tmp/shop.sql 2>&1 | grep ERROR
EOF
```

```text
SET
SET
SET
SET
SET
SET
 set_config
------------

(1 row)

SET
SET
SET
SET
SET
SET
CREATE TABLE
ALTER TABLE
CREATE TABLE
ALTER TABLE
COPY 2
…
```

**Check:** The first time succeeds; the second fails with "already exists" and, thanks to `--single-transaction`, changes nothing.

## Part 4. A mistake and restoring one table

```bash
docker exec -i pg-practice sh -c 'exec sh 2>&1' <<'EOF'
psql -U postgres -d shop -X -c "DELETE FROM o"
pg_restore -U postgres -d shop --data-only --table=o /tmp/shop.dump
psql -U postgres -d shop -X -c "SELECT count(*) FROM o"
EOF
```

```text
DELETE 1
 count
-------
     1
(1 row)
```

**Check:** The row is back.

## Part 5. Roles are not in a database dump

```bash
docker exec -i pg-practice sh -c 'exec sh 2>&1' <<'EOF'
psql -U postgres -X -c "CREATE ROLE shopper LOGIN"
pg_dumpall -U postgres --globals-only -f /tmp/globals.sql
grep 'shopper' /tmp/globals.sql
EOF
```

```text
CREATE ROLE
CREATE ROLE shopper;
ALTER ROLE shopper WITH NOSUPERUSER INHERIT NOCREATEROLE NOCREATEDB LOGIN NOREPLICATION NOBYPASSRLS;
```

**Check:** Roles are dumped by `pg_dumpall --globals-only`.

## Cleaning up

```bash
docker rm -f -v pg-practice
```

## Related materials

- [Backups and recovery](overview.en.md)
