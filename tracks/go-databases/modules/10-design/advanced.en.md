---
title: "10 · The data access layer: advanced"
lang: en
track: go-databases
kind: module
doc: advanced
slug: 10-design
part: 3
tags: [go, repository-pattern, transactions, outbox, clean-architecture]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 10 · The data access layer: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## A message that is not lost

After an order the warehouse has to be notified. If it is sent before `COMMIT`, the order may be undone while the warehouse is already packing. If after `COMMIT`, the program may crash between the two steps. A **transactional outbox** saves the message in the same transaction, and a separate task sends it:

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

func place(ctx context.Context, pool *pgxpool.Pool, customer string, broken bool) error {
	return pgx.BeginFunc(ctx, pool, func(tx pgx.Tx) error {
		var id int64
		if err := tx.QueryRow(ctx, "INSERT INTO purchase (customer) VALUES ($1) RETURNING id", customer).Scan(&id); err != nil {
			return err
		}
		_, err := tx.Exec(ctx, "INSERT INTO outbox (topic, body) VALUES ('order.placed', jsonb_build_object('id', $1::bigint, 'customer', $2::text))",
			id, customer)
		if err != nil {
			return err
		}
		if broken {
			return errors.New("payment refused") // neither the order nor the message remains
		}
		return nil
	})
}

// relay sends messages in order and marks them; several copies do not take the same row.
func relay(ctx context.Context, pool *pgxpool.Pool, send func(topic, body string) error) (sent int, err error) {
	err = pgx.BeginFunc(ctx, pool, func(tx pgx.Tx) error {
		rows, _ := tx.Query(ctx, `
			SELECT id, topic, body::text FROM outbox WHERE sent_at IS NULL
			ORDER BY id LIMIT 100 FOR UPDATE SKIP LOCKED`)
		type message struct {
			ID          int64
			Topic, Body string
		}
		messages, err := pgx.CollectRows(rows, pgx.RowToStructByPos[message])
		if err != nil {
			return err
		}
		for _, m := range messages {
			if err := send(m.Topic, m.Body); err != nil {
				return err
			}
			if _, err := tx.Exec(ctx, "UPDATE outbox SET sent_at = now() WHERE id = $1", m.ID); err != nil {
				return err
			}
			sent++
		}
		return nil
	})
	return sent, err
}

func main() {
	ctx := context.Background()
	pool, err := pgxpool.New(ctx, "postgres://postgres:postgres@127.0.0.1:55432/postgres")
	if err != nil {
		log.Fatal(err)
	}
	defer pool.Close()
	_, err = pool.Exec(ctx, `
		DROP TABLE IF EXISTS purchase, outbox;
		CREATE TABLE purchase (id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY, customer text NOT NULL);
		CREATE TABLE outbox (id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
			topic text NOT NULL, body jsonb NOT NULL, sent_at timestamptz)`)
	if err != nil {
		log.Fatal(err)
	}
	fmt.Println(place(ctx, pool, "anna", false))
	fmt.Println(place(ctx, pool, "boris", true))
	show := func(topic, body string) error { fmt.Println("sent", topic, body); return nil }
	fmt.Println(relay(ctx, pool, show))
	fmt.Println(relay(ctx, pool, show))
}
```

```text
<nil>
payment refused
sent order.placed {"id": 1, "customer": "anna"}
1 <nil>
0 <nil>
```

- The order of Boris is undone, and there is no message about it.
- `SKIP LOCKED` lets several copies take different rows.
- If the program crashes after sending but before marking, the message goes twice: "at least once" delivery. The receiver recognizes a repeat by the number.
- The transaction is open while sending goes on: take small portions and set a deadline.

## Reading not through a store

A page "orders with the customer's name and total" does not look like the object `Order`. Do not assemble it from three stores: write one query and a separate structure for reading. Rules are needed where data is changed.

## Filters

```go
query := "SELECT id, name, price FROM tea WHERE true"
args := pgx.NamedArgs{}
if f.MaxPrice > 0 {
	query += " AND price <= @max_price"
	args["max_price"] = f.MaxPrice
}
if f.Name != "" {
	query += " AND name ILIKE '%' || @name || '%'"
	args["name"] = f.Name
}
```

Values go only as parameters. The name of a column for sorting cannot be passed as a parameter: choose it from an allowed list.

## Related materials

- [Transactions](../04-transactions/overview.en.md)
- [sqlc](../05-sqlc/overview.en.md)
- [Repositories in Rust](../../../rust-databases/modules/07-repositories/overview.en.md)
- [Software design](../../../software-design/overview.en.md)

## Sources

- [Transactional outbox](https://microservices.io/patterns/data/transactional-outbox.html)
- [PostgreSQL: SKIP LOCKED](https://www.postgresql.org/docs/17/sql-select.html#SQL-FOR-UPDATE-SHARE)
