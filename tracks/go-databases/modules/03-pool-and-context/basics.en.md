---
title: "03 · Pool and context: basics"
lang: en
track: go-databases
kind: module
doc: basics
slug: 03-pool-and-context
part: 1
tags: [golang, connection-pool, context, pgx, timeouts]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# 03 · Pool and context: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 02](../02-pgx/basics.en.md), [context](../../../golang/modules/10-synchronization-and-context/basics.en.md) · **Time:** ~1.5 h

## What this module is about

The "Tea Stall" service handles many requests at once. Opening a connection for each is expensive, and one for all cannot be used. By the end of the module the reader can:

- create a `pgxpool` pool;
- limit query and waiting time;
- look at pool statistics.

## Model: a rental desk

A **pool** is a desk with several sets of gear. Take one, work, return it. If all are out, you wait in line.

```mermaid
flowchart LR
  H1["handler"] --> P["pool (MaxConns = 3)"]
  H2["handler"] --> P
  H3["handler"] --> P
  H4["handler (waits)"] -.-> P
  P --> DB["PostgreSQL: 3 backend processes"]
```

## Setup

The server and module from [module 01](../01-database-sql/basics.en.md). `pgxpool` is part of pgx. The outputs were obtained on PostgreSQL 17 and pgx 5.14.

## The pool at work

```go
package main

import (
	"context"
	"fmt"
	"log"
	"sync"
	"time"

	"github.com/jackc/pgx/v5/pgxpool"
)

const dsn = "postgres://postgres:postgres@127.0.0.1:55432/postgres"

func main() {
	ctx := context.Background()
	config, err := pgxpool.ParseConfig(dsn)
	if err != nil {
		log.Fatal(err)
	}
	config.MaxConns = 3

	pool, err := pgxpool.NewWithConfig(ctx, config)
	if err != nil {
		log.Fatal(err)
	}
	defer pool.Close()

	var (
		wg    sync.WaitGroup
		mu    sync.Mutex
		pids  = map[uint32]int{}
		start = time.Now()
	)
	for range 9 {
		wg.Go(func() {
			var pid uint32
			err := pool.QueryRow(ctx, "SELECT pg_backend_pid() FROM pg_sleep(0.2)").Scan(&pid)
			if err != nil {
				log.Fatal(err)
			}
			mu.Lock()
			defer mu.Unlock()
			pids[pid]++
		})
	}
	wg.Wait()

	stat := pool.Stat()
	fmt.Println("connections used:", len(pids))
	fmt.Println("total:", stat.TotalConns(), "max:", stat.MaxConns())
	fmt.Println("acquires:", stat.AcquireCount(), "had to wait:", stat.EmptyAcquireCount() > 0)
	fmt.Println("about 3 rounds of 200ms:", time.Since(start) >= 600*time.Millisecond)
}
```

```text
connections used: 3
total: 3 max: 3
acquires: 9 had to wait: true
about 3 rounds of 200ms: true
```

Walkthrough:

- Nine queries of 200 ms went through three connections in three waves.
- `pg_backend_pid` shows the server process: no more distinct values than `MaxConns`.
- `EmptyAcquireCount` counts the times there was no free connection.
- `pool.QueryRow` takes a connection and returns it after `Scan`.

## Cancellation and timeouts

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"time"

	"github.com/jackc/pgx/v5/pgxpool"
)

func main() {
	ctx := context.Background()
	pool, _ := pgxpool.New(ctx, "postgres://postgres:postgres@127.0.0.1:55432/postgres?pool_max_conns=1")
	defer pool.Close()

	short, cancel := context.WithTimeout(ctx, 200*time.Millisecond)
	defer cancel()
	start := time.Now()
	_, err := pool.Exec(short, "SELECT pg_sleep(5)")
	fmt.Println(errors.Is(err, context.DeadlineExceeded), time.Since(start) < time.Second)

	// the pool replaces the broken connection
	var one int
	fmt.Println(pool.QueryRow(ctx, "SELECT 1").Scan(&one), one)

	conn, _ := pool.Acquire(ctx) // the only connection is taken
	defer conn.Release()
	wait, cancelWait := context.WithTimeout(ctx, 200*time.Millisecond)
	defer cancelWait()
	err = pool.QueryRow(wait, "SELECT 1").Scan(&one)
	fmt.Println(errors.Is(err, context.DeadlineExceeded))
}
```

```text
true true
<nil> 1
true
```

Walkthrough:

- The deadline interrupted a five-second query after 200 ms.
- The interrupted connection is closed, and the pool opens a new one.
- Waiting for a free connection is limited by the same context.

Without a deadline a query on a busy pool waits for as long as it takes. In an HTTP service take `r.Context()` and add your own timeout.

## When to use

**A pool is needed** by any long-living service.

**Not needed** in a short script with one query.

| Pool | When |
|---|---|
| `pgxpool` | pgx code |
| `*sql.DB` | `database/sql` code |
| PgBouncer | too many connections from all instances |

## Try it yourself

<details>
<summary>Set `MaxConns = 9` in the first example. What changes?</summary>


All queries go at once: up to nine different processes and about 200 ms in total.


</details>

<details>
<summary>What happens if `conn.Release()` is not called after `Acquire`?</summary>


The connection does not return to the pool; after `MaxConns` such leaks all queries will wait.


</details>

## Beginner mistakes

- ❌ A pool per HTTP request → ✅ one per application.
- ❌ `context.Background()` in a handler → ✅ `r.Context()` with a timeout.
- ❌ A forgotten `Release` → ✅ `defer conn.Release()`.
- ❌ A huge pool "just in case" → ✅ sized to what the server can do.

## Summary

- A pool reuses connections and limits their number.
- The context limits both waiting and the query.
- `Stat` shows whether the pool is enough.

**Next:** several queries that must happen together are combined into a transaction — [module 04 in the roadmap](../../overview.en.md).

## Related materials

- [database/sql](../01-database-sql/overview.en.md)
- [pgx](../02-pgx/overview.en.md)
- [Synchronisation and context](../../../golang/modules/10-synchronization-and-context/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)
- [Middleware](../../../go-web/modules/03-middleware/overview.en.md)

## Sources

- [pgxpool](https://pkg.go.dev/github.com/jackc/pgx/v5/pgxpool)
- [Managing connections](https://go.dev/doc/database/manage-connections)
- [context](https://pkg.go.dev/context)
