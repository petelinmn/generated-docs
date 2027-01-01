---
title: "05 · Data and the outbox: basics"
lang: en
track: go-microservices
kind: module
doc: basics
slug: 05-data-and-outbox
part: 2
tags: [go, microservices, outbox-pattern, idempotency, postgresql]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 05 · Data and the outbox: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [message brokers](../04-messaging/overview.en.md), [pgx](../../../go-databases/modules/02-pgx/overview.en.md), [transactions in Go](../../../go-databases/modules/04-transactions/overview.en.md) · **Time:** ~60 min

## What this module is about

The order service saved an order and fell before sending the event: the warehouse learned nothing, the customer waits. If the order is reversed, the event went out, and the order is not saved: the warehouse set tea aside for nobody. By the end of the module the reader can:

- write an order and an event in one transaction;
- send the accumulated events;
- handle an event once, however many times it comes.

## Model: outgoing mail in an office

A secretary enters a deal into the book and at once puts a letter into the tray "Outgoing" on the same desk. It is one movement: either everything is done or nothing. A courier comes by their own timetable, takes the letters and marks the sent ones. If the courier is ill, the letters lie there but do not disappear.

```mermaid
flowchart LR
  subgraph DB1["orders database"]
    O["orders"]
    X["outbox"]
  end
  A["CreateOrder"] -->|one transaction| O
  A --> X
  X --> R["sender"] --> B[("broker")]
  B --> H["warehouse"]
  subgraph DB2["stock database"]
    P["processed"]
    S["stock"]
  end
  H -->|one transaction| P
  H --> S
```

**Why not one transaction for both systems?** A database and a broker cannot commit together, and the two-phase commit protocol stops both when one is silent.

## Preparation

The database is started with the command from the [overview](overview.en.md). The packages:

```text
go mod init shop
go get github.com/jackc/pgx/v5 github.com/jackc/pgx/v5/pgxpool
```

In the lesson both sides live in one database so that everything runs as one program. In life `processed` and `stock` are in the warehouse's database.

`schema.sql`:

```sql
CREATE TABLE orders (
    id   bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    sku  text   NOT NULL,
    count int   NOT NULL CHECK (count > 0)
);
CREATE TABLE outbox (
    id      bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    subject text  NOT NULL,
    body    jsonb NOT NULL,
    sent_at timestamptz
);
CREATE INDEX outbox_waiting ON outbox (id) WHERE sent_at IS NULL;
CREATE TABLE processed (
    consumer text NOT NULL,
    event_id bigint NOT NULL,
    PRIMARY KEY (consumer, event_id)
);
CREATE TABLE stock (sku text PRIMARY KEY, left_count int NOT NULL);
```

## The order and the letter together

`orders.go`:

```go
package main

import (
	"context"

	"github.com/jackc/pgx/v5"
	"github.com/jackc/pgx/v5/pgxpool"
)

type OrderCreated struct {
	ID    int64  `json:"id"`
	SKU   string `json:"sku"`
	Count int    `json:"count"`
}

func CreateOrder(ctx context.Context, db *pgxpool.Pool, sku string, count int) (int64, error) {
	event := OrderCreated{SKU: sku, Count: count}
	err := pgx.BeginFunc(ctx, db, func(tx pgx.Tx) error {
		err := tx.QueryRow(ctx, `INSERT INTO orders (sku, count) VALUES ($1, $2) RETURNING id`, sku, count).Scan(&event.ID)
		if err != nil {
			return err
		}
		_, err = tx.Exec(ctx, `INSERT INTO outbox (subject, body) VALUES ('orders.created', $1)`, event)
		return err
	})
	return event.ID, err
}
```

`pgx.BeginFunc` commits the transaction if the function returned `nil` and rolls it back on an error. If an order has appeared, there is a letter too.

## The sender

`relay.go`:

```go
package main

import (
	"context"
	"fmt"

	"github.com/jackc/pgx/v5"
	"github.com/jackc/pgx/v5/pgxpool"
)

type Message struct {
	ID      int64
	Subject string
	Body    []byte
}

type Publish func(ctx context.Context, m Message) error

// RelayOnce sends one portion of waiting messages and reports how many were sent.
func RelayOnce(ctx context.Context, db *pgxpool.Pool, publish Publish, limit int) (int, error) {
	sent := 0
	err := pgx.BeginFunc(ctx, db, func(tx pgx.Tx) error {
		rows, err := tx.Query(ctx, `SELECT id, subject, body FROM outbox WHERE sent_at IS NULL
			ORDER BY id LIMIT $1 FOR UPDATE SKIP LOCKED`, limit)
		if err != nil {
			return err
		}
		messages, err := pgx.CollectRows(rows, pgx.RowToStructByPos[Message])
		if err != nil {
			return err
		}
		for _, m := range messages {
			if err := publish(ctx, m); err != nil {
				return fmt.Errorf("message %d: %w", m.ID, err)
			}
			if _, err := tx.Exec(ctx, `UPDATE outbox SET sent_at = now() WHERE id = $1`, m.ID); err != nil {
				return err
			}
		}
		sent = len(messages)
		return nil
	})
	return sent, err
}
```

- It takes unsent ones in order, publishes, marks.
- `FOR UPDATE SKIP LOCKED`: a second copy of the service takes other rows.
- If publishing failed, the transaction is rolled back, and the row stays in the queue.

## The receiver

