---
title: "04 · Transactions: expert"
lang: en
track: go-databases
kind: module
doc: expert
slug: 04-transactions
part: 1
tags: [golang, transactions, isolation, serializable, retry]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 04 · Transactions: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## Savepoints

`Begin` on a pgx transaction creates a savepoint — a nested rollback.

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

func main() {
	ctx := context.Background()
	pool, err := pgxpool.New(ctx, dsn)
	if err != nil {
		log.Fatal(err)
	}
	defer pool.Close()
	pool.Exec(ctx, "DROP TABLE IF EXISTS item; CREATE TABLE item (name text PRIMARY KEY)")

	err = pgx.BeginFunc(ctx, pool, func(tx pgx.Tx) error {
		for _, name := range []string{"sencha", "assam", "sencha", "puer"} {
			// Begin on a transaction creates a savepoint
			err := pgx.BeginFunc(ctx, tx, func(sp pgx.Tx) error {
				_, err := sp.Exec(ctx, "INSERT INTO item VALUES ($1)", name)
				return err
			})
			if err != nil {
				fmt.Println("skipped", name)
			}
		}
		return nil
	})
	rows, _ := pool.Query(ctx, "SELECT name FROM item ORDER BY name")
	names, _ := pgx.CollectRows(rows, pgx.RowTo[string])
	fmt.Println(names, err)
}
```

```text
skipped sencha
[assam puer sencha] <nil>
```

The duplicate error cancelled only its own insert.

## `database/sql`

```go
package main

import (
	"context"
	"database/sql"
	"fmt"
	"log"

	_ "github.com/jackc/pgx/v5/stdlib"
)

const dsn = "postgres://postgres:postgres@127.0.0.1:55432/postgres"

// DBTX is satisfied by both *sql.DB and *sql.Tx.
type DBTX interface {
	ExecContext(context.Context, string, ...any) (sql.Result, error)
}

func addNote(ctx context.Context, db DBTX, text string) error {
	_, err := db.ExecContext(ctx, "INSERT INTO memo VALUES ($1)", text)
	return err
}

func main() {
	ctx := context.Background()
	db, err := sql.Open("pgx", dsn)
	if err != nil {
		log.Fatal(err)
	}
	defer db.Close()
	db.ExecContext(ctx, "DROP TABLE IF EXISTS memo; CREATE TABLE memo (text text)")

	tx, err := db.BeginTx(ctx, &sql.TxOptions{Isolation: sql.LevelSerializable})
	if err != nil {
		log.Fatal(err)
	}
	if err := addNote(ctx, tx, "in transaction"); err != nil {
		log.Fatal(err)
	}
	if err := tx.Rollback(); err != nil {
		log.Fatal(err)
	}
	if err := addNote(ctx, db, "without transaction"); err != nil {
		log.Fatal(err)
	}

	var text string
	db.QueryRowContext(ctx, "SELECT text FROM memo").Scan(&text)
	fmt.Println(text)
	fmt.Println(tx.Commit())
}
```

```text
without transaction
sql: transaction has already been committed or rolled back
```

- An interface with the common methods of `*sql.DB` and `*sql.Tx` lets one write functions working both inside and outside a transaction.
- The context passed to `BeginTx` rolls the transaction back when cancelled.
- Operations on a finished transaction give `sql.ErrTxDone`.

## Gotchas

- A `Commit` error on a broken connection does not tell whether the changes applied: an idempotency key with a unique constraint is needed.
- A deadlock appears when transactions take rows in different orders; update in one order (by key, for example).
- `pgx.Tx` is not safe for concurrent use from goroutines.
- Unclosed `Rows` inside a transaction give a `conn busy` error on the next query.
- A long open transaction hinders vacuum; `idle_in_transaction_session_timeout` helps.

## Interview questions

<details>
<summary>What does a transaction guarantee?</summary>


ACID: atomicity, consistency, isolation, durability.


</details>

<details>
<summary>Why `defer Rollback`?</summary>


A rollback on any exit path.


</details>

<details>
<summary>The default isolation level of PostgreSQL?</summary>


Read committed.


</details>

<details>
<summary>What is a lost update?</summary>


One write overwrites another computed from the same read.


</details>

<details>
<summary>How to prevent it?</summary>


Change by an expression, `FOR UPDATE`, higher isolation.


</details>

<details>
<summary>What does code 40001 mean?</summary>


A serialization conflict; the transaction is repeated.


</details>

<details>
<summary>What is a savepoint?</summary>


A point of partial rollback.


</details>

<details>
<summary>Why not call external APIs inside a transaction?</summary>


Long locks and a repeated call on retry.


</details>

<details>
<summary>What to do with an unknown `Commit` outcome?</summary>


Check by the idempotency key.


</details>

<details>
<summary>How to avoid deadlocks?</summary>


One order of accessing rows.


</details>

## Code review checklist

- No calls to the pool inside a transaction.
- There is `defer Rollback` or `BeginFunc`.
- The `Commit` error is handled.
- A retry repeats the whole function with no external effects.
- A transaction does not wait for the network or a user.

## Related materials

- [Pool and context](../03-pool-and-context/overview.en.md)
- [sqlc](../05-sqlc/overview.en.md)
- [Transactions and isolation](../../../sql/modules/12-transactions-and-isolation/overview.en.md)

## Sources

- [pgx.Tx](https://pkg.go.dev/github.com/jackc/pgx/v5#Tx)
- [database/sql: Tx](https://pkg.go.dev/database/sql#Tx)
- [idle_in_transaction_session_timeout](https://www.postgresql.org/docs/17/runtime-config-client.html)
