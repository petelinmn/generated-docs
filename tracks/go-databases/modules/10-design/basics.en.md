---
title: "10 · The data access layer: basics"
lang: en
track: go-databases
kind: module
doc: basics
slug: 10-design
part: 3
tags: [go, repository-pattern, transactions, outbox, clean-architecture]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 10 · The data access layer: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 04](../04-transactions/basics.en.md), [module 08](../08-testing/basics.en.md) · **Time:** ~1 h

## What this module is about

An order handler has grown to two hundred lines: parsing JSON, SQL, a discount, SQL again, a letter. To check the discount a database is needed. To change a query you have to read the rules. By the end of the module the reader can:

- separate rules from storage;
- carry one transaction through several steps;
- not let driver errors out.

## Model: a cook and a storekeeper

A cook says "give me sugar", "write down the expense". They do not care on which shelf the sugar is. A storekeeper knows the shelves but not the recipes. The agreement between them is a short list of requests: this is an **interface**. The cook makes it up: they know what they need. The storekeeper behind such a list is called a **repository** (a store). An "all or nothing" job is a **transaction**: if the cake failed, the expense is crossed out.

```mermaid
flowchart LR
  H[HTTP handler] --> S[orders.Service: rules]
  S -->|orders.Store| P[orderspg: SQL]
  S -.->|orders.Store| M[memory: tests]
  P --> D[(PostgreSQL)]
```

The arrows of import: `orderspg` knows `orders`, and `orders` does not know about PostgreSQL.

## Rules

The file `orders/orders.go`:

```go
// Package orders knows the rules of the stall and nothing about SQL.
package orders

import (
	"context"
	"errors"
	"fmt"
)

var (
	ErrNoTea   = errors.New("no such tea")
	ErrSoldOut = errors.New("not enough stock")
)

type Tea struct {
	ID    int64
	Name  string
	Price int
	Stock int
}

// Store lists only what this package needs.
type Store interface {
	Tea(ctx context.Context, id int64) (Tea, error)
	TakeStock(ctx context.Context, id int64, quantity int) error
	SaveOrder(ctx context.Context, teaID int64, quantity, total int) (int64, error)
}

// Transactor runs fn so that everything done through its Store is saved together or not at all.
type Transactor interface {
	InTx(ctx context.Context, fn func(Store) error) error
}

type Service struct{ tx Transactor }

func NewService(tx Transactor) *Service { return &Service{tx} }

func (s *Service) Place(ctx context.Context, teaID int64, quantity int) (order int64, err error) {
	if quantity < 1 {
		return 0, fmt.Errorf("quantity %d: must be positive", quantity)
	}
	err = s.tx.InTx(ctx, func(store Store) error {
		tea, err := store.Tea(ctx, teaID)
		if err != nil {
			return err
		}
		if err := store.TakeStock(ctx, teaID, quantity); err != nil {
			return err
		}
		total := tea.Price * quantity
		if quantity >= 10 {
			total = total * 90 / 100 // the rule lives here, not in SQL
		}
		order, err = store.SaveOrder(ctx, teaID, quantity, total)
		return err
	})
	return order, err
}
```

Walkthrough:

- `Store` has three methods: exactly what `Place` needs. Another package needs others and declares its own interface.
- `InTx` receives a function and gives it a `Store` that works inside a transaction. If it returns an error, everything is undone.
- The discount is written in Go next to the other rules.

## Storage

The file `orderspg/pg.go`:

