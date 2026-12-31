---
title: "04 · Transactions: advanced"
lang: en
track: go-databases
kind: module
doc: advanced
slug: 04-transactions
part: 1
tags: [golang, transactions, isolation, serializable, retry]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 04 · Transactions: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## Isolation and the lost update

Two transactions read one value and write a result computed in the program.

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"log"

	"github.com/jackc/pgx/v5"
	"github.com/jackc/pgx/v5/pgconn"
	"github.com/jackc/pgx/v5/pgxpool"
)

const dsn = "postgres://postgres:postgres@127.0.0.1:55432/postgres"

// two interleaved transactions read the same balance and write their own result
func run(ctx context.Context, pool *pgxpool.Pool, level pgx.TxIsoLevel) {
	pool.Exec(ctx, "DROP TABLE IF EXISTS account; CREATE TABLE account (id int PRIMARY KEY, points int); INSERT INTO account VALUES (1, 100)")

	a, _ := pool.BeginTx(ctx, pgx.TxOptions{IsoLevel: level})
	b, _ := pool.BeginTx(ctx, pgx.TxOptions{IsoLevel: level})
	defer a.Rollback(ctx)
	defer b.Rollback(ctx)

	var seenA, seenB int
	a.QueryRow(ctx, "SELECT points FROM account WHERE id = 1").Scan(&seenA)
	b.QueryRow(ctx, "SELECT points FROM account WHERE id = 1").Scan(&seenB)

	a.Exec(ctx, "UPDATE account SET points = $1 WHERE id = 1", seenA+10)
	if err := a.Commit(ctx); err != nil {
		log.Fatal(err)
	}
	_, err := b.Exec(ctx, "UPDATE account SET points = $1 WHERE id = 1", seenB+5)
	if err == nil {
		err = b.Commit(ctx)
	}
	var code string
	var pgErr *pgconn.PgError
	if errors.As(err, &pgErr) {
		code = pgErr.Code
	}
	var points int
	pool.QueryRow(ctx, "SELECT points FROM account").Scan(&points)
	fmt.Printf("%-15s points=%d error code=%q\n", level, points, code)
}

func main() {
	ctx := context.Background()
	pool, err := pgxpool.New(ctx, dsn)
	if err != nil {
		log.Fatal(err)
	}
	defer pool.Close()
	for _, level := range []pgx.TxIsoLevel{pgx.ReadCommitted, pgx.RepeatableRead, pgx.Serializable} {
		run(ctx, pool, level)
	}
}
```

```text
read committed  points=105 error code=""
repeatable read points=110 error code="40001"
serializable    points=110 error code="40001"
```

- `read committed` (the default): both committed, the addition of 10 is lost — 105 instead of 115.
- `repeatable read` and `serializable`: the second got error `40001`, the value stayed 110.

Without raising isolation, changing by an expression (`points = points + 5`) or `SELECT ... FOR UPDATE`, which locks the row until the end of the transaction, help.

## Retrying on a conflict

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"log"
	"sync"
	"sync/atomic"

	"github.com/jackc/pgx/v5"
	"github.com/jackc/pgx/v5/pgconn"
	"github.com/jackc/pgx/v5/pgxpool"
)

const dsn = "postgres://postgres:postgres@127.0.0.1:55432/postgres"

func retryable(err error) bool {
	var pgErr *pgconn.PgError
	return errors.As(err, &pgErr) && (pgErr.Code == "40001" || pgErr.Code == "40P01")
}

// inTx repeats the whole function: it must have no effects outside the transaction.
func inTx(ctx context.Context, pool *pgxpool.Pool, retries *atomic.Int64, fn func(pgx.Tx) error) error {
	var err error
	for attempt := 0; attempt < 20; attempt++ {
		err = pgx.BeginTxFunc(ctx, pool, pgx.TxOptions{IsoLevel: pgx.Serializable}, fn)
		if !retryable(err) {
			return err
		}
		retries.Add(1)
	}
	return err
}

func main() {
	ctx := context.Background()
	pool, err := pgxpool.New(ctx, dsn)
	if err != nil {
		log.Fatal(err)
	}
	defer pool.Close()
	pool.Exec(ctx, "DROP TABLE IF EXISTS counter; CREATE TABLE counter (n int); INSERT INTO counter VALUES (0)")

	var wg sync.WaitGroup
	var retries atomic.Int64
	for range 8 {
		wg.Go(func() {
			err := inTx(ctx, pool, &retries, func(tx pgx.Tx) error {
				var n int
				if err := tx.QueryRow(ctx, "SELECT n FROM counter").Scan(&n); err != nil {
					return err
				}
				_, err := tx.Exec(ctx, "UPDATE counter SET n = $1", n+1)
				return err
			})
			if err != nil {
				log.Fatal(err)
			}
		})
	}
	wg.Wait()

	var n int
	pool.QueryRow(ctx, "SELECT n FROM counter").Scan(&n)
	fmt.Println("n:", n, "had retries:", retries.Load() > 0)
}
```

```text
n: 8 had retries: true
```

- The **whole** transaction is repeated: the read values are stale.
- Codes `40001` (serialization) and `40P01` (deadlock) are safe to retry.
- The function must change nothing outside the database: it runs several times.
- The number of attempts is limited; a loaded system adds a pause with random jitter.

## Related materials

- [Pool and context](../03-pool-and-context/overview.en.md)
- [sqlc](../05-sqlc/overview.en.md)
- [Transactions and isolation](../../../sql/modules/12-transactions-and-isolation/overview.en.md)

## Sources

- [Transaction isolation](https://www.postgresql.org/docs/17/transaction-iso.html)
- [Serialization failure handling](https://www.postgresql.org/docs/17/mvcc-serialization-failure-handling.html)
- [Explicit locking](https://www.postgresql.org/docs/17/explicit-locking.html)
