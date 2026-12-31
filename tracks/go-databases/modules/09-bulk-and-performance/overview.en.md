---
title: "09 · Bulk operations and performance"
lang: en
track: go-databases
kind: module
doc: overview
slug: 09-bulk-and-performance
part: 3
levels: [1, 2, 3, 4]
tags: [go, postgresql, performance, bulk-insert, query-optimization, pagination]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 09 · Bulk operations and performance

🌐 [Русский](overview.ru.md) · **English**

> A database is usually fast. What is slow is the conversation with it: ten thousand short questions instead of one.

## In short

The module loads thousands of sales in five ways, finds extra queries, reads a plan from Go and pages through a large journal.

## Key ideas

- Every query pays for the way there and back.
- `COPY` is the fastest insert, `unnest` the most flexible.
- A loop with a query inside is N+1.
- A plan shows what the database really did.
- A large answer is read row by row.

## Minimal example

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

## When to use it and when not

| Task | Way |
|---|---|
| one or two rows | an ordinary `INSERT` |
| tens of different queries | `Batch` |
| thousands of rows with `ON CONFLICT` | `unnest` |
| hundreds of thousands of rows | `CopyFrom` |
| moving whole databases | `pg_dump`, `COPY` from a file |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | five ways to insert, N+1, a plan |
| [2. Advanced](advanced.en.md) | paging, large answers, finding the slow |
| [3. Expert](expert.en.md) | pgx modes, a generic plan, loading, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-databases 09-bulk-and-performance level 5` |
| 6. Tests | not created yet — `/learn go-databases 09-bulk-and-performance level 6` |

## Related materials

- [pgx](../02-pgx/overview.en.md)
- [The pool and context](../03-pool-and-context/overview.en.md)
- [PostgreSQL query plans](../../../postgresql/modules/09-performance-explain/overview.en.md)
- [Performance in Rust](../../../rust-databases/modules/09-performance/overview.en.md)
