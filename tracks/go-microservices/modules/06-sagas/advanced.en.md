---
title: "06 · Sagas: advanced"
lang: en
track: go-microservices
kind: module
doc: advanced
slug: 06-sagas
part: 2
tags: [go, microservices, saga, distributed-transactions, compensation]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 06 · Sagas: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~50 min

## A saga that survives a fall

The orchestrator is a part of the order service: it knows all the steps and stores which is next. The database is as in [module 05](../05-data-and-outbox/overview.en.md).

`store.go`:

```go
package main

import (
	"context"

	"github.com/jackc/pgx/v5/pgxpool"
)

const schema = `CREATE TABLE sagas (
	order_id bigint PRIMARY KEY,
	state    text NOT NULL,          -- what has to be done next
	reason   text NOT NULL DEFAULT ''
)`

type Saga struct {
	OrderID int64
	State   string
	Reason  string
}

type Store struct{ db *pgxpool.Pool }

func (s Store) Start(ctx context.Context, orderID int64) error {
	_, err := s.db.Exec(ctx, `INSERT INTO sagas (order_id, state) VALUES ($1, 'reserve') ON CONFLICT DO NOTHING`, orderID)
	return err
}

func (s Store) Load(ctx context.Context, orderID int64) (Saga, error) {
	saga := Saga{OrderID: orderID}
	err := s.db.QueryRow(ctx, `SELECT state, reason FROM sagas WHERE order_id = $1`, orderID).Scan(&saga.State, &saga.Reason)
	return saga, err
}

func (s Store) Save(ctx context.Context, saga Saga) error {
	_, err := s.db.Exec(ctx, `UPDATE sagas SET state = $2, reason = $3 WHERE order_id = $1`, saga.OrderID, saga.State, saga.Reason)
	return err
}
```

`machine.go`:

```go
package main

import (
	"context"
	"errors"
	"fmt"
)

// ErrRefused: the answer is "no", repeating is useless. Any other error is temporary.
var ErrRefused = errors.New("refused")

type Services interface { // every call is idempotent: the key is the order number
	Reserve(ctx context.Context, orderID int64) error
	Release(ctx context.Context, orderID int64) error
	Charge(ctx context.Context, orderID int64) error
}

type transition struct {
	call     func(Services, context.Context, int64) error
	next     string
	onRefuse string
}

var transitions = map[string]transition{
	"reserve": {call: Services.Reserve, next: "charge", onRefuse: "cancelled"},
	"charge":  {call: Services.Charge, next: "completed", onRefuse: "release"},
	"release": {call: Services.Release, next: "cancelled"},
}

// Advance goes as far as it can. After a temporary error call it again later.
func Advance(ctx context.Context, store Store, services Services, orderID int64) error {
	saga, err := store.Load(ctx, orderID)
	if err != nil {
		return err
	}
	for {
		step, ok := transitions[saga.State]
		if !ok {
			return nil // completed or cancelled
		}
		err := step.call(services, ctx, orderID)
		switch {
		case err == nil:
			saga.State = step.next
		case errors.Is(err, ErrRefused) && step.onRefuse != "":
			saga.State, saga.Reason = step.onRefuse, err.Error()
		default:
			return fmt.Errorf("step %s: %w", saga.State, err)
		}
		if err := store.Save(ctx, saga); err != nil {
			return err
		}
	}
}
```

- The **table of transitions** reads like a diagram: what to call, where to go on success, where on a refusal.
- The state says what is **still to be** done. First the call, then the record. If one fell between them, the call is repeated, so all calls are idempotent, and the key is the order number.
- A refusal moves to undoing, a failure leaves the state as it was: `Advance` is called again.
- The step `release` has no `onRefuse`: undoing has to succeed, it is repeated until victory.

`main.go`:

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"log"

	"github.com/jackc/pgx/v5/pgxpool"
)

type fakeServices struct{ bankIsDown bool }

func (f *fakeServices) Reserve(_ context.Context, id int64) error {
	fmt.Println("  reserve", id)
	return nil
}
func (f *fakeServices) Release(_ context.Context, id int64) error {
	fmt.Println("  release", id)
	return nil
}
func (f *fakeServices) Charge(_ context.Context, id int64) error {
	fmt.Println("  charge", id)
	if f.bankIsDown {
		return errors.New("the bank does not answer")
	}
	if id == 1002 {
		return fmt.Errorf("%w: not enough money", ErrRefused)
	}
	return nil
}

func main() {
	ctx := context.Background()
	db, err := pgxpool.New(ctx, "postgres://postgres:postgres@127.0.0.1:5432/shop")
	if err != nil {
		log.Fatal(err)
	}
	defer db.Close()
	if _, err := db.Exec(ctx, schema); err != nil {
		log.Fatal(err)
	}
	store, services := Store{db}, &fakeServices{bankIsDown: true}

	for _, id := range []int64{1001, 1002} {
		if err := store.Start(ctx, id); err != nil {
			log.Fatal(err)
		}
		fmt.Println(id, "→", Advance(ctx, store, services, id))
	}
	services.bankIsDown = false
	fmt.Println("the service restarted, the bank is back")
	for _, id := range []int64{1001, 1002} {
		err := Advance(ctx, store, services, id)
		saga, _ := store.Load(ctx, id)
		fmt.Println(id, "→", err, saga.State, saga.Reason)
	}
}
```

```text
  reserve 1001
  charge 1001
1001 → step charge: the bank does not answer
  reserve 1002
  charge 1002
1002 → step charge: the bank does not answer
the service restarted, the bank is back
  charge 1001
1001 → <nil> completed
  charge 1002
  release 1002
