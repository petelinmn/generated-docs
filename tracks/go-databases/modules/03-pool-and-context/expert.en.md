---
title: "03 · Pool and context: expert"
lang: en
track: go-databases
kind: module
doc: expert
slug: 03-pool-and-context
part: 1
tags: [golang, connection-pool, context, pgx, timeouts]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# 03 · Pool and context: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## pgxpool settings and hooks

| Field | Purpose |
|---|---|
| `MaxConns`, `MinConns`, `MinIdleConns` | size and reserve |
| `MaxConnLifetime`, `MaxConnLifetimeJitter` | recreating connections, spread over time |
| `MaxConnIdleTime` | closing spare ones |
| `HealthCheckPeriod` | pool maintenance period |
| `BeforeConnect` | change settings before connecting (a fresh token, for example) |
| `AfterConnect` | set up a new connection, register types |
| `PrepareConn` | check a connection before handing it out |
| `AfterRelease` | decide whether to return it to the pool |
| `BeforeClose` | cleanup before closing |

`PrepareConn` replaced the deprecated `BeforeAcquire`.

## Gotchas

- `pgxpool.New` does not establish a connection: `Ping` checks.
- `pool.Query` holds a connection until `Rows` are closed; a nested query from a loop over the rows takes a second one and, with a small pool, deadlocks all handlers.
- `pool.Close` waits for all connections to return: a leak hangs the service shutdown.
- Cancelling a query closes the connection; mass timeouts cause an avalanche of reconnections.
- After a failover old connections stay on the previous server until their lifetime ends.

## Interview questions

<details>
<summary>Why is a pool needed?</summary>


To reuse connections and limit their number.


</details>

<details>
<summary>What happens when the pool is busy?</summary>


A query waits until one is freed or the context is cancelled.


</details>

<details>
<summary>How to choose the pool size?</summary>


From the server limit, the number of instances and measured waiting.


</details>

<details>
<summary>What does `context.WithTimeout` do for a query?</summary>


Cancels it when the time runs out.


</details>

<details>
<summary>Why `statement_timeout` if there is a context?</summary>


Protection on the server from clients without a deadline.


</details>

<details>
<summary>Why is `SET` dangerous in a pool?</summary>


The setting goes to the next user.


</details>

<details>
<summary>What is `MaxConnLifetimeJitter`?</summary>


A spread of lifetimes so connections are not recreated at once.


</details>

<details>
<summary>How does a pool deadlock appear?</summary>


Everyone holds a connection and waits for one more.


</details>

<details>
<summary>How to check database health?</summary>


`Ping` with a short timeout.


</details>

<details>
<summary>When is PgBouncer needed?</summary>


When there are many instances and not enough connections.


</details>

## Code review checklist

- One pool, its size justified.
- Every query has a deadline.
- `Release` and `Close` through `defer`.
- No queries inside a loop over open rows.
- No `SET` without `LOCAL`.
- Pool statistics go into metrics.

## Related materials

- [database/sql](../01-database-sql/overview.en.md)
- [pgx](../02-pgx/overview.en.md)
- [Synchronisation and context](../../../golang/modules/10-synchronization-and-context/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)
- [Middleware](../../../go-web/modules/03-middleware/overview.en.md)

## Sources

- [pgxpool.Config](https://pkg.go.dev/github.com/jackc/pgx/v5/pgxpool#Config)
- [pgxpool.Stat](https://pkg.go.dev/github.com/jackc/pgx/v5/pgxpool#Stat)
- [PgBouncer usage](https://www.pgbouncer.org/usage.html)
