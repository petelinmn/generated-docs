---
title: "Replication: basics"
lang: en
track: postgresql
kind: module
doc: basics
slug: 11-replication
part: 3
tags: [replication,wal,logical-replication,failover]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Replication: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [PostgreSQL basics](../01-postgresql-basics/basics.en.md), [transactions](../06-transactions/basics.en.md) · **Time:** ~3 h

## Why it matters

One server is a single point of failure. Replication keeps a copy of the data on another server: to take over after a failure, to serve reads, and to move data between clusters.

It is built on the write-ahead log (WAL): every change is written to the log before the table files. Send the log to another server, apply it, and you have a copy.

| | Physical (streaming) | Logical |
|---|---|---|
| What is sent | byte-level WAL changes | row changes of tables |
| What is copied | the whole cluster | selected tables |
| Replica | read-only | an ordinary writable server |
| Versions | same major version | may differ |

## The lab

Two containers on one network: `pri` (primary) and `sby` (standby). The passwords are for a disposable lab only.

```bash
docker network create pgnet
docker run -d --name pri --network pgnet -e POSTGRES_PASSWORD=learn postgres:17-alpine -c wal_level=logical
docker exec pri psql -U postgres -c "CREATE ROLE replicator WITH REPLICATION LOGIN PASSWORD 'repl'"
docker exec pri sh -c "echo 'host replication replicator all scram-sha-256' >> /var/lib/postgresql/data/pg_hba.conf"
docker exec pri psql -U postgres -c "SELECT pg_reload_conf()"

docker run -d --name sby --network pgnet -e PGPASSWORD=repl --user postgres --entrypoint sh postgres:17-alpine -c \
  'test -s /tmp/data/PG_VERSION || pg_basebackup -h pri -U replicator -D /tmp/data -R -X stream -C -S standby1
   chmod 700 /tmp/data && exec postgres -D /tmp/data'
```

In Git Bash on Windows, unquoted paths like `/var/lib/...` are rewritten to Windows paths; use PowerShell or WSL.

`pg_basebackup` takes a copy of the cluster. Flags: `-R` creates `standby.signal` and writes `primary_conninfo`, `-X stream` ships WAL along with the copy, `-C -S standby1` creates a replication slot.

## First replication

On the primary (`docker exec -it pri psql -U postgres`):

```sql
CREATE TABLE t (id int PRIMARY KEY, v text);
INSERT INTO t VALUES (1, 'a');
SELECT application_name, state, sync_state FROM pg_stat_replication;
```

```text
 application_name |   state   | sync_state
------------------+-----------+------------
 walreceiver      | streaming | async
```

On the standby (`docker exec -it sby psql -U postgres`):

```sql
SELECT * FROM t;
SELECT pg_is_in_recovery();
INSERT INTO t VALUES (2, 'b');
```

```text
 id | v
----+---
  1 | a

 pg_is_in_recovery
-------------------
 t

ERROR:  cannot execute INSERT in a read-only transaction
```

A standby serves read queries (hot standby, `hot_standby = on` by default). Replication is **asynchronous** by default: the primary acknowledges `COMMIT` without waiting for the replica, so the latest transactions can be lost in a crash.

## Replication is not a backup

A `DROP TABLE` or a wrong `UPDATE` reaches the replica within milliseconds. Recovery needs [backups](../../overview.en.md#part-3-expert-topics).

## Beginner mistakes

- ❌ Treating a replica as a backup → ✅ separate copies and restore tests.
- ❌ Reading from a replica right after writing → ✅ it may lag.
- ❌ Leaving a slot without a consumer → ✅ it retains WAL until the disk is full.

## Related materials

- [Replication and partitioning: system design](../../../system-design/modules/06-replication-and-partitioning/overview.en.md)
- [Transactions](../06-transactions/overview.en.md)

## Sources

- [Log-Shipping Standby Servers](https://www.postgresql.org/docs/17/warm-standby.html)
- [pg_basebackup](https://www.postgresql.org/docs/17/app-pgbasebackup.html)
