---
title: "03 · Pool and context"
lang: en
track: go-databases
kind: module
doc: overview
slug: 03-pool-and-context
part: 1
levels: [1, 2, 3, 4]
tags: [golang, connection-pool, context, pgx, timeouts]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# 03 · Pool and context

🌐 [Русский](overview.ru.md) · **English**

> A pool keeps a limited number of connections and hands them out for the duration of work. `context` sets how long to wait for a connection and how long a query may run.

## In short

The module covers `pgxpool`, cancellation and timeouts, choosing the pool size, server-side timeouts and the state left on a connection.

## Key ideas

- A PostgreSQL connection is a separate server process, their number is limited.
- When the pool is busy, a query waits.
- Every query gets a context with a deadline.
- `SET` without `LOCAL` survives the return to the pool.
- The pool size is calculated over all service instances.

## Minimal example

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

## When to use it and when not

| Task | Tool |
|---|---|
| A service with parallel requests | a pool in the application |
| A one-off utility | one `pgx.Conn` |
| Many service instances | a pool plus an external pooler (PgBouncer) |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | the `pgxpool` pool, query cancellation and timeouts |
| [2. Advanced](advanced.en.md) | pool size, statistics, server timeouts, connection state |
| [3. Expert](expert.en.md) | pool settings and hooks, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-databases 03-pool-and-context level 5` |
| 6. Tests | not created yet — `/learn go-databases 03-pool-and-context level 6` |

## Related materials

- [database/sql](../01-database-sql/overview.en.md)
- [pgx](../02-pgx/overview.en.md)
- [Synchronisation and context](../../../golang/modules/10-synchronization-and-context/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)
- [Middleware](../../../go-web/modules/03-middleware/overview.en.md)
- [11 · Redis and caching (Go databases)](../11-redis-and-caching/overview.en.md)
