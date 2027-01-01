---
title: "06 · Саги: продвинутая теория"
lang: ru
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

# 06 · Саги: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~50 мин

## Сага, которая переживает падение

Оркестратор — часть сервиса заказов: он знает все шаги и хранит, какой следующий. База — как в [модуле 05](../05-data-and-outbox/overview.ru.md).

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

- **Таблица переходов** читается как схема: что вызвать, куда идти при успехе, куда при отказе.
- Состояние говорит, что **предстоит** сделать. Сначала вызов, потом запись. Упали между ними — вызов повторится, поэтому все вызовы идемпотентны, ключ — номер заказа.
- Отказ переводит на отмену, сбой оставляет состояние прежним: `Advance` вызовут снова.
- У шага `release` нет `onRefuse`: отмена обязана удаться, её повторяют до победы.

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

1. Банк молчал: обе саги остановились на `charge`. Чай отложен, но ничего не сломано.
2. После «перезапуска» `reserve` не повторился: состояние прочитано из базы.
3. Заказу 1002 банк отказал — чай возвращён, причина записана.

## Кто вызывает `Advance` снова

Работник раз в секунду берёт просроченные саги:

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

Это аренда на минуту: копия упала — через минуту сагу возьмёт другая. При неудаче `next_run` сдвигают дальше с каждой попыткой. Много попыток — оповестить человека.

## Без дирижёра: хореография

Каждый сервис слушает события и отвечает своими:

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

| | Оркестрация | Хореография |
|---|---|---|
| где описан порядок | в одном месте | размазан по сервисам |
| связь | дирижёр знает всех | все знают события |
| где застряло | строка в таблице | собирать по трассам |
| новый шаг | изменить дирижёра | подписать ещё один сервис |
| подходит | 3+ шага, есть отмены | 2–3 шага, простой путь |

Шина в примере работает в памяти; в жизни это [брокер](../04-messaging/overview.ru.md) и outbox в каждом сервисе.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| записать состояние до вызова | шаг пропущен после падения | вызов, затем запись |
| шаг без ключа | двойное списание | номер заказа в каждом вызове |
| предел попыток у отмены | чай отложен навсегда | повторять и звать человека |
| сага ждёт ответ в HTTP-запросе | покупатель ждёт банк | ответить «принят», статус отдельно |
| общий `Advance` двумя копиями сразу | лишние вызовы | аренда строки |

## Связанные материалы

- [Данные и outbox](../05-data-and-outbox/overview.ru.md)
- [Устойчивость](../07-resilience/overview.ru.md)
- [Саги и согласованность](../../../microservices/modules/07-sagas-and-consistency/overview.ru.md)
- [Распределённые системы](../../../distributed-systems/overview.ru.md)

## Источники

- [microservices.io: orchestration and choreography](https://microservices.io/patterns/data/saga.html)
- [PostgreSQL: SKIP LOCKED](https://www.postgresql.org/docs/17/sql-select.html#SQL-FOR-UPDATE-SHARE)
- [Azure: Compensating transaction](https://learn.microsoft.com/azure/architecture/patterns/compensating-transaction)
