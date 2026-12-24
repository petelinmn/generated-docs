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
status: draft
updated: 2026-11-30
---

# Replication: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [PostgreSQL basics](../01-postgresql-basics/basics.en.md), [transactions](../06-transactions/basics.en.md) · **Time:** ~3 h

## What this module is about

One database server is one point of failure: if it fails, the service stops. In [module 01](../01-postgresql-basics/basics.en.md) a single server was used and in [module 06](../06-transactions/basics.en.md) a transaction commit was described as a write to disk. Now the same record is sent to a second server. By the end of the module the reader can:

- start a primary and a standby in Docker and check that data reaches the replica;
- read `pg_stat_replication` and `pg_replication_slots`;
- explain how asynchronous replication differs from synchronous;
- promote a standby to primary (`pg_promote`);
- not confuse replication with a backup.

## The model: two clerks and a shared notebook

The **write-ahead log (WAL)** is a sequential log into which PostgreSQL writes every change before it changes the table files. The **primary** is the server that accepts writes; the **standby** is a server that continuously receives WAL from the primary and applies it so it holds a copy. A **replication slot** is a record on the primary that remembers which part of WAL the standby has received and does not let it be deleted. An analogy: a stenographer (primary) keeps the minutes and a second employee (standby) copies them after the first; if the stenographer made a mistake and crossed out a page, the copier crosses it out too.

```mermaid
flowchart LR
  APP[Application] -->|writes| PRI[(primary)]
  PRI -->|WAL stream| SBY[(standby: read only)]
  PRI --- SLOT[replication slot standby1]
  APP2[Reports] -->|reads| SBY
```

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

## A scenario: primary, standby and promoting the replica

The script starts two containers in a separate network, creates a role with the replication privilege, takes a copy with `pg_basebackup`, shows a write on the primary, a read and a write refusal on the standby, the transfer of a mistaken `DROP TABLE`, the replication slot and the promotion of the standby. At the end it removes the containers and the network. The results were obtained on `postgres:17-alpine` (PostgreSQL 17.12). The script must be run in Git Bash (`MSYS_NO_PATHCONV=1` is already in it) or Linux:

`repl.sh`:

```bash
#!/usr/bin/env bash
# Primary + standby on a throwaway network; everything is removed at the end.
set -u
exec 2>&1
export MSYS_NO_PATHCONV=1
cleanup() { docker rm -f learn-pri learn-sby >/dev/null 2>&1; docker network rm learn-pgnet >/dev/null 2>&1; }
trap cleanup EXIT
cleanup
q() { docker exec "$1" psql -U postgres -X -t -A -c "$2"; }   # tuples only, unaligned

docker network create learn-pgnet >/dev/null
docker run -d --name learn-pri --network learn-pgnet -e POSTGRES_PASSWORD=learn \
  postgres:17-alpine -c wal_level=replica -c max_wal_senders=5 >/dev/null
until docker exec learn-pri pg_isready -U postgres >/dev/null 2>&1; do sleep 1; done
sleep 2
docker exec learn-pri psql -U postgres -X -c "CREATE ROLE replicator WITH REPLICATION LOGIN PASSWORD 'repl'"
docker exec learn-pri sh -c "echo 'host replication replicator all scram-sha-256' >> /var/lib/postgresql/data/pg_hba.conf"
q learn-pri "SELECT pg_reload_conf()"

docker run -d --name learn-sby --network learn-pgnet -e PGPASSWORD=repl --user postgres --entrypoint sh \
  postgres:17-alpine -c 'pg_basebackup -h learn-pri -U replicator -D /tmp/data -R -X stream -C -S standby1 && chmod 700 /tmp/data && exec postgres -D /tmp/data' >/dev/null
until docker exec learn-sby pg_isready -U postgres >/dev/null 2>&1; do sleep 1; done
sleep 2

echo "--- primary: write"
docker exec learn-pri psql -U postgres -X -c "CREATE TABLE t (id int PRIMARY KEY, v text)" -c "INSERT INTO t VALUES (1, 'a')"
sleep 1
echo "--- primary: who is connected"
docker exec learn-pri psql -U postgres -X -c "SELECT application_name, state, sync_state FROM pg_stat_replication"
echo "--- standby: read"
docker exec learn-sby psql -U postgres -X -c "SELECT * FROM t" -c "SELECT pg_is_in_recovery()"
echo "--- standby: write"
docker exec learn-sby psql -U postgres -X -c "INSERT INTO t VALUES (2, 'b')"
echo "--- replication does not protect from mistakes"
docker exec learn-pri psql -U postgres -X -c "DROP TABLE t"
sleep 1
docker exec learn-sby psql -U postgres -X -c "SELECT * FROM t"
echo "--- replication slot on the primary"
docker exec learn-pri psql -U postgres -X -c "SELECT slot_name, slot_type, active FROM pg_replication_slots"
echo "--- promote the standby"
docker exec learn-sby psql -U postgres -X -c "SELECT pg_promote()"
sleep 3
docker exec learn-sby psql -U postgres -X -c "SELECT pg_is_in_recovery()" -c "CREATE TABLE after_promote (id int)" -c "INSERT INTO after_promote VALUES (1)"
```

