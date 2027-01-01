---
title: "09 · Bulk operations and performance: basics"
lang: en
track: go-databases
kind: module
doc: basics
slug: 09-bulk-and-performance
part: 3
tags: [go, postgresql, performance, bulk-insert, query-optimization, pagination]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 09 · Bulk operations and performance: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 02](../02-pgx/basics.en.md), [module 03](../03-pool-and-context/basics.en.md) · **Time:** ~1 h

## What this module is about

The nightly load of sales takes an hour. The page of orders opens for three seconds although every query takes a millisecond. Both troubles come from the number of queries. By the end of the module the reader can:

- choose a way of inserting;
- find and remove N+1;
- read a query plan.

## Model: delivering water

Imagine a warehouse at the other end of the city. A hundred bottles can be brought in a hundred trips or in one. The bottles are the same, but almost all the time goes to the road: this is the network **round trip**. Also for every separate `INSERT` the warehouse locks the door and signs a journal: this is `COMMIT`. Bulk ways save both the road and the signatures.

```mermaid
flowchart LR
  A[INSERT x 10000] -->|10000 trips, 10000 commits| D[(database)]
  B[batch] -->|a few trips| D
  C[COPY] -->|one stream| D
```

## Setup

PostgreSQL on port 55432 as in [module 01](../01-database-sql/basics.en.md), and `go get github.com/jackc/pgx/v5`.

## Five ways to insert

```go
package main

import (
	"context"
	"fmt"
	"log"
	"time"

	"github.com/jackc/pgx/v5"
	"github.com/jackc/pgx/v5/pgxpool"
)

const dsn = "postgres://postgres:postgres@127.0.0.1:55432/postgres"

type Sale struct {
	Tea   string
	Packs int
}

func main() {
	ctx := context.Background()
	pool, err := pgxpool.New(ctx, dsn)
	if err != nil {
		log.Fatal(err)
	}
	defer pool.Close()
	if _, err := pool.Exec(ctx, "DROP TABLE IF EXISTS sales; CREATE TABLE sales (tea text NOT NULL, packs int NOT NULL)"); err != nil {
		log.Fatal(err)
	}
	sales := make([]Sale, 10_000)
	for i := range sales {
		sales[i] = Sale{[]string{"Sencha", "Assam", "Oolong"}[i%3], i%5 + 1}
	}

	ways := []struct {
		name string
		run  func() error
	}{
		{"one by one", func() error {
			for _, s := range sales {
				if _, err := pool.Exec(ctx, "INSERT INTO sales VALUES ($1, $2)", s.Tea, s.Packs); err != nil {
					return err
				}
			}
			return nil
		}},
		{"one transaction", func() error {
			return pgx.BeginFunc(ctx, pool, func(tx pgx.Tx) error {
				for _, s := range sales {
					if _, err := tx.Exec(ctx, "INSERT INTO sales VALUES ($1, $2)", s.Tea, s.Packs); err != nil {
						return err
					}
				}
				return nil
			})
		}},
		{"batch", func() error {
			batch := &pgx.Batch{}
			for _, s := range sales {
				batch.Queue("INSERT INTO sales VALUES ($1, $2)", s.Tea, s.Packs)
			}
			return pool.SendBatch(ctx, batch).Close()
		}},
		{"unnest", func() error {
			teas, packs := make([]string, len(sales)), make([]int, len(sales))
			for i, s := range sales {
				teas[i], packs[i] = s.Tea, s.Packs
			}
			_, err := pool.Exec(ctx, "INSERT INTO sales SELECT * FROM unnest($1::text[], $2::int[])", teas, packs)
			return err
		}},
		{"copy", func() error {
			_, err := pool.CopyFrom(ctx, pgx.Identifier{"sales"}, []string{"tea", "packs"},
				pgx.CopyFromSlice(len(sales), func(i int) ([]any, error) {
					return []any{sales[i].Tea, sales[i].Packs}, nil
				}))
			return err
		}},
	}
	for _, way := range ways {
		started := time.Now()
		if err := way.run(); err != nil {
			log.Fatal(way.name, err)
		}
		fmt.Printf("%-16s %5d ms\n", way.name, time.Since(started).Milliseconds())
	}
	var count int
	pool.QueryRow(ctx, "SELECT count(*) FROM sales").Scan(&count)
	fmt.Println("rows:", count)
}
```