1002 → <nil> cancelled refused: not enough money
```

1. The bank was silent: both sagas stopped at `charge`. The tea is set aside, but nothing is broken.
2. After the "restart" `reserve` was not repeated: the state was read from the database.
3. The bank refused order 1002: the tea is returned, the reason is written down.

## Who calls `Advance` again

A worker takes due sagas once a second:

`main.go`:

```go
package main

import (
	"context"
	"fmt"
	"log"

	"github.com/jackc/pgx/v5"
	"github.com/jackc/pgx/v5/pgxpool"
)

// claim takes due sagas for a minute: if this copy dies, another one picks them up.
const claim = `
UPDATE sagas SET next_run = now() + interval '1 minute', attempts = attempts + 1
WHERE order_id IN (
    SELECT order_id FROM sagas
    WHERE state NOT IN ('completed', 'cancelled') AND next_run <= now()
    ORDER BY next_run LIMIT $1 FOR UPDATE SKIP LOCKED)
RETURNING order_id`

func main() {
	ctx := context.Background()
	db, err := pgxpool.New(ctx, "postgres://postgres:postgres@127.0.0.1:5432/shop")
	if err != nil {
		log.Fatal(err)
	}
	defer db.Close()
	if _, err := db.Exec(ctx, `CREATE TABLE sagas (order_id bigint PRIMARY KEY, state text NOT NULL,
			next_run timestamptz NOT NULL DEFAULT now(), attempts int NOT NULL DEFAULT 0);
		INSERT INTO sagas (order_id, state) VALUES (1001, 'charge'), (1002, 'completed'), (1003, 'release')`); err != nil {
		log.Fatal(err)
	}
	for _, copyName := range []string{"first copy", "second copy"} {
		rows, err := db.Query(ctx, claim, 10)
		if err != nil {
			log.Fatal(err)
		}
		ids, err := pgx.CollectRows(rows, pgx.RowTo[int64])
		fmt.Println(copyName, len(ids), err)
	}
}
```

```text
first copy 2 <nil>
second copy 0 <nil>
```

It is a lease for a minute: if a copy fell, in a minute another takes the saga. On a failure `next_run` is moved further with every attempt. Many attempts mean telling a human.

## Without a conductor: choreography

Every service listens to events and answers with its own:

```go
package main

import (
	"fmt"
	"strings"
)

type Event struct {
	Name  string
	Order int
}

// Bus stands for a broker: it delivers an event to everyone who subscribed.
type Bus struct {
	handlers map[string][]func(Event)
	log      []string
}

func (b *Bus) On(name string, handle func(Event)) {
	if b.handlers == nil {
		b.handlers = map[string][]func(Event){}
	}
	b.handlers[name] = append(b.handlers[name], handle)
}

func (b *Bus) Publish(e Event) {
	b.log = append(b.log, e.Name)
	for _, handle := range b.handlers[e.Name] {
		handle(e)
	}
}

func main() {
	bus := &Bus{}
	bus.On("OrderCreated", func(e Event) { bus.Publish(Event{"GoodsReserved", e.Order}) }) // the warehouse
	bus.On("GoodsReserved", func(e Event) {                                                // the bank
		if e.Order == 1002 {
			bus.Publish(Event{"PaymentRefused", e.Order})
			return
		}
		bus.Publish(Event{"PaymentTaken", e.Order})
	})
	bus.On("PaymentRefused", func(e Event) { bus.Publish(Event{"GoodsReleased", e.Order}) }) // the warehouse again
	bus.On("PaymentTaken", func(e Event) { bus.Publish(Event{"OrderCompleted", e.Order}) })  // orders
	bus.On("GoodsReleased", func(e Event) { bus.Publish(Event{"OrderCancelled", e.Order}) }) // orders

	for _, order := range []int{1001, 1002} {
		bus.log = nil
		bus.Publish(Event{"OrderCreated", order})
		fmt.Println(order, strings.Join(bus.log, " → "))
	}
}
```

```text
1001 OrderCreated → GoodsReserved → PaymentTaken → OrderCompleted
1002 OrderCreated → GoodsReserved → PaymentRefused → GoodsReleased → OrderCancelled
```

| | Orchestration | Choreography |
|---|---|---|
| where the order is described | in one place | smeared over services |
| ties | the conductor knows everyone | everyone knows the events |
| where it is stuck | a row in a table | to be gathered from traces |
| a new step | change the conductor | subscribe one more service |
| fits | 3+ steps, there is undoing | 2–3 steps, a simple way |

The bus in the example works in memory; in life it is a [broker](../04-messaging/overview.en.md) and an outbox in every service.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| writing the state before the call | a step is skipped after a fall | the call, then the record |
| a step without a key | a double charge | the order number in every call |
| a limit of attempts for undoing | the tea is set aside for ever | repeat and call a human |
| a saga waits for an answer in an HTTP request | the customer waits for the bank | answer "accepted", the status separately |
| a common `Advance` by two copies at once | extra calls | a lease of the row |

## Related materials

- [Data and the outbox](../05-data-and-outbox/overview.en.md)
- [Resilience](../07-resilience/overview.en.md)
- [Sagas and consistency](../../../microservices/modules/07-sagas-and-consistency/overview.en.md)
- [Distributed systems](../../../distributed-systems/overview.en.md)

## Sources

- [microservices.io: orchestration and choreography](https://microservices.io/patterns/data/saga.html)
- [PostgreSQL: SKIP LOCKED](https://www.postgresql.org/docs/17/sql-select.html#SQL-FOR-UPDATE-SHARE)
- [Azure: Compensating transaction](https://learn.microsoft.com/azure/architecture/patterns/compensating-transaction)
