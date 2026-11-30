---
title: "PostgreSQL basics: expert theory"
lang: en
track: postgresql
kind: module
doc: expert
slug: 01-postgresql-basics
part: 1
tags: [architecture, catalogs, processes, connections, postgres]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# PostgreSQL basics: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [advanced theory](advanced.en.md).

## Under the hood

The main server process (postmaster) accepts connections and starts a separate backend process for each. The processes share memory, the main part of which is the `shared_buffers` page cache. Background processes are visible in `pg_stat_activity`:

```text
 autovacuum launcher
 background writer
 checkpointer
 client backend
 logical replication launcher
 walwriter
```

| Process | Job |
|---|---|
| client backend | serves one connection |
| walwriter | flushes the write-ahead log (WAL) |
| checkpointer | performs checkpoints |
| background writer | writes dirty pages ahead of time |
| autovacuum launcher | starts cleanup of dead row versions |
| logical replication launcher | starts logical replication workers |

A change goes to the WAL first and becomes durable at commit; table pages are written to disk later. After a crash the server recovers by replaying the WAL.

Because every connection costs a process, thousands of direct connections are expensive. The number is capped by `max_connections`; applications use a driver pool or an external pooler (PgBouncer, for example).

Table files live in the data directory (`/var/lib/postgresql/data` in this image); `pg_relation_filepath('app.users')` returns a path of the form `base/<database OID>/<file number>`.

## Reference

### Defaults on the sandbox

| Setting | Value | Context |
|---|---|---|
| `port` | 5432 | |
| `max_connections` | 100 | `postmaster` |
| `shared_buffers` | 128MB | `postmaster` |
| `password_encryption` | scram-sha-256 | |
| `listen_addresses` | `*` (set by the image; the server's built-in default is `localhost`) | |
| `search_path` | `"$user", public` | `user` |
| `work_mem` | | `user` |
| `log_statement` | | `superuser` |

The context column of `pg_settings` tells how a change is applied: `postmaster` needs a restart; `sighup` only needs a configuration reload (`SELECT pg_reload_conf()`); `superuser` and `user` can be changed with `SET` in a session (the former needs privileges).

### Where a setting comes from

`postgresql.conf` → `ALTER SYSTEM` → `ALTER DATABASE ... SET` → `ALTER ROLE ... SET` → session `SET` → transaction `SET LOCAL`: each later level overrides the earlier ones.

### Connecting

| What | `psql` flag | Environment variable |
|---|---|---|
| host | `-h` | `PGHOST` |
| port | `-p` | `PGPORT` |
| role | `-U` | `PGUSER` |
| database | `-d` | `PGDATABASE` |

The same as one string: `psql postgresql://user@host:5432/dbname`. Who may connect and how is decided by `pg_hba.conf`.

### Cluster-wide objects

Roles, databases and tablespaces are shared by the cluster. Tables, schemas, functions, types and extensions belong to one database.

## Gotchas

### No queries across databases

```sql
SELECT * FROM postgres.public.t;
-- ERROR:  cross-database references are not implemented: "postgres.public.t"
```

Reaching another database takes `postgres_fdw` or `dblink`; schemas inside one database are often enough.

### A long name silently collides with another

Two names that differ only after byte 63 become identical once truncated. Truncation is reported only by a `NOTICE`, easy to miss in a migration log.

### COMMIT after an error saves nothing

In an aborted transaction `COMMIT` answers `ROLLBACK`. A script that only checks that `COMMIT` raised no error may conclude everything was written.

### One port, one cluster

Two clusters on one machine must listen on different ports. A locally installed PostgreSQL often occupies 5432 already, so the container fails to start or the client reaches the wrong server: check `SELECT version()`.

## Trade-offs and alternatives

| Separate with | Pro | Con |
|---|---|---|
| schemas | shared queries and transactions | isolation through privileges only |
| databases | stronger isolation, separate dump restore | no direct queries between them |
| clusters | independent resources, versions and settings | more operations work |

SQLite suits an embedded application with no server; PostgreSQL is needed when many clients work with the data over the network at once.

## Interview questions

**1. How does a cluster differ from a database?**

<details><summary>Answer</summary>

A cluster is all databases managed by one server instance, with shared roles; a database is an isolated set of objects within it.

</details>

**2. Can one query join tables from two databases?**

<details><summary>Answer</summary>

Not directly. Use `postgres_fdw`, `dblink`, or put both in schemas of one database.

</details>

**3. Why are connections expensive?**

<details><summary>Answer</summary>

Each one starts a separate process with its own memory, hence connection pools.

</details>

**4. What is the WAL for?**

<details><summary>Answer</summary>

A change log written before the data pages. It provides durability and crash recovery, and replication is built on it.

</details>

**5. What is `search_path`?**

<details><summary>Answer</summary>

The list of schemas searched for unqualified names; the first existing one receives new objects.

</details>

**6. Trick: is an identity number freed after a rollback?**

<details><summary>Answer</summary>

No. Sequences are not rolled back.

</details>

**7. Which commands cannot run inside a transaction?**

<details><summary>Answer</summary>

For example `CREATE DATABASE` and `DROP DATABASE`, `VACUUM`, `CREATE INDEX CONCURRENTLY`. Most other DDL is transactional.

</details>

**8. What happens to a transaction after an error?**

<details><summary>Answer</summary>

It is aborted: commands are rejected until `ROLLBACK`, `ROLLBACK TO SAVEPOINT`, or the end of the block.

</details>

**9. How does the `psql` command `\dt` differ from SQL?**

<details><summary>Answer</summary>

It is a client meta-command that queries the system catalogs itself and does not work in other clients.

</details>

**10. `information_schema` versus `pg_catalog`?**

<details><summary>Answer</summary>

The former is the standard's portable views, the latter the full PostgreSQL-specific information.

</details>

**11. How do you know whether a setting change needs a restart?**

<details><summary>Answer</summary>

From `pg_settings.context`: `postmaster` requires a restart.

</details>

## Related materials

- [Quiz](quiz.en.md) and [exercises](exercises.en.md)
- [06 · Transactions](../06-transactions/overview.en.md)

## Sources

- [PostgreSQL 17: how connections are established](https://www.postgresql.org/docs/17/connect-estab.html)
- [PostgreSQL 17: write-ahead logging](https://www.postgresql.org/docs/17/wal-intro.html)
- [PostgreSQL 17: setting parameters](https://www.postgresql.org/docs/17/config-setting.html)
- [PostgreSQL 17: connection settings](https://www.postgresql.org/docs/17/runtime-config-connection.html)
