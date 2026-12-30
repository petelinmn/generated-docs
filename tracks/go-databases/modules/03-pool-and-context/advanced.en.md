---
title: "03 · Pool and context: advanced"
lang: en
track: go-databases
kind: module
doc: advanced
slug: 03-pool-and-context
part: 1
tags: [golang, connection-pool, context, pgx, timeouts]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# 03 · Pool and context: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## Defaults

```go
package main

import (
	"database/sql"
	"fmt"
	"runtime"

	"github.com/jackc/pgx/v5/pgxpool"
	_ "github.com/jackc/pgx/v5/stdlib"
)

func main() {
	const dsn = "postgres://postgres:postgres@127.0.0.1:55432/postgres"
	c, _ := pgxpool.ParseConfig(dsn)
	fmt.Println("MaxConns == max(4, NumCPU):", c.MaxConns == int32(max(4, runtime.NumCPU())))
	fmt.Println("MinConns:", c.MinConns, "MinIdleConns:", c.MinIdleConns)
	fmt.Println("MaxConnLifetime:", c.MaxConnLifetime, "jitter:", c.MaxConnLifetimeJitter)
	fmt.Println("MaxConnIdleTime:", c.MaxConnIdleTime, "HealthCheckPeriod:", c.HealthCheckPeriod)

	db, _ := sql.Open("pgx", dsn)
	defer db.Close()
	fmt.Println("database/sql MaxOpenConnections:", db.Stats().MaxOpenConnections)
}
```

```text
MaxConns == max(4, NumCPU): true
MinConns: 0 MinIdleConns: 0
MaxConnLifetime: 1h0m0s jitter: 0s
MaxConnIdleTime: 30m0s HealthCheckPeriod: 1m0s
database/sql MaxOpenConnections: 0
```

- `pgxpool`: `MaxConns` is the larger of 4 and the number of CPUs.
- `database/sql`: connections are unlimited (0).
- The same settings can be given in the connection string: `pool_max_conns`, `pool_min_conns`, `pool_max_conn_lifetime`.

## Pool size

More does not mean faster: the server does as much work at once as its CPUs and disks allow.

| What to consider | Example |
|---|---|
| the server's `max_connections` | 100 by default |
| reserve for administration and migrations | 10 |
| service instances | 6 |
| pool per instance | (100 − 10) / 6 = 15 |

During a service rollout old and new instances run at the same time: the calculation takes that into account. Start small and watch `EmptyAcquireCount` and the waiting time.

## Server-side timeouts

```go
package main

import (
	"context"
	"errors"
	"fmt"

	"github.com/jackc/pgx/v5/pgconn"
	"github.com/jackc/pgx/v5/pgxpool"
)

func main() {
	ctx := context.Background()
	config, _ := pgxpool.ParseConfig("postgres://postgres:postgres@127.0.0.1:55432/postgres")
	config.ConnConfig.RuntimeParams["application_name"] = "tea-shop"
	config.ConnConfig.RuntimeParams["statement_timeout"] = "200ms"
	pool, _ := pgxpool.NewWithConfig(ctx, config)
	defer pool.Close()

	var name, limit string
	pool.QueryRow(ctx, "SELECT current_setting('application_name'), current_setting('statement_timeout')").Scan(&name, &limit)
	fmt.Println(name, limit)

	_, err := pool.Exec(ctx, "SELECT pg_sleep(5)")
	if pgErr, ok := errors.AsType[*pgconn.PgError](err); ok {
		fmt.Println(pgErr.Code, pgErr.Message)
	}
}
```

```text
tea-shop 200ms
57014 canceling statement due to statement timeout
```

| Parameter | What it cuts |
|---|---|
| `statement_timeout` | a long query |
| `lock_timeout` | waiting for a lock |
| `idle_in_transaction_session_timeout` | a forgotten transaction |

They protect even when the client did not cancel the query. `application_name` is visible in `pg_stat_activity`.

## Connection state

```go
package main

import (
	"context"
	"fmt"

	"github.com/jackc/pgx/v5"
	"github.com/jackc/pgx/v5/pgxpool"
)

func main() {
	ctx := context.Background()
	config, _ := pgxpool.ParseConfig("postgres://postgres:postgres@127.0.0.1:55432/postgres")
	config.MaxConns = 1
	config.AfterConnect = func(_ context.Context, _ *pgx.Conn) error {
		fmt.Println("new connection")
		return nil
	}
	pool, _ := pgxpool.NewWithConfig(ctx, config)
	defer pool.Close()

	var value string
	pool.Exec(ctx, "SET search_path = secret")
	pool.QueryRow(ctx, "SHOW search_path").Scan(&value)
	fmt.Println("next user sees:", value)

	// SET LOCAL lives only until the end of the transaction
	pool.Exec(ctx, "RESET search_path")
	pgx.BeginFunc(ctx, pool, func(tx pgx.Tx) error {
		_, err := tx.Exec(ctx, "SET LOCAL search_path = secret")
		return err
	})
	pool.QueryRow(ctx, "SHOW search_path").Scan(&value)
	fmt.Println("after transaction:", value)
}
```

```text
new connection
next user sees: secret
after transaction: "$user", public
```

- The connection is the same one, so the next user saw the `SET`.
- `SET LOCAL` inside a transaction is safe.
- The same applies to temporary tables, session-level advisory locks and `LISTEN`.

## Related materials

- [database/sql](../01-database-sql/overview.en.md)
- [pgx](../02-pgx/overview.en.md)
- [Synchronisation and context](../../../golang/modules/10-synchronization-and-context/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)
- [Middleware](../../../go-web/modules/03-middleware/overview.en.md)

## Sources

- [Client connection defaults](https://www.postgresql.org/docs/17/runtime-config-client.html)
- [Connections and authentication](https://www.postgresql.org/docs/17/runtime-config-connection.html)
- [SET](https://www.postgresql.org/docs/17/sql-set.html)
