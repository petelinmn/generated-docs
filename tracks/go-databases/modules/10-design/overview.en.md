---
title: "10 · The data access layer"
lang: en
track: go-databases
kind: module
doc: overview
slug: 10-design
part: 3
levels: [1, 2, 3, 4]
tags: [go, repository-pattern, transactions, outbox, clean-architecture]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 10 · The data access layer

🌐 [Русский](overview.ru.md) · **English**

> The rule "a discount from ten packs" must not know the name of a table. And SQL must not know about discounts.

## In short

The module separates order rules from PostgreSQL: a small interface, a transaction through a function, translation of errors and messages that are not lost.

## Key ideas

- An interface is declared by the one who uses it, with only the needed methods.
- A transaction is the border of an operation and not of one query.
- `pgx.ErrNoRows` does not leave the storage package.
- Rules are checked with a fake, SQL with a real database.
- A message to another service is saved in the same transaction.

## Minimal example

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

The implementation and the run are in [the basics](basics.en.md).

## When to use it and when not

| Program | Structure |
|---|---|
| a utility, five queries | functions with a pool |
| simple reading and writing | [sqlc](../05-sqlc/overview.en.md) right in the handlers |
| rules, several tables in an operation | a store and a service |
| a complex domain | [DDD](../../../software-design/overview.en.md) |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | an interface, a store, the transaction of an operation |
| [2. Advanced](advanced.en.md) | an outbox, reading, filters |
| [3. Expert](expert.en.md) | ways to pass a transaction, long operations, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-databases 10-design level 5` |
| 6. Tests | not created yet — `/learn go-databases 10-design level 6` |

## Related materials

- [Transactions](../04-transactions/overview.en.md)
- [sqlc](../05-sqlc/overview.en.md)
- [Repositories in Rust](../../../rust-databases/modules/07-repositories/overview.en.md)
- [Software design](../../../software-design/overview.en.md)
