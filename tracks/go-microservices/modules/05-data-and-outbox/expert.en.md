---
title: "05 · Data and the outbox: expert"
lang: en
track: go-microservices
kind: module
doc: expert
slug: 05-data-and-outbox
part: 2
tags: [go, microservices, outbox-pattern, idempotency, postgresql]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 05 · Data and the outbox: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~45 min

## Not polling in vain

The sender asks the database once a second: a delay of up to a second and thousands of empty queries. PostgreSQL can call by itself:

`main.go`:

```go
package main

import (
	"context"
	"fmt"
	"log"
	"time"

	"github.com/jackc/pgx/v5/pgxpool"
)

func main() {
	ctx, cancel := context.WithTimeout(context.Background(), 10*time.Second)
	defer cancel()
	db, err := pgxpool.New(ctx, "postgres://postgres:postgres@127.0.0.1:5432/shop")
	if err != nil {
		log.Fatal(err)
	}
	defer db.Close()
	listener, err := db.Acquire(ctx) // a connection of its own
	if err != nil {
		log.Fatal(err)
	}
	defer listener.Release()
	if _, err := listener.Exec(ctx, `LISTEN outbox`); err != nil {
		log.Fatal(err)
	}

	go func() {
		time.Sleep(100 * time.Millisecond)
		db.Exec(ctx, `SELECT pg_notify('outbox', '')`) // in the transaction that adds a row
	}()

	wait := func(limit time.Duration) string {
		waitCtx, cancel := context.WithTimeout(ctx, limit)
		defer cancel()
		if _, err := listener.Conn().WaitForNotification(waitCtx); err != nil {
			return "nobody called, checking by the clock"
		}
		return "called: there is a new row"
	}
	fmt.Println(wait(2 * time.Second))
	fmt.Println(wait(300 * time.Millisecond))
}
```

```text
called: there is a new row
nobody called, checking by the clock
```

`NOTIFY` is not stored: if there was no listener, the call is gone. So polling stays but is rare, as in the second line. `LISTEN` needs a connection of its own and does not work through PgBouncer in transaction mode.

## CDC instead of a sender

Debezium reads the database log (WAL) and sends outbox rows to Kafka itself. One does not write a sender, the delay is smaller, the order is that of the log. In return there are Kafka Connect and a replication slot: if Debezium stopped, the log piles up and fills the disk. It is justified when there are many services.

Reading **ordinary** tables through CDC is tempting, but then the inner schema becomes a contract. The outbox is a border: it has only what is promised.

## Order by number is deceptive

`IDENTITY` numbers are given out before the commit. The transaction with number 5 may end earlier than the one with number 4. The sender sees 5, sends it, and only then 4 appears. So:

- one must not remember "sent up to number N" and take bigger ones: the fourth is lost; every row is marked;
- the order within an order is kept because its events are written one after another, under the lock of the order's row.

## Cleaning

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

Deleting in portions does not hold locks for long. With big volumes the table is divided by days (partitioning), and an old day is dropped as a whole. The table `processed` is cleaned the same way, but not before the term when a repeat is still possible has passed: the storage term of the broker plus a reserve.

## Double writing to Redis and search

A cache and a search index are a second system too. "Wrote to the database, then to the index" will diverge one day. The same outbox: an event → a handler updates the index. A reconciliation once a day is useful too: it finds divergences that should not exist.

## Reference of guarantees

| Link | Loss | Repeat | Covered by |
|---|---|---|---|
| request → database | the answer is lost | the client repeats | an idempotency key |
| database → broker | no | yes | the outbox |
| broker → handler | no | yes | acknowledging after the work |
| handler → database | no | no | the inbox in the same transaction |
| handler → a foreign API | no | yes | a key at the foreign API |

## Gotchas

- **A letter by e-mail:** sending mail cannot be rolled back. A repeat sends a second letter: either one puts up with it or the mail service has a key.
- **`ON CONFLICT DO NOTHING`** waits for a foreign transaction if the key is taken: long work inside delays repeats.
- **`SKIP LOCKED` and a rollback:** the row is visible to everyone again; a poisonous message stops a portion. Count attempts and set it aside.
- **Publishing inside the sender's transaction** holds a connection while the broker thinks: a deadline is needed.
- **Clocks:** `created_at` does not replace an order.

## Interview questions

<details>
<summary>Which problem does the outbox solve?</summary>


Double writing: a database change and an event are committed together.


</details>

<details>
<summary>Why does the outbox give repeats?</summary>


The sender may fall after publishing but before the mark.


</details>

<details>
<summary>What is an inbox?</summary>


A table of handled numbers written in one transaction with the result.


</details>

<details>
<summary>Why not a two-phase commit?</summary>


The participants are blocked while one is silent; brokers usually do not support it.


</details>

<details>
<summary>How is CDC better than polling and how is it worse?</summary>


A smaller delay and load; a system and a replication slot are added.


</details>

<details>
<summary>How to keep the order with several senders?</summary>


Divide by key or have one working sender.


</details>

<details>
<summary>Who creates the idempotency key?</summary>


The client, once per intention.


</details>

<details>
<summary>Why must "the last sent number" not be remembered?</summary>


A smaller number may be committed later than a bigger one.


</details>

<details>
<summary>May a foreign database be read "only for a report"?</summary>


No: the schema becomes a contract. Events or a separate API.


</details>

<details>
<summary>When to clean `processed`?</summary>


When a repeat is no longer possible: the storage term of messages plus a reserve.


</details>

## Code review checklist

- There are no network calls in a transaction, except the outbox sender with a deadline.
- An event contains a constant number.
- A handler recognises a repeat in the same transaction.
- Portions are small, the index is partial.
- There is cleaning and an alert on the age of the unsent.
- The service does not read foreign tables.

## Related materials

- [Message brokers](../04-messaging/overview.en.md)
- [Sagas](../06-sagas/overview.en.md)
- [Data management in microservices](../../../microservices/modules/04-data-management/overview.en.md)
- [Transactions in Go](../../../go-databases/modules/04-transactions/overview.en.md)

## Sources

- [PostgreSQL: NOTIFY](https://www.postgresql.org/docs/17/sql-notify.html)
- [Debezium: outbox event router](https://debezium.io/documentation/reference/stable/transformations/outbox-event-router.html)
- [PostgreSQL: table partitioning](https://www.postgresql.org/docs/17/ddl-partitioning.html)