```text
CREATE ROLE
t
--- primary: write
CREATE TABLE
INSERT 0 1
--- primary: who is connected
 application_name |   state   | sync_state 
------------------+-----------+------------
 walreceiver      | streaming | async
(1 row)

--- standby: read
 id | v 
----+---
  1 | a
(1 row)

 pg_is_in_recovery 
-------------------
 t
(1 row)

--- standby: write
ERROR:  cannot execute INSERT in a read-only transaction
--- replication does not protect from mistakes
DROP TABLE
ERROR:  relation "t" does not exist
LINE 1: SELECT * FROM t
                      ^
--- replication slot on the primary
 slot_name | slot_type | active 
-----------+-----------+--------
 standby1  | physical  | t
(1 row)

--- promote the standby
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

### Walkthrough

- The first output line `t` after `CREATE ROLE` is the result of `pg_reload_conf()`: the new line in `pg_hba.conf` is applied without a restart.
- `pg_stat_replication` on the primary shows `walreceiver`, the state `streaming` and `sync_state = async`: the standby is connected and replication is asynchronous.
- On the standby `SELECT * FROM t` returned the row inserted on the primary and `pg_is_in_recovery()` is `t`: the server is in the mode of receiving WAL. A write is rejected: `cannot execute INSERT in a read-only transaction`.
- After `DROP TABLE t` on the primary the table is gone on the standby too (`relation "t" does not exist`): replication transfers mistakes as well so it does not replace backups.
- `pg_replication_slots` shows the slot `standby1`, physical (`physical`) and active.
- After `pg_promote()` `pg_is_in_recovery()` is `f` and the server accepts writes (`after_promote`). The old primary must then be connected again as a replica: it is no longer the main one.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| replacing a server on failure | physical replication + promoting the standby | a single server |
| offloading reports and reads | reading from a hot standby | a replica for writes (it is read-only) |
| moving some tables or upgrading a major version | logical replication | physical: copies the whole cluster of one version |
| rolling back a mistaken `DROP TABLE` | [backups and point-in-time recovery](../12-backups-and-recovery/basics.en.md) | replication: the mistake is copied |
| no committed transaction may be lost | synchronous replication | asynchronous (the default) |

Comparison with analogues: [Kafka](../../../kafka/overview.en.md) replicates a message log between brokers on the same principle "write to a log and pass it on" and [Redis](../../../redis/overview.en.md) uses asynchronous replication with a replica mode. General concepts of fault tolerance are described in [distributed systems](../../../distributed-systems/overview.en.md).

## Try it yourself

1. On the standby run `CREATE TABLE x (id int)`. What does the server return?
2. After `pg_promote()` insert a row on the former standby and check whether the old primary sees it.
3. Stop the standby (`docker stop learn-sby`) and look at `pg_replication_slots` on the primary. What changes and why is it dangerous?

<details>
<summary>Answers</summary>

1. The error `cannot execute CREATE TABLE in a read-only transaction`: any changes are forbidden on a standby, not only `INSERT` (an answer from the hot standby documentation; the `INSERT` variant is checked in the scenario).
2. No: after promotion the servers are independent and the row exists only on the new primary. The old primary holds its own data set and must be recreated as a replica.
3. The slot becomes inactive (`active = f`) but keeps retaining WAL that the standby has not received. If the replica is not brought back and the slot is not dropped (`pg_drop_replication_slot`), WAL accumulates until the disk is full.

</details>

## Beginner mistakes

- ❌ Treating a replica as a backup → ✅ separate copies and restore tests.
- ❌ Reading from a replica right after writing → ✅ it may lag.
- ❌ Leaving a slot without a consumer → ✅ it retains WAL until the disk is full.

## Summary

- Physical replication transfers WAL: the standby keeps a copy of the whole cluster and is available for reading.
- By default replication is asynchronous: committed transactions can be lost when the primary fails.
- A replication slot protects the needed WAL from deletion but an unused slot fills the disk.
- `pg_promote()` turns a standby into a primary; the old primary must be recreated as a replica.
- Replication copies mistakes too so backups are always needed.

**Next:** how to make backups and recover to a needed point in time — in [module 12](../12-backups-and-recovery/basics.en.md).

## Related materials

- [Replication and partitioning: system design](../../../system-design/modules/06-replication-and-partitioning/overview.en.md)
- [Transactions](../06-transactions/overview.en.md)

## Sources

- [Log-Shipping Standby Servers](https://www.postgresql.org/docs/17/warm-standby.html)
- [pg_basebackup](https://www.postgresql.org/docs/17/app-pgbasebackup.html)