`inbox.go`:

```go
package main

import (
	"context"
	"encoding/json"

	"github.com/jackc/pgx/v5"
	"github.com/jackc/pgx/v5/pgxpool"
)

// HandleCreated takes the goods from the warehouse once, however many times the message comes.
func HandleCreated(ctx context.Context, db *pgxpool.Pool, m Message) (repeated bool, err error) {
	var event OrderCreated
	if err := json.Unmarshal(m.Body, &event); err != nil {
		return false, err
	}
	err = pgx.BeginFunc(ctx, db, func(tx pgx.Tx) error {
		tag, err := tx.Exec(ctx, `INSERT INTO processed (consumer, event_id) VALUES ('stock', $1)
			ON CONFLICT DO NOTHING`, m.ID)
		if err != nil {
			return err
		}
		if tag.RowsAffected() == 0 {
			repeated = true
			return nil
		}
		_, err = tx.Exec(ctx, `UPDATE stock SET left_count = left_count - $1 WHERE sku = $2`, event.Count, event.SKU)
		return err
	})
	return repeated, err
}
```

The number of the event and decreasing the stock are one transaction. A repeat runs into a taken key and does nothing. This table is an **inbox**.

## Everything together

`main.go`:

```go
package main

import (
	"context"
	_ "embed"
	"errors"
	"fmt"
	"log"

	"github.com/jackc/pgx/v5/pgxpool"
)

//go:embed schema.sql
var schema string

func main() {
	ctx := context.Background()
	db, err := pgxpool.New(ctx, "postgres://postgres:postgres@127.0.0.1:5432/shop")
	if err != nil {
		log.Fatal(err)
	}
	defer db.Close()
	if _, err := db.Exec(ctx, schema+`INSERT INTO stock VALUES ('sencha', 10);`); err != nil {
		log.Fatal(err)
	}

	fmt.Println(CreateOrder(ctx, db, "sencha", 2))
	_, err = CreateOrder(ctx, db, "sencha", 0)
	fmt.Println("refused:", err != nil)

	attempt := 0
	publish := func(ctx context.Context, m Message) error { // stands for the broker
		attempt++
		if attempt == 1 {
			return errors.New("the broker is unavailable")
		}
		repeated, err := HandleCreated(ctx, db, m)
		fmt.Printf("delivered %s %s, repeated: %t\n", m.Subject, m.Body, repeated)
		if attempt == 2 {
			return errors.New("the answer of the broker was lost")
		}
		return err
	}
	for range 4 {
		sent, err := RelayOnce(ctx, db, publish, 10)
		fmt.Println("sent", sent, "error:", err)
	}
	var left int
	db.QueryRow(ctx, `SELECT left_count FROM stock`).Scan(&left)
	fmt.Println("left:", left)
}
```

```text
1 <nil>
refused: true
sent 0 error: message 1: the broker is unavailable
delivered orders.created {"id": 1, "sku": "sencha", "count": 2}, repeated: false
sent 0 error: message 1: the answer of the broker was lost
delivered orders.created {"id": 1, "sku": "sencha", "count": 2}, repeated: true
sent 1 error: <nil>
sent 0 error: <nil>
left: 8
```

Line by line:

1. The order is created; an order for 0 packs is refused as a whole and has no letter.
2. The broker is unavailable, nothing is lost.
3. The message is delivered, but the answer of the broker is gone. The sender thinks that it failed.
4. It sends again; the receiver sees a repeat: `repeated: true`.
5. The stock is 8 and not 6: the tea was written off once.

## When to use

| Way | Loss | Repeat | Complexity |
|---|---|---|---|
| save, then publish | possible | no | small |
| publish, then save | an event about something that does not exist | — | small |
| **outbox** | no | yes | a table and a sender |
| reading the database log (CDC) | no | yes | a separate system |

**Does not fit:** if the events and the data are in one and the same storage or if a loss is harmless.

## Try it yourself

<details>
<summary>Move `INSERT INTO outbox` out of the transaction and throw an error between them.</summary>


The order stays without a letter, exactly the trouble the module began with.


</details>

<details>
<summary>Delete the line with `processed`.</summary>


The stock becomes 6: the repeat writes the tea off a second time.


</details>

## Beginner mistakes

- ❌ `Publish` inside a transaction → ✅ only a record in the outbox.
- ❌ Reading a neighbour's table → ✅ its API or events.
- ❌ Recognising a repeat in memory → ✅ in the same database transaction.
- ❌ Inventing an event number at every sending → ✅ once, when it is written.

## Summary

- One transaction for the data and the letter.
- The sender gives "at least once".
- The inbox turns it into one result.

**Next:** an order goes through three services, and the third refused, see [module 06](../06-sagas/overview.en.md).

## Related materials

- [Message brokers](../04-messaging/overview.en.md)
- [Sagas](../06-sagas/overview.en.md)
- [Data management in microservices](../../../microservices/modules/04-data-management/overview.en.md)
- [Transactions in Go](../../../go-databases/modules/04-transactions/overview.en.md)

## Sources

- [Transactional outbox](https://microservices.io/patterns/data/transactional-outbox.html)
- [PostgreSQL: SELECT … SKIP LOCKED](https://www.postgresql.org/docs/17/sql-select.html#SQL-FOR-UPDATE-SHARE)
- [pgx](https://pkg.go.dev/github.com/jackc/pgx/v5)