```go
// Package orderspg keeps orders in PostgreSQL.
package orderspg

import (
	"context"
	"errors"
	"fmt"

	"github.com/jackc/pgx/v5"
	"github.com/jackc/pgx/v5/pgconn"
	"github.com/jackc/pgx/v5/pgxpool"

	"demo/orders"
)

type querier interface {
	Exec(ctx context.Context, sql string, args ...any) (pgconn.CommandTag, error)
	QueryRow(ctx context.Context, sql string, args ...any) pgx.Row
}

type store struct{ db querier }

func (s store) Tea(ctx context.Context, id int64) (tea orders.Tea, err error) {
	err = s.db.QueryRow(ctx, "SELECT id, name, price, stock FROM tea WHERE id = $1", id).
		Scan(&tea.ID, &tea.Name, &tea.Price, &tea.Stock)
	if errors.Is(err, pgx.ErrNoRows) {
		return tea, orders.ErrNoTea // pgx does not leave this package
	}
	if err != nil {
		return tea, fmt.Errorf("read tea %d: %w", id, err)
	}
	return tea, nil
}

func (s store) TakeStock(ctx context.Context, id int64, quantity int) error {
	tag, err := s.db.Exec(ctx, "UPDATE tea SET stock = stock - $2 WHERE id = $1 AND stock >= $2", id, quantity)
	if err != nil {
		return fmt.Errorf("take stock of tea %d: %w", id, err)
	}
	if tag.RowsAffected() == 0 {
		return orders.ErrSoldOut
	}
	return nil
}

func (s store) SaveOrder(ctx context.Context, teaID int64, quantity, total int) (id int64, err error) {
	err = s.db.QueryRow(ctx, "INSERT INTO tea_order (tea_id, quantity, total) VALUES ($1, $2, $3) RETURNING id",
		teaID, quantity, total).Scan(&id)
	if err != nil {
		return 0, fmt.Errorf("save order: %w", err)
	}
	return id, nil
}

type DB struct{ pool *pgxpool.Pool }

func New(pool *pgxpool.Pool) *DB { return &DB{pool} }

func (d *DB) InTx(ctx context.Context, fn func(orders.Store) error) error {
	return pgx.BeginFunc(ctx, d.pool, func(tx pgx.Tx) error { return fn(store{tx}) })
}
```

Walkthrough:

- `querier` suits both a transaction and a pool: the same methods are fit for reading without a transaction.
- `pgx.ErrNoRows` turns into `orders.ErrNoTea`. If the driver changes, the rules do not notice.
- Other errors are wrapped with an explanation: the log shows which step failed.
- The stock check is inside `UPDATE`: two customers do not take the last pack.

## Assembly

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"log"

	"github.com/jackc/pgx/v5/pgxpool"

	"demo/orders"
	"demo/orderspg"
)

func main() {
	ctx := context.Background()
	pool, err := pgxpool.New(ctx, "postgres://postgres:postgres@127.0.0.1:55432/postgres")
	if err != nil {
		log.Fatal(err)
	}
	defer pool.Close()
	_, err = pool.Exec(ctx, `
		DROP TABLE IF EXISTS tea_order, tea;
		CREATE TABLE tea (id bigint PRIMARY KEY, name text NOT NULL, price int NOT NULL, stock int NOT NULL);
		CREATE TABLE tea_order (id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
			tea_id bigint NOT NULL REFERENCES tea, quantity int NOT NULL, total int NOT NULL);
		INSERT INTO tea VALUES (7, 'Sencha', 450, 12)`)
	if err != nil {
		log.Fatal(err)
	}

	service := orders.NewService(orderspg.New(pool))
	for _, request := range []struct {
		tea      int64
		quantity int
	}{{7, 10}, {7, 5}, {8, 1}} {
		id, err := service.Place(ctx, request.tea, request.quantity)
		switch {
		case errors.Is(err, orders.ErrSoldOut), errors.Is(err, orders.ErrNoTea):
			fmt.Println("refused:", err)
		case err != nil:
			log.Fatal(err)
		default:
			var total int
			pool.QueryRow(ctx, "SELECT total FROM tea_order WHERE id = $1", id).Scan(&total)
			fmt.Println("order", id, "total", total)
		}
	}
}
```

```text
order 1 total 4050
refused: not enough stock
refused: no such tea
```

The order for 10 packs got a discount. There was not enough stock for the second five, and no order was created. The calling code tells refusals apart with `errors.Is` without knowing PostgreSQL codes.

## Checking rules without a database

The file `orders/orders_test.go`:

```go
package orders

