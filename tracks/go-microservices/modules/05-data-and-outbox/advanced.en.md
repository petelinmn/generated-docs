---
title: "05 · Data and the outbox: advanced"
lang: en
track: go-microservices
kind: module
doc: advanced
slug: 05-data-and-outbox
part: 2
tags: [go, microservices, outbox-pattern, idempotency, postgresql]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 05 · Data and the outbox: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## Several senders

A service has three copies, and a sender works in each. Do they hinder each other?

`main.go`:

```go
package main

import (
	"context"
	"fmt"
	"log"
	"sync"
	"time"

	"github.com/jackc/pgx/v5"
	"github.com/jackc/pgx/v5/pgxpool"
)

func main() {
	ctx := context.Background()
	db, err := pgxpool.New(ctx, "postgres://postgres:postgres@127.0.0.1:5432/shop")
	if err != nil {
		log.Fatal(err)
	}
	defer db.Close()
	if _, err := db.Exec(ctx, `CREATE TABLE outbox (id bigint PRIMARY KEY, sent_by text);
		INSERT INTO outbox SELECT n FROM generate_series(1, 6) AS n`); err != nil {
		log.Fatal(err)
	}

	relay := func(name string) {
		err := pgx.BeginFunc(ctx, db, func(tx pgx.Tx) error {
			rows, err := tx.Query(ctx, `SELECT id FROM outbox WHERE sent_by IS NULL ORDER BY id LIMIT 3 FOR UPDATE SKIP LOCKED`)
			if err != nil {
				return err
			}
			ids, err := pgx.CollectRows(rows, pgx.RowTo[int64])
			if err != nil {
				return err
			}
			time.Sleep(200 * time.Millisecond) // sending
			_, err = tx.Exec(ctx, `UPDATE outbox SET sent_by = $1 WHERE id = ANY($2)`, name, ids)
			return err
		})
		if err != nil {
			log.Print(err)
		}
	}
	var wg sync.WaitGroup
	wg.Go(func() { relay("first") })
	wg.Go(func() { time.Sleep(50 * time.Millisecond); relay("second") })
	wg.Wait()

	rows, _ := db.Query(ctx, `SELECT sent_by || ': ' || string_agg(id::text, ' ' ORDER BY id) FROM outbox GROUP BY sent_by ORDER BY 1`)
	lines, err := pgx.CollectRows(rows, pgx.RowTo[string])
	fmt.Println(lines, err)
}
```

```text
[first: 1 2 3 second: 4 5 6] <nil>
```

The first took 1–3 and holds them; the second did not wait and took 4–6. But the **order** between the copies is gone: 4 may go earlier than 1. If the order matters, there are two ways:

- one working sender, a lock `pg_try_advisory_lock`;
- dividing by key: a copy takes the rows where `hash(order_id) % N` is its own.

## An idempotency key for requests

Not only an event repeats but an HTTP request too: a customer pressed "Pay" twice. `Pay` from the [overview](overview.en.md):

- The client creates the key **once** per intention and sends the same one on a repeat.
- Inserting the key and the payment are in one transaction. Of two simultaneous requests the second waits at the insert and sees the ready answer.
- The same key with another amount is a client's mistake and not a repeat.
- The answer is saved as a whole: a repeat gets the same as the first.

If the work is a call to a bank, it cannot be put into a transaction. Then the key is passed to the bank too.

## A neighbour's data

The order service needs names of goods, and they are in the catalogue.

| Way | Freshness | If the catalogue is down |
|---|---|---|
| ask at every order | full | orders stand |
| keep a copy and update it by events | seconds behind | they work |
| write into the order itself | the price at the moment of purchase | they work |

An order keeps the name and the price itself: they change tomorrow, and the receipt does not.

## A query over the data of several services

"A customer's orders with names and delivery status" cannot be got with one `JOIN`. For a screen the answers are gathered in a gateway. For a report there is a separate storage filled by events, [CQRS](../../../microservices/modules/04-data-management/overview.en.md).

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| a common database for all | not a single table can be changed | everyone has their own |
| a big portion in the sender | a long transaction, locks | 50–200 rows |
| no index on the unsent | a scan of the whole table | a partial index |
| the server creates the key | a repeat is not recognised | the client creates it |
| keys are stored for ever | the table grows | a term, usually a day or more |

## Related materials

- [Message brokers](../04-messaging/overview.en.md)
- [Sagas](../06-sagas/overview.en.md)
- [Data management in microservices](../../../microservices/modules/04-data-management/overview.en.md)
- [Transactions in Go](../../../go-databases/modules/04-transactions/overview.en.md)

## Sources

- [PostgreSQL: advisory locks](https://www.postgresql.org/docs/17/explicit-locking.html#ADVISORY-LOCKS)
- [Idempotent consumer](https://microservices.io/patterns/communication-style/idempotent-consumer.html)
- [Stripe: idempotent requests](https://docs.stripe.com/api/idempotent_requests)
