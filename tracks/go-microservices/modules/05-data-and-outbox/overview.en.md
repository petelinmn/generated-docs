---
title: "05 · Data and the outbox"
lang: en
track: go-microservices
kind: module
doc: overview
slug: 05-data-and-outbox
part: 2
levels: [1, 2, 3, 4]
tags: [go, microservices, outbox-pattern, idempotency, postgresql]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 05 · Data and the outbox

🌐 [Русский](overview.ru.md) · **English**

> Saving an order and telling about it are two deeds in two systems. The outbox turns them into one: the letter is put into the same database as the order.

## In brief

The module is about how a service owns its data, reliably tells about changes and does not do the same thing twice.

## Key ideas

- Every service has its own database; it does not read a foreign one.
- The order and the event are written in one transaction.
- Separate work, the sender, moves events to the broker.
- The receiver remembers the numbers of handled events.
- Together this gives "the result exactly once", though messages repeat.

## Minimal example

A database is needed: `docker run --name learn-pg -e POSTGRES_PASSWORD=postgres -e POSTGRES_DB=shop -p 127.0.0.1:5432:5432 -d postgres:17-alpine`.

`main.go`:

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

var ErrDifferentRequest = errors.New("the key was used for another request")

// Pay returns the saved answer if this key was already seen.
func Pay(ctx context.Context, db *pgxpool.Pool, key string, amount int) (answer string, err error) {
	err = pgx.BeginFunc(ctx, db, func(tx pgx.Tx) error {
		tag, err := tx.Exec(ctx, `INSERT INTO requests (key, amount) VALUES ($1, $2) ON CONFLICT DO NOTHING`, key, amount)
		if err != nil {
			return err
		}
		if tag.RowsAffected() == 0 {
			var before int
			var saved string
			if err := tx.QueryRow(ctx, `SELECT amount, answer FROM requests WHERE key = $1`, key).Scan(&before, &saved); err != nil {
				return err
			}
			if before != amount {
				return ErrDifferentRequest
			}
			answer = saved
			return nil
		}
		answer = fmt.Sprintf("payment of %d accepted", amount)
		_, err = tx.Exec(ctx, `UPDATE requests SET answer = $2 WHERE key = $1`, key, answer)
		return err
	})
	return answer, err
}

func main() {
	ctx := context.Background()
	db, err := pgxpool.New(ctx, "postgres://postgres:postgres@127.0.0.1:5432/shop")
	if err != nil {
		log.Fatal(err)
	}
	defer db.Close()
	if _, err := db.Exec(ctx, `CREATE TABLE requests (key text PRIMARY KEY, amount int NOT NULL, answer text NOT NULL DEFAULT '')`); err != nil {
		log.Fatal(err)
	}
	fmt.Println(Pay(ctx, db, "a1", 900))
	fmt.Println(Pay(ctx, db, "a1", 900)) // the client did not get the answer and repeats
	answer, err := Pay(ctx, db, "a1", 500)
	fmt.Printf("%q %v\n", answer, err)
	var count int
	db.QueryRow(ctx, `SELECT count(*) FROM requests`).Scan(&count)
	fmt.Println("payments:", count)
}
```

```text
payment of 900 accepted <nil>
payment of 900 accepted <nil>
"" the key was used for another request
payments: 1
```

A payment with the same key returns the former answer and is not made again.

## When to use it and when not

| Situation | What to choose |
|---|---|
| an event must not be lost | the outbox |
| an event may be lost (a page view) | publishing directly |
| a neighbour is called at once and the answer is needed | [gRPC](../02-grpc/overview.en.md) and an idempotency key |
| several services must do something or not do it | a saga |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | double writing, the outbox, handling once |
| [2. Advanced](advanced.en.md) | several senders, an idempotency key |
| [3. Expert](expert.en.md) | CDC, order, notifications, cleaning, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-microservices 05-data-and-outbox level 5` |
| 6. Tests | not created yet — `/learn go-microservices 05-data-and-outbox level 6` |

## Related materials

- [Message brokers](../04-messaging/overview.en.md)
- [Sagas](../06-sagas/overview.en.md)
- [Data management in microservices](../../../microservices/modules/04-data-management/overview.en.md)
- [Transactions in Go](../../../go-databases/modules/04-transactions/overview.en.md)
