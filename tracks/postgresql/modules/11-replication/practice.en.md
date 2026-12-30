---
title: "Practicum: Replication"
lang: en
track: postgresql
kind: module
doc: practice
slug: 11-replication
part: 3
tags: [replication,wal,logical-replication,failover]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# Practicum: Replication

🌐 [Русский](practice.ru.md) · **English**

A primary and a standby on a separate Docker network. Theory is in the [basic](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, tasks in the [exercises](exercises.en.md).

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

Docker is needed. The servers are created in part 1.

```bash
export MSYS_NO_PATHCONV=1      # Git Bash on Windows: do not rewrite paths inside containers
```

## Part 1. The primary

```bash
docker network create pgnet-practice
docker run -d --name pg-pri --network pgnet-practice -e POSTGRES_PASSWORD=learn postgres:17-alpine -c wal_level=logical
until docker exec pg-pri pg_isready -q -h 127.0.0.1 -U postgres; do sleep 1; done; sleep 2
docker exec pg-pri psql -U postgres -c "CREATE ROLE replicator WITH REPLICATION LOGIN PASSWORD 'repl'"
docker exec pg-pri sh -c "echo 'host replication replicator all scram-sha-256' >> /var/lib/postgresql/data/pg_hba.conf"
docker exec pg-pri psql -U postgres -c "SELECT pg_reload_conf()"

```

```text
830d8ebee6398164a1e0746b855d95914e0d67ec1c44cc915a4d9bd1b7fbbf7f
7ea1749f6601be98a8757f15b34cb530ea1c4fb25b49d7c92f28b1e7bf71a657
CREATE ROLE
 pg_reload_conf
----------------
 t
(1 row)
```

**Check:** The replication role is created and the configuration reloaded.

## Part 2. The standby

```bash
docker run -d --name pg-sby --network pgnet-practice -e PGPASSWORD=repl --user postgres --entrypoint sh postgres:17-alpine -c \
  'test -s /tmp/data/PG_VERSION || pg_basebackup -h pg-pri -U replicator -D /tmp/data -R -X stream -C -S standby1
   chmod 700 /tmp/data && exec postgres -D /tmp/data'
until docker exec pg-sby pg_isready -q -h 127.0.0.1 -U postgres; do sleep 1; done; sleep 2
docker ps --filter name=pg- --format "{{.Names}}"
```

```text
d79d21504db61f2112a1dfd76fbdcf79b71d67abb7df5ea072503bc183e78efa
pg-sby
pg-pri
```

**Check:** Both containers run; the standby did `pg_basebackup` and started receiving the log.

## Part 3. Writing on the primary

```bash
docker exec -i pg-pri psql -U postgres -X <<'SQL' 2>&1
CREATE TABLE t (id int PRIMARY KEY, v text);
INSERT INTO t VALUES (1, 'a');
SELECT application_name, state, sync_state FROM pg_stat_replication;
SQL
```

```text
CREATE TABLE
INSERT 0 1
 application_name |   state   | sync_state
------------------+-----------+------------
 walreceiver      | streaming | async
(1 row)
```

**Check:** The standby is `streaming`, mode `async`.

## Part 4. Reading on the standby

```bash
sleep 1
docker exec -i pg-sby psql -U postgres -X <<'SQL' 2>&1
SELECT * FROM t;
SELECT pg_is_in_recovery();
INSERT INTO t VALUES (2, 'b');
SQL
```

```text
 id | v
----+---
  1 | a
(1 row)

 pg_is_in_recovery
-------------------
 t
(1 row)

ERROR:  cannot execute INSERT in a read-only transaction
```

**Check:** The data is there, the write is rejected: a standby is read-only.

## Part 5. Replication does not protect from mistakes

```bash
docker exec pg-pri psql -U postgres -X -c "DROP TABLE t"
sleep 1
docker exec pg-sby psql -U postgres -X -c "SELECT * FROM t" 2>&1
docker exec pg-pri psql -U postgres -X -c "SELECT slot_name, slot_type, active FROM pg_replication_slots"
```

```text
DROP TABLE
ERROR:  relation "t" does not exist
LINE 1: SELECT * FROM t
                      ^
 slot_name | slot_type | active
-----------+-----------+--------
 standby1  | physical  | t
(1 row)
```

**Check:** The table drop was replicated too.

## Part 6. Promoting the standby

```bash
docker exec pg-sby psql -U postgres -X -c "SELECT pg_promote()"
sleep 3
docker exec pg-sby psql -U postgres -X -c "SELECT pg_is_in_recovery()" -c "CREATE TABLE after_promote (id int)" -c "INSERT INTO after_promote VALUES (1)"
```

```text
 pg_promote
------------
 t
(1 row)

 pg_is_in_recovery
-------------------
 f
(1 row)

CREATE TABLE
INSERT 0 1
```

**Check:** `pg_is_in_recovery` became `f`: the server accepts writes.

## Cleaning up

```bash
docker rm -f -v pg-pri pg-sby
docker network rm pgnet-practice
```

## Related materials

- [Replication](overview.en.md)