import (
	"context"
	"errors"
	"testing"
)

type memory struct {
	teas   map[int64]Tea
	totals []int
}

func (m *memory) InTx(_ context.Context, fn func(Store) error) error { return fn(m) }

func (m *memory) Tea(_ context.Context, id int64) (Tea, error) {
	tea, found := m.teas[id]
	if !found {
		return Tea{}, ErrNoTea
	}
	return tea, nil
}

func (m *memory) TakeStock(_ context.Context, id int64, quantity int) error {
	tea := m.teas[id]
	if tea.Stock < quantity {
		return ErrSoldOut
	}
	tea.Stock -= quantity
	m.teas[id] = tea
	return nil
}

func (m *memory) SaveOrder(_ context.Context, _ int64, _, total int) (int64, error) {
	m.totals = append(m.totals, total)
	return int64(len(m.totals)), nil
}

func TestDiscountFromTenPacks(t *testing.T) {
	for quantity, want := range map[int]int{9: 4050, 10: 4050, 20: 8100} {
		db := &memory{teas: map[int64]Tea{7: {ID: 7, Price: 450, Stock: 100}}}
		if _, err := NewService(db).Place(t.Context(), 7, quantity); err != nil {
			t.Fatal(err)
		}
		if db.totals[0] != want {
			t.Errorf("%d packs cost %d, want %d", quantity, db.totals[0], want)
		}
	}
}

func TestSoldOut(t *testing.T) {
	db := &memory{teas: map[int64]Tea{7: {ID: 7, Price: 450, Stock: 1}}}
	if _, err := NewService(db).Place(t.Context(), 7, 2); !errors.Is(err, ErrSoldOut) {
		t.Errorf("err = %v", err)
	}
	if len(db.totals) != 0 {
		t.Error("the order was saved")
	}
}
```

```text
--- PASS: TestDiscountFromTenPacks (0.00s)
--- PASS: TestSoldOut (0.00s)
PASS
ok  	demo/orders	(cached)
```

The discount is checked in microseconds. The fake does not undo changes on an error, so a rollback is checked on a real database: [module 08](../08-testing/basics.en.md).

## When to use

| Criterion | SQL in a handler | A store and a service | ORM models everywhere |
|---|---|---|---|
| code | the least | more | little |
| checking a rule | needs a database | a fake | needs a database |
| changing a query | search the handlers | one package | search the models |
| suits | small programs | rules and transactions | simple tables |

## Try it yourself

<details>
<summary>Return an error from `Place` after `SaveOrder`.</summary>


The order disappears, the stock returns: the transaction covers the whole operation.


</details>

<details>
<summary>Inside `InTx` call a method of a store created with the pool and not the passed `store`.</summary>


The query goes over another connection, outside the transaction: it does not see its changes and is not undone. That is why the function receives `Store` as a parameter.


</details>

## Beginner mistakes

- ❌ An interface of 30 methods next to the implementation → ✅ a small one, at the consumer.
- ❌ `Begin` and `Commit` in every store method → ✅ the border is in the operation.
- ❌ `pgx.Tx` in the signature of a service → ✅ `Store` inside `InTx`.
- ❌ Layers "for the future" for three queries → ✅ functions.

## Summary

- The dependency points from storage to rules.
- A transaction belongs to an operation.
- Errors are translated at the border of a package.

**Next:** one and the same tea is read a thousand times a minute. How not to ask the database every time: [module 11](../11-redis-and-caching/overview.en.md).

## Related materials

- [Transactions](../04-transactions/overview.en.md)
- [sqlc](../05-sqlc/overview.en.md)
- [Repositories in Rust](../../../rust-databases/modules/07-repositories/overview.en.md)
- [Software design](../../../software-design/overview.en.md)

## Sources

- [Go Code Review Comments: Interfaces](https://go.dev/wiki/CodeReviewComments#interfaces)
- [pgx: BeginFunc](https://pkg.go.dev/github.com/jackc/pgx/v5#BeginFunc)
