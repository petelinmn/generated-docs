---
title: "Exercises: 09 · Bulk operations and performance"
lang: en
track: go-databases
kind: module
doc: exercises
slug: 09-bulk-and-performance
part: 3
tags: [go, postgresql, performance, bulk-insert, query-optimization, pagination]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Exercises: 09 · Bulk operations and performance

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Update a price list

**Task:** the supplier sends a price list. Add new teas, update changed prices, do not touch equal ones, return both numbers.

<details>
<summary>Hint</summary>


`COPY` into a temporary table, then `INSERT … ON CONFLICT … WHERE`. A new row has `xmax = 0`.


</details>

<details>
<summary>Solution</summary>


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

type Price struct {
	Tea   string
	Cents int
}

func load(ctx context.Context, pool *pgxpool.Pool, prices []Price) (inserted, updated int, err error) {
	err = pgx.BeginFunc(ctx, pool, func(tx pgx.Tx) error {
		if _, err := tx.Exec(ctx, "CREATE TEMP TABLE incoming (LIKE prices) ON COMMIT DROP"); err != nil {
			return err
		}
		_, err := tx.CopyFrom(ctx, pgx.Identifier{"incoming"}, []string{"tea", "cents"},
			pgx.CopyFromSlice(len(prices), func(i int) ([]any, error) {
				return []any{prices[i].Tea, prices[i].Cents}, nil
			}))
		if err != nil {
			return err
		}
		return tx.QueryRow(ctx, `
			WITH merged AS (
				INSERT INTO prices SELECT * FROM incoming
				ON CONFLICT (tea) DO UPDATE SET cents = excluded.cents
				WHERE prices.cents <> excluded.cents
				RETURNING xmax = 0 AS fresh
			)
			SELECT count(*) FILTER (WHERE fresh), count(*) FILTER (WHERE NOT fresh) FROM merged`).
			Scan(&inserted, &updated)
	})
	return inserted, updated, err
}

func main() {
	ctx := context.Background()
	pool, err := pgxpool.New(ctx, dsn)
	if err != nil {
		log.Fatal(err)
	}
	defer pool.Close()
	_, err = pool.Exec(ctx, `DROP TABLE IF EXISTS prices; CREATE TABLE prices (tea text PRIMARY KEY, cents int NOT NULL);
		INSERT INTO prices VALUES ('Sencha', 450), ('Assam', 300)`)
	if err != nil {
		log.Fatal(err)
	}
	fmt.Println(load(ctx, pool, []Price{{"Sencha", 480}, {"Assam", 300}, {"Oolong", 720}}))
}
```

```text
1 1 <nil>
```

`ON COMMIT DROP` removes the temporary table together with the transaction. The trick with `xmax` is a detail of the PostgreSQL implementation and not a promise of the documentation.


</details>

## 2. A test against N+1

**Task:** make a test fail if the page of orders makes more than three queries.

<details>
<summary>Solution</summary>


Take `Counter` from [the basics](basics.en.md) as the `Tracer` of the pool in a test, create 1 order and measure the number of queries, then 10 orders and measure again. The numbers must be equal. Such a comparison is more reliable than a constant limit: it catches exactly the growth.


</details>

## 3. An export without a long connection

**Task:** export 10 million rows without holding a transaction for an hour.

<details>
<summary>Solution</summary>


Read in pages by the key: `WHERE id > $1 ORDER BY id LIMIT 10000`, every page is a separate query, the last number is the next border. The snapshot is not single then: rows changed on the way appear in their new form. If an exact cut is needed, export from a replica in one `REPEATABLE READ` transaction.


</details>