```text
one by one        9647 ms
one transaction   3414 ms
batch              176 ms
unnest              31 ms
copy                21 ms
rows: 50000
```

Walkthrough:

- **One by one** is a query and a `COMMIT` for every row.
- **One transaction** removes the `COMMIT`s, the road remains.
- A **batch** sends all queries in a row without waiting for answers. The queries may differ.
- **unnest** passes two arrays and unfolds them into rows: one query with two parameters. `ON CONFLICT` and `RETURNING` can be added to it.
- **CopyFrom** uses the `COPY` protocol: a stream of rows without parsing SQL. One bad row cancels everything.

The program and the database are on one machine. Over a network with a latency of 1 ms ten thousand separate queries would take at least ten seconds more, and `COPY` would hardly change.

## A query in a loop

```go
package main

import (
	"context"
	"fmt"
	"log"

	"github.com/jackc/pgx/v5"
	"github.com/jackc/pgx/v5/pgxpool"
)

const dsn = "postgres://postgres:postgres@127.0.0.1:55432/postgres"

// Counter is a tracer: it sees every query of the pool.
type Counter struct{ queries int }

func (c *Counter) TraceQueryStart(ctx context.Context, _ *pgx.Conn, _ pgx.TraceQueryStartData) context.Context {
	c.queries++
	return ctx
}

func (c *Counter) TraceQueryEnd(context.Context, *pgx.Conn, pgx.TraceQueryEndData) {}

type Line struct {
	OrderID int
	Tea     string
}

func main() {
	ctx := context.Background()
	config, err := pgxpool.ParseConfig(dsn)
	if err != nil {
		log.Fatal(err)
	}
	counter := &Counter{}
	config.ConnConfig.Tracer = counter
	pool, err := pgxpool.NewWithConfig(ctx, config)
	if err != nil {
		log.Fatal(err)
	}
	defer pool.Close()
	_, err = pool.Exec(ctx, `
		DROP TABLE IF EXISTS lines, orders;
		CREATE TABLE orders (id int PRIMARY KEY);
		CREATE TABLE lines (order_id int NOT NULL REFERENCES orders, tea text NOT NULL);
		INSERT INTO orders SELECT generate_series(1, 100);
		INSERT INTO lines SELECT 1 + n % 100, 'tea ' || n FROM generate_series(1, 300) AS n`)
	if err != nil {
		log.Fatal(err)
	}
	ids, err := queryIDs(ctx, pool)
	if err != nil {
		log.Fatal(err)
	}

	counter.queries = 0
	slow := map[int][]string{}
	for _, id := range ids { // a query for every order
		rows, _ := pool.Query(ctx, "SELECT tea FROM lines WHERE order_id = $1", id)
		teas, err := pgx.CollectRows(rows, pgx.RowTo[string])
		if err != nil {
			log.Fatal(err)
		}
		slow[id] = teas
	}
	fmt.Println("in a loop:", counter.queries, "queries,", len(slow), "orders")

	counter.queries = 0
	fast := map[int][]string{}
	rows, _ := pool.Query(ctx, "SELECT order_id, tea FROM lines WHERE order_id = ANY($1)", ids)
	lines, err := pgx.CollectRows(rows, pgx.RowToStructByPos[Line])
	if err != nil {
		log.Fatal(err)
	}
	for _, line := range lines {
		fast[line.OrderID] = append(fast[line.OrderID], line.Tea)
	}
	fmt.Println("with ANY:", counter.queries, "query,", len(fast), "orders")
}

func queryIDs(ctx context.Context, pool *pgxpool.Pool) ([]int, error) {
	rows, _ := pool.Query(ctx, "SELECT id FROM orders ORDER BY id LIMIT 100")
	return pgx.CollectRows(rows, pgx.RowTo[int])
}
```

```text
in a loop: 100 queries, 100 orders
with ANY: 1 query, 100 orders
```

Walkthrough:

- A hundred orders are a hundred queries. Together with the query for the list it is 101: hence the name **N+1**.
- `= ANY($1)` accepts a Go slice as an array and takes all rows at once. A `map` distributes them among orders.
- The counter is made through a `Tracer`: the pool calls it for every query. This is how N+1 is found in tests.

The condition `IN ($1, $2, …)` with a variable number of parameters is not needed: `ANY` is simpler, and the limit of 65,535 parameters does not get in the way.

## A query plan

