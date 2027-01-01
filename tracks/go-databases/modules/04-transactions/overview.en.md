---
title: "04 · Transactions"
lang: en
track: go-databases
kind: module
doc: overview
slug: 04-transactions
part: 1
levels: [1, 2, 3, 4]
tags: [golang, transactions, isolation, serializable, retry]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 04 · Transactions

🌐 [Русский](overview.ru.md) · **English**

> A transaction makes several queries one action: all or nothing.

## In short

The module covers transactions in pgx and `database/sql`, isolation, the lost update, retries and savepoints.

## Key ideas

- All queries of a transaction go through `tx`, not through the pool.
- `defer tx.Rollback` is placed right after `Begin`.
- After an error in PostgreSQL the whole transaction is aborted.
- The isolation level determines what concurrent transactions see.
- A serialization conflict is cured by repeating the whole transaction.

## Minimal example

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"log"

	"github.com/jackc/pgx/v5"
	"github.com/jackc/pgx/v5/pgxpool"
)

const dsn = "postgres://postgres:postgres@127.0.0.1:55432/postgres"

var ErrNotEnough = errors.New("not enough stock")

func order(ctx context.Context, pool *pgxpool.Pool, product string, quantity int) error {
	return pgx.BeginFunc(ctx, pool, func(tx pgx.Tx) error {
		if _, err := tx.Exec(ctx, "INSERT INTO orders (product, quantity) VALUES ($1, $2)", product, quantity); err != nil {
			return err
		}
		tag, err := tx.Exec(ctx,
			"UPDATE stock SET left_count = left_count - $2 WHERE product = $1 AND left_count >= $2",
			product, quantity)
		if err != nil {
			return err
		}
		if tag.RowsAffected() == 0 {
			return ErrNotEnough // the INSERT above is rolled back too
		}
		return nil
	})
}

func main() {
	ctx := context.Background()
	pool, err := pgxpool.New(ctx, dsn)
	if err != nil {
		log.Fatal(err)
	}
	defer pool.Close()

	_, err = pool.Exec(ctx, `
		DROP TABLE IF EXISTS orders, stock;
		CREATE TABLE stock (product text PRIMARY KEY, left_count int NOT NULL);
		CREATE TABLE orders (id serial PRIMARY KEY, product text NOT NULL, quantity int NOT NULL);
		INSERT INTO stock VALUES ('sencha', 5);`)
	if err != nil {
		log.Fatal(err)
	}

	for _, quantity := range []int{3, 4} {
		err := order(ctx, pool, "sencha", quantity)
		fmt.Printf("order %d: %v\n", quantity, err)
	}

	var left, orders int
	err = pool.QueryRow(ctx, "SELECT left_count, (SELECT count(*) FROM orders) FROM stock").Scan(&left, &orders)
	if err != nil {
		log.Fatal(err)
	}
	fmt.Println("left:", left, "orders:", orders)
}
```

```text
order 3: <nil>
order 4: not enough stock
left: 2 orders: 1
```

## When to use it and when not

| Situation | Solution |
|---|---|
| several related changes | a transaction |
| one change with a condition | a single `UPDATE ... WHERE` |
| a call to an external service | outside the transaction |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `Begin`, `Commit`, `Rollback`, the boundary in code |
| [2. Advanced](advanced.en.md) | isolation levels, locks, retry on conflict |
| [3. Expert](expert.en.md) | savepoints, idempotency, deadlocks, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-databases 04-transactions level 5` |
| 6. Tests | not created yet — `/learn go-databases 04-transactions level 6` |

## Related materials

- [Pool and context](../03-pool-and-context/overview.en.md)
- [sqlc](../05-sqlc/overview.en.md)
- [Transactions and isolation](../../../sql/modules/12-transactions-and-isolation/overview.en.md)
- [03 · Transactions (Rust databases)](../../../rust-databases/modules/03-transactions/overview.en.md)
- [07 · Migrations (Go databases)](../07-migrations/overview.en.md)
- [10 · The data access layer (Go databases)](../10-design/overview.en.md)
- [05 · Data and the outbox (Go microservices)](../../../go-microservices/modules/05-data-and-outbox/overview.en.md)
