---
title: "Exercises: 05 · Data and the outbox"
lang: en
track: go-microservices
kind: module
doc: exercises
slug: 05-data-and-outbox
part: 2
tags: [go, microservices, outbox-pattern, idempotency, postgresql]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Exercises: 05 · Data and the outbox

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. Cleaning the outbox

**Task:** delete what was sent more than a week ago without locking the table for long and without touching the unsent.

<details>
<summary>Hint</summary>


`DELETE … USING` with a portion from `WITH`.


</details>

<details>
<summary>Solution</summary>


`main.go`:

```go
package main

import (
	"context"
	"fmt"
	"log"

	"github.com/jackc/pgx/v5/pgxpool"
)

const cleanup = `
WITH old AS (
    SELECT id FROM outbox WHERE sent_at < now() - interval '7 days' ORDER BY id LIMIT $1 FOR UPDATE SKIP LOCKED
)
DELETE FROM outbox USING old WHERE outbox.id = old.id`

func main() {
	ctx := context.Background()
	db, err := pgxpool.New(ctx, "postgres://postgres:postgres@127.0.0.1:5432/shop")
	if err != nil {
		log.Fatal(err)
	}
	defer db.Close()
	if _, err := db.Exec(ctx, `CREATE TABLE outbox (id bigint PRIMARY KEY, sent_at timestamptz);
		INSERT INTO outbox SELECT n, now() - interval '8 days' FROM generate_series(1, 2500) AS n;
		INSERT INTO outbox VALUES (9001, now()), (9002, NULL)`); err != nil {
		log.Fatal(err)
	}
	for {
		tag, err := db.Exec(ctx, cleanup, 1000)
		if err != nil {
			log.Fatal(err)
		}
		fmt.Println("deleted", tag.RowsAffected())
		if tag.RowsAffected() < 1000 {
			break
		}
	}
	var left int
	db.QueryRow(ctx, `SELECT count(*) FROM outbox`).Scan(&left)
	fmt.Println("left", left)
}
```

```text
deleted 1000
deleted 1000
deleted 500
left 2
```

A row with `sent_at IS NULL` does not satisfy the condition: a comparison with `NULL` is not true.


</details>

## 2. Find the race

**Task:** what is wrong here?

```go
var seen bool
db.QueryRow(ctx, `SELECT EXISTS (SELECT 1 FROM processed WHERE event_id = $1)`, id).Scan(&seen)
if seen {
	return nil
}
if err := decreaseStock(ctx, db, event); err != nil {
	return err
}
_, err := db.Exec(ctx, `INSERT INTO processed (consumer, event_id) VALUES ('stock', $1)`, id)
return err
```

<details>
<summary>Hint</summary>


What if two instances got the message at the same time? What if one falls between the queries?


</details>

<details>
<summary>Solution</summary>

1. Two copies see `seen = false` at the same time and both write off.
2. A fall after the write-off but before the record: the repeat writes off again.
3. The error of `QueryRow` is ignored.

The fix is as in the [basic theory](basics.en.md): first `INSERT … ON CONFLICT DO NOTHING`, then the write-off, all in one transaction.

</details>

## 3. A payment at a foreign bank

**Task:** a handler of the event "order created" calls a bank and writes the result. How not to take the money twice?

<details>
<summary>Hint</summary>


The call to the bank does not fit into a transaction.


</details>

<details>
<summary>Solution</summary>

1. Write the intention: a row `payments(order_id, state='started')`, commit.
2. Call the bank with the key `order-1001`: the bank does not carry out a repeat with the same key.
3. Write the result and an event to the outbox in one transaction; acknowledge the message.

If one fell between 2 and 3, the repeat calls the bank with the same key and gets the former answer. If the bank does not support keys, the state of the payment is asked before repeating; if that is missing too, "stuck" `started` rows need a manual look.

</details>
