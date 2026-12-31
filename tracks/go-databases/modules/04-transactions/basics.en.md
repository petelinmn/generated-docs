---
title: "04 · Transactions: basics"
lang: en
track: go-databases
kind: module
doc: basics
slug: 04-transactions
part: 1
tags: [golang, transactions, isolation, serializable, retry]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 04 · Transactions: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 02](../02-pgx/basics.en.md), [module 03](../03-pool-and-context/basics.en.md), [transactions in SQL](../../../sql/modules/12-transactions-and-isolation/overview.en.md) · **Time:** ~1.5 h

## What this module is about

A "Tea Stall" order is two records: the order row and the stock decrease. If the program crashes between them or the stock is not enough, an order without a write-off remains. By the end of the module the reader can:

- combine queries into a transaction;
- reliably roll it back on an error;
- not step outside it by accident.

## Model: a draft of a transfer

A **transaction** is a set of changes applied as a whole on `COMMIT` or cancelled on `ROLLBACK`. Until it is committed, other connections do not see the changes.

In Go a transaction is an object holding **one connection** from the pool until the end.

```mermaid
sequenceDiagram
  participant G as Go
  participant C as one connection
  participant D as PostgreSQL
  G->>C: Begin
  C->>D: BEGIN
  G->>C: tx.Exec INSERT, tx.Exec UPDATE
  alt no error
    G->>C: Commit
    C->>D: COMMIT
  else error
    G->>C: Rollback
    C->>D: ROLLBACK
  end
```

## Setup

PostgreSQL is needed; in the examples it listens on port 55432. Running it in a container:

```bash
docker run --name learn-godb -e POSTGRES_PASSWORD=postgres -p 127.0.0.1:55432:5432 -d postgres:17-alpine
```

## Two queries as one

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

Walkthrough:

- `pgx.BeginFunc` starts a transaction, calls the function and does `Commit` if it returned `nil`, otherwise `Rollback`.
- The second order first inserted a row and then the stock was not enough. The rollback removed it too: there is one order.
- The `left_count >= $2` condition checks the stock and writes off with one query.

## The same by hand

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

func main() {
	ctx := context.Background()
	pool, err := pgxpool.New(ctx, dsn)
	if err != nil {
		log.Fatal(err)
	}
	defer pool.Close()
	pool.Exec(ctx, "DROP TABLE IF EXISTS note; CREATE TABLE note (text text NOT NULL)")

	tx, err := pool.Begin(ctx)
	if err != nil {
		log.Fatal(err)
	}
	defer tx.Rollback(ctx) // does nothing after a successful Commit

	if _, err := tx.Exec(ctx, "INSERT INTO note VALUES ('first')"); err != nil {
		log.Fatal(err)
	}
	var inside, outside int
	tx.QueryRow(ctx, "SELECT count(*) FROM note").Scan(&inside)
	pool.QueryRow(ctx, "SELECT count(*) FROM note").Scan(&outside)
	fmt.Println("inside:", inside, "outside:", outside)

	_, err = tx.Exec(ctx, "INSERT INTO note VALUES (NULL)")
	fmt.Println("insert failed:", err != nil)
	_, err = tx.Exec(ctx, "SELECT 1")
	fmt.Println(err)

	err = tx.Commit(ctx)
	fmt.Println("commit:", err, errors.Is(err, pgx.ErrTxCommitRollback))
	fmt.Println("rollback after commit:", tx.Rollback(ctx))
	pool.QueryRow(ctx, "SELECT count(*) FROM note").Scan(&outside)
	fmt.Println("rows:", outside)
}
```

```text
inside: 1 outside: 0
insert failed: true
ERROR: current transaction is aborted, commands ignored until end of transaction block (SQLSTATE 25P02)
commit: commit unexpectedly resulted in rollback true
rollback after commit: tx is closed
rows: 0
```

- `defer tx.Rollback(ctx)` right after `Begin` closes all exit paths, including a panic. After `Commit` it does nothing, only returns `ErrTxClosed`.
- The change is visible inside the transaction and invisible through the pool: they are different connections. A query through `pool` inside a transaction is a common mistake.
- After an error PostgreSQL rejects all commands (code 25P02) until the transaction ends.
- `Commit` of such a transaction actually rolls it back; pgx reports it with the `ErrTxCommitRollback` error.

## When to use

| Task | Tool |
|---|---|
| several changes together | a transaction |
| a consistent read of several tables | a read-only `RepeatableRead` transaction |
| one statement | it already has a transaction inside |

A transaction is kept **short**: no waiting for a user, HTTP responses or emails inside. While it is open, a connection is busy and rows are locked.

## Try it yourself

<details>
<summary>Replace the first `tx.Exec` in `order` with `pool.Exec`. What does the output show?</summary>


There will be two orders: the insert happened outside the transaction and was not rolled back.


</details>

<details>
<summary>What happens if both `Commit` and `Rollback` are forgotten?</summary>


The connection does not return to the pool; after a few such calls queries hang waiting, and the locks stay.


</details>

## Beginner mistakes

- ❌ `pool.Query` inside a transaction → ✅ only `tx`.
- ❌ No `defer Rollback` → ✅ right after `Begin`.
- ❌ Ignoring the `Commit` error → ✅ without a successful `Commit` there is no data.
- ❌ An HTTP request inside a transaction → ✅ before or after it.

## Summary

- A transaction is all or nothing on one connection.
- `BeginFunc` takes care of finishing.
- An error aborts the whole transaction.
- The transaction boundary is short and visible in code.

**Next:** writing `Scan` for every query by hand is tedious. sqlc generates this code from SQL: [module 05](../05-sqlc/overview.en.md).

## Related materials

- [Pool and context](../03-pool-and-context/overview.en.md)
- [sqlc](../05-sqlc/overview.en.md)
- [Transactions and isolation](../../../sql/modules/12-transactions-and-isolation/overview.en.md)

## Sources

- [pgx: transactions](https://pkg.go.dev/github.com/jackc/pgx/v5#hdr-Transactions)
- [Executing transactions](https://go.dev/doc/database/execute-transactions)
- [PostgreSQL: BEGIN](https://www.postgresql.org/docs/17/sql-begin.html)
