---
title: "02 · pgx: expert"
lang: en
track: go-databases
kind: module
doc: expert
slug: 02-pgx
part: 1
tags: [golang, pgx, postgresql, jsonb, batch]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# 02 · pgx: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## Query execution modes

| `QueryExecMode` | What it does |
|---|---|
| `CacheStatement` (default) | prepares a query and caches it on the connection |
| `CacheDescribe` | caches only the type description |
| `DescribeExec` | describes before every execution |
| `Exec` | no preparation, types are inferred from arguments |
| `SimpleProtocol` | the simple protocol, the client substitutes values |

The mode is set by `default_query_exec_mode` in the connection string. Proxy poolers in transaction mode (PgBouncer before prepared statement support) require `Exec` or `SimpleProtocol`.

## Gotcha: a schema change

```go
package main

import (
	"context"
	"fmt"

	"github.com/jackc/pgx/v5"
)

func main() {
	ctx := context.Background()
	const dsn = "postgres://postgres:postgres@127.0.0.1:55432/postgres"
	conn, _ := pgx.Connect(ctx, dsn)
	defer conn.Close(ctx)
	conn.Exec(ctx, "DROP TABLE IF EXISTS t; CREATE TABLE t (a int); INSERT INTO t VALUES (1)")

	read := func() {
		rows, _ := conn.Query(ctx, "SELECT * FROM t")
		values, err := pgx.CollectRows(rows, pgx.RowToMap)
		fmt.Println(values, err)
	}
	read()
	conn.Exec(ctx, "ALTER TABLE t ADD COLUMN b int DEFAULT 2")
	read()
	read()
}
```

```text
[map[a:1]] <nil>
[] ERROR: cached plan must not change result type (SQLSTATE 0A000)
[map[a:1 b:2]] <nil>
```

The second call used a query prepared before `ALTER TABLE` and got an error; pgx dropped the cache and the third one passed. So migrations are made compatible, columns are listed explicitly and a single error after a schema change is expected.

## Other gotchas

- `*pgx.Conn` is not concurrency safe.
- While `Rows` are not closed, the connection is busy: a new query on it gives a `conn busy` error.
- Cancelling the context during a query closes the connection by default.
- `timestamptz` does not store a time zone: compare instants, not representations.

## Interview questions

<details>
<summary>Why is pgx better than `database/sql` for PostgreSQL?</summary>


Types, batch, `COPY`, `LISTEN`, collecting into structs.


</details>

<details>
<summary>How to collect rows into structs?</summary>


`CollectRows` with `RowToStructByName`.


</details>

<details>
<summary>How to pass an array?</summary>


As a Go slice.


</details>

<details>
<summary>Is a batch atomic?</summary>


Without an explicit transaction the commands run in an implicit one and are cancelled together.


</details>

<details>
<summary>When is `COPY` better than `INSERT`?</summary>


For bulk loading without conflict resolution.


</details>

<details>
<summary>What is the prepared statement cache?</summary>


pgx prepares every query text once per connection.


</details>

<details>
<summary>Why does "cached plan must not change result type" appear after a migration?</summary>


The prepared statement described the old set of columns.


</details>

<details>
<summary>Is `NOTIFY` reliable?</summary>


No: without a listener the message is lost.


</details>

<details>
<summary>What to check with PgBouncer?</summary>


The pooler mode and the query execution mode.


</details>

<details>
<summary>How to get the error code?</summary>


`errors.AsType[*pgconn.PgError]`.


</details>

## Code review checklist

- The collector's error is checked.
- Columns are listed explicitly.
- A connection is not shared between goroutines.
- A batch is closed and `Close` checked.
- `LISTEN` has reconnection.

## Related materials

- [database/sql](../01-database-sql/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)
- [Databases in Go](../../../golang/modules/13-databases/overview.en.md)
- [Generics and iterators](../../../golang/modules/08-generics-and-iterators/overview.en.md)

## Sources

- [QueryExecMode](https://pkg.go.dev/github.com/jackc/pgx/v5#QueryExecMode)
- [pgconn](https://pkg.go.dev/github.com/jackc/pgx/v5/pgconn)
- [PgBouncer features](https://www.pgbouncer.org/features.html)
