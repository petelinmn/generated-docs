---
title: "04 · Message brokers"
lang: en
track: go-microservices
kind: module
doc: overview
slug: 04-messaging
part: 1
levels: [1, 2, 3, 4]
tags: [go, microservices, messaging, nats, kafka, consumer-group]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 04 · Message brokers

🌐 [Русский](overview.ru.md) · **English**

> A broker is a post office between services: the sender left a message and went away, the receiver takes it when it can.

## In brief

The module teaches publishing events and handling them reliably: NATS JetStream and Kafka from Go, acknowledgements, repeats and messages that cannot be handled.

## Key ideas

- Publishing is finished when the broker has confirmed it.
- A message is acknowledged **after** the work, so it may come twice.
- A temporary error means a repeat after a pause; a permanent one means setting aside and looking into it.
- There is order only within one key.

## Minimal example

NATS is needed: `docker run --name learn-nats -p 127.0.0.1:4222:4222 -d nats:2 -js`.

```go
package main

import (
	"context"
	"fmt"
	"log"
	"time"

	"github.com/nats-io/nats.go"
	"github.com/nats-io/nats.go/jetstream"
)

func main() {
	ctx, cancel := context.WithTimeout(context.Background(), 10*time.Second)
	defer cancel()
	conn, err := nats.Connect("127.0.0.1:4222")
	if err != nil {
		log.Fatal(err)
	}
	defer conn.Close()
	js, err := jetstream.New(conn)
	if err != nil {
		log.Fatal(err)
	}

	if _, err := js.CreateOrUpdateStream(ctx, jetstream.StreamConfig{Name: "ORDERS", Subjects: []string{"orders.*"}}); err != nil {
		log.Fatal(err)
	}
	for number := 1001; number <= 1003; number++ {
		ack, err := js.Publish(ctx, "orders.created", fmt.Appendf(nil, "order %d", number))
		if err != nil {
			log.Fatal(err) // the broker did not confirm: the message may be lost
		}
		fmt.Println("stored under number", ack.Sequence)
	}

	stock, err := js.CreateOrUpdateConsumer(ctx, "ORDERS", jetstream.ConsumerConfig{
		Durable: "stock", AckPolicy: jetstream.AckExplicitPolicy,
	})
	if err != nil {
		log.Fatal(err)
	}
	batch, err := stock.Fetch(3, jetstream.FetchMaxWait(2*time.Second))
	if err != nil {
		log.Fatal(err)
	}
	for msg := range batch.Messages() {
		fmt.Println("stock got:", string(msg.Data()))
		if err := msg.Ack(); err != nil {
			log.Fatal(err)
		}
	}
	js.DeleteStream(ctx, "ORDERS") // only for the lesson
}
```

```text
stored under number 4
stored under number 5
stored under number 6
stock got: order 1001
stock got: order 1002
stock got: order 1003
```

## When to use it and when not

| Situation | What to choose |
|---|---|
| "an order was created", many have to learn it | an event through a broker |
| the answer is needed to go on | [gRPC](../02-grpc/overview.en.md) |
| background work inside one service | a queue in the database |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | NATS JetStream: publishing, acknowledging, repeating |
| [2. Advanced](advanced.en.md) | Kafka from Go, repeats with a pause, dead letters |
| [3. Expert](expert.en.md) | order, duplicates, stopping a consumer, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-microservices 04-messaging level 5` |
| 6. Tests | not created yet — `/learn go-microservices 04-messaging level 6` |

## Related materials

- [gRPC](../02-grpc/overview.en.md)
- [Data and the outbox](../05-data-and-outbox/overview.en.md)
- [Kafka](../../../kafka/overview.en.md)
- [RabbitMQ](../../../rabbitmq/overview.en.md)
- [Event-driven architecture](../../../microservices/modules/08-event-driven/overview.en.md)