```go
package main

import (
	"context"
	"fmt"
	"log"

	"github.com/jackc/pgx/v5"
	"github.com/jackc/pgx/v5/pgxpool"
)

const dsn = "postgres://postgres:postgres@127.0.0.1:55432/postgres"

func explain(ctx context.Context, pool *pgxpool.Pool, query string, args ...any) {
	rows, _ := pool.Query(ctx, "EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, BUFFERS OFF, SUMMARY OFF) "+query, args...)
	lines, err := pgx.CollectRows(rows, pgx.RowTo[string])
	if err != nil {
		log.Fatal(err)
	}
	for _, line := range lines {
		fmt.Println(line)
	}
}

func main() {
	ctx := context.Background()
	pool, err := pgxpool.New(ctx, dsn)
	if err != nil {
		log.Fatal(err)
	}
	defer pool.Close()
	_, err = pool.Exec(ctx, `
		DROP TABLE IF EXISTS visits;
		CREATE TABLE visits (id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY, customer int NOT NULL, page text NOT NULL);
		INSERT INTO visits (customer, page) SELECT n % 5000, 'page' FROM generate_series(1, 200000) AS n;
		SET max_parallel_workers_per_gather = 0;
		ANALYZE visits`)
	if err != nil {
		log.Fatal(err)
	}
	query := "SELECT id FROM visits WHERE customer = $1 ORDER BY id DESC LIMIT 3"
	explain(ctx, pool, "SELECT count(*) FROM visits WHERE customer = $1", 42)
	if _, err := pool.Exec(ctx, "CREATE INDEX visits_customer ON visits (customer, id)"); err != nil {
		log.Fatal(err)
	}
	fmt.Println()
	explain(ctx, pool, query, 42)
}
```

```text
Aggregate (actual rows=1 loops=1)
  ->  Seq Scan on visits (actual rows=40 loops=1)
        Filter: (customer = 42)
        Rows Removed by Filter: 199960

Limit (actual rows=3 loops=1)
  ->  Index Only Scan Backward using visits_customer on visits (actual rows=3 loops=1)
        Index Cond: (customer = 42)
        Heap Fetches: 3
```

Walkthrough:

- `Seq Scan` read the whole table: two hundred thousand rows for the sake of forty.
- With the index `(customer, id)` the database read exactly three rows: they already lie in order, no sorting is needed.
- `Index Only Scan` means that the index itself was enough.

`EXPLAIN` shows a plan, `ANALYZE` also runs the query: with `DELETE` this deletes rows. In detail in [the module about plans](../../../postgresql/modules/09-performance-explain/basics.en.md).

## When to use

| Criterion | `Batch` | `unnest` | `CopyFrom` | A temporary table |
|---|---|---|---|---|
| speed | high | very high | the highest | the highest |
| `ON CONFLICT` | yes | yes | no | yes, as a second step |
| `RETURNING` | yes | yes | no | yes |
| different queries | yes | no | no | no |

## Try it yourself

<details>
<summary>Add a row with an empty (`nil`) tea into the middle of the `CopyFrom` data.</summary>


The error `23502` comes, and no row is saved: `COPY` is one command.


</details>

<details>
<summary>Create an index `(id, customer)` instead of `(customer, id)`.</summary>


It does not help to find a customer: the database goes by numbers and checks every row. The order of columns matters.


</details>

## Beginner mistakes

- ❌ `INSERT` in a loop for thousands of rows → ✅ `unnest` or `CopyFrom`.
- ❌ A query inside `for rows.Next()` → ✅ collect the numbers and use `ANY`.
- ❌ Gluing `VALUES` from strings → ✅ array parameters.
- ❌ An index for every column → ✅ for real queries: each one slows writes down.

## Summary

- Count queries and not only milliseconds.
- `COPY` for volume, `unnest` for flexibility.
- A plan explains why it is slow.

**Next:** fast queries still have to be arranged so that the rules of the stall do not drown in SQL: [module 10](../10-design/overview.en.md).

## Related materials

- [pgx](../02-pgx/overview.en.md)
- [The pool and context](../03-pool-and-context/overview.en.md)
- [PostgreSQL query plans](../../../postgresql/modules/09-performance-explain/overview.en.md)
- [Performance in Rust](../../../rust-databases/modules/09-performance/overview.en.md)

## Sources

- [pgx: CopyFrom](https://pkg.go.dev/github.com/jackc/pgx/v5#Conn.CopyFrom)
- [PostgreSQL: populating a database](https://www.postgresql.org/docs/17/populate.html)
