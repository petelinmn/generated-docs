---
title: "04 · Message brokers: basics"
lang: en
track: go-microservices
kind: module
doc: basics
slug: 04-messaging
part: 1
tags: [go, microservices, messaging, nats, kafka, consumer-group]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 04 · Message brokers: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [gRPC](../02-grpc/overview.en.md), [event-driven architecture](../../../microservices/modules/08-event-driven/overview.en.md) · **Time:** ~50 min

## What this module is about

An order is created. The warehouse, letters, analytics, bonuses have to learn about it. If the order service calls each of them itself, any neighbour that is off stops the sales. Instead it tells the news once, and those who need it read it. By the end of the module the reader can:

- publish an event and make sure it is stored;
- handle it and acknowledge;
- repeat on a temporary trouble and set a hopeless one aside.

## Model: a post office

The sender hands in a letter and gets a **receipt**: without it they do not know whether it was accepted. Letters lie in a box (a **stream**). Every receiver has a bookmark (a **consumer**): how far they have read. The receiver signs for a letter. If they did not sign, the postman brings it again.

```mermaid
flowchart LR
  O["orders"] -->|publish| S[("stream ORDERS")]
  S -->|receipt| O
  S --> C1["consumer stock"]
  S --> C2["consumer mail"]
  C1 -->|ack| S
```

## Preparation

The NATS container is started with the command from the [overview](overview.en.md); the key `-js` turns JetStream on, which stores messages. The package: `go get github.com/nats-io/nats.go`. After the lesson: `docker rm -f learn-nats`.

Ordinary NATS without JetStream stores nothing: no receiver, and the message is gone. Everything below is JetStream.

## Publish and read

The [example from the overview](overview.en.md):

1. The **stream** `ORDERS` stores everything that comes to the subjects `orders.*`.
2. `Publish` waits for a receipt `PubAck` with a number. An error means that it is unknown whether the message is stored.
3. The **consumer** `stock` has a name (`Durable`): the broker remembers its place even if the service is restarted. Another service creates its own and gets the same messages.
4. `Fetch` takes a portion, `Ack` acknowledges each one.

Several copies of the warehouse service use **one** consumer and share the messages between them.

## Repeat and set aside

The bank is busy: this is temporary. Garbage came instead of an order number: this is for ever. They are handled differently:

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"log"
	"time"

	"github.com/nats-io/nats.go"
	"github.com/nats-io/nats.go/jetstream"
)

func main() {
	ctx, cancel := context.WithTimeout(context.Background(), 20*time.Second)
	defer cancel()
	conn, err := nats.Connect("127.0.0.1:4222")
	if err != nil {
		log.Fatal(err)
	}
	defer conn.Close()
	js, _ := jetstream.New(conn)
	if _, err := js.CreateOrUpdateStream(ctx, jetstream.StreamConfig{Name: "PAYMENTS", Subjects: []string{"payments.*"}}); err != nil {
		log.Fatal(err)
	}
	defer js.DeleteStream(ctx, "PAYMENTS")
	if _, err := js.CreateOrUpdateStream(ctx, jetstream.StreamConfig{Name: "DEAD", Subjects: []string{"dead.*"}}); err != nil {
		log.Fatal(err)
	}
	defer js.DeleteStream(ctx, "DEAD")
	js.Publish(ctx, "payments.created", []byte("1001"))
	js.Publish(ctx, "payments.created", []byte("broken"))

	bank, err := js.CreateOrUpdateConsumer(ctx, "PAYMENTS", jetstream.ConsumerConfig{
		Durable: "bank", AckWait: 5 * time.Second, MaxDeliver: 4,
	})
	if err != nil {
		log.Fatal(err)
	}

	attempts := map[string]int{}
	pay := func(order string) error {
		attempts[order]++
		if order == "broken" {
			return errors.New("not a number")
		}
		if attempts[order] < 3 {
			return errors.New("the bank is busy")
		}
		return nil
	}
	done := make(chan struct{}, 2)
	consuming, err := bank.Consume(func(msg jetstream.Msg) {
		order := string(msg.Data())
		info, _ := msg.Metadata()
		err := pay(order)
		switch {
		case err == nil:
			fmt.Printf("%s, attempt %d: paid\n", order, info.NumDelivered)
			msg.Ack()
			done <- struct{}{}
		case order == "broken": // a repeat will not help
			fmt.Printf("%s, attempt %d: %v, set aside\n", order, info.NumDelivered, err)
			js.Publish(ctx, "dead.payments", msg.Data())
			msg.TermWithReason(err.Error())
			done <- struct{}{}
		default:
			fmt.Printf("%s, attempt %d: %v\n", order, info.NumDelivered, err)
			msg.NakWithDelay(200 * time.Millisecond)
		}
	})
	if err != nil {
		log.Fatal(err)
	}
	<-done
	<-done
	consuming.Drain()
	<-consuming.Closed()
}
```

```text
1001, attempt 1: the bank is busy
broken, attempt 1: not a number, set aside
1001, attempt 2: the bank is busy
1001, attempt 3: paid
```

- Order 1001: two failures, `NakWithDelay` asks to bring it later, the third attempt succeeded.
- "broken": a repeat does not help. The message is copied to the stream `DEAD` and closed with `Term`. This is a **dead letter queue** (DLQ): a human reads it.
- `MaxDeliver: 4` is a fuse: even with a mistake in the code a message does not travel for ever.
- `AckWait` is how long to wait for a signature. If a service fell without answering, in 5 seconds the message goes to another copy.

| Answer | When |
|---|---|
| `Ack` | done |
| `Nak`, `NakWithDelay` | failed, repeat |
| `InProgress` | still working, do not give it to others |
| `Term` | do not send any more |

## Twice is normal

The warehouse set the tea aside, and then the process fell before signing. The message comes again. The guarantee is called "**at least once**". Acknowledging **before** the work is worse: a fallen service loses the message completely. So a handler has to recognise repeats, and the next module is about this.

## When to use

| Criterion | NATS JetStream | [Kafka](../../../kafka/overview.en.md) | [RabbitMQ](../../../rabbitmq/overview.en.md) |
|---|---|---|---|
| starting | one small file | a cluster | one server |
| storing and rereading | yes | the main purpose | there are streams |
| flexible routes | subjects with `*` and `>` | only by topics | the strong side |
| millions of messages a second | fewer | yes | fewer |

**Does not fit:** when a customer waits for an answer right now; when there are two neighbours and a call is enough.

## Try it yourself

<details>
<summary>Remove `msg.Ack()` and run the reading twice in a row with a pause longer than 30 seconds.</summary>


The messages come again: `AckWait` is 30 seconds by default.


</details>

<details>
<summary>Create a second consumer `mail` and read with it.</summary>


It gets all three messages from the beginning: everyone has a bookmark of their own.


</details>

## Beginner mistakes

- ❌ Not checking the error of `Publish` → ✅ without a receipt the message may not exist.
- ❌ `Ack` in the first line → ✅ in the last one.
- ❌ Endless repeating of garbage → ✅ set it aside.
- ❌ A huge message with a picture → ✅ a link to a storage.

## Summary

- A receipt, the work, a signature, in this order.
- Errors are divided into temporary and permanent.
- Repeats are inevitable.

**Next:** how to save an order and send an event without losing either is in [module 05](../05-data-and-outbox/overview.en.md).

## Related materials

- [gRPC](../02-grpc/overview.en.md)
- [Data and the outbox](../05-data-and-outbox/overview.en.md)
- [Kafka](../../../kafka/overview.en.md)
- [RabbitMQ](../../../rabbitmq/overview.en.md)
- [Event-driven architecture](../../../microservices/modules/08-event-driven/overview.en.md)

## Sources

- [NATS: JetStream](https://docs.nats.io/nats-concepts/jetstream)
- [NATS: Consumers](https://docs.nats.io/nats-concepts/jetstream/consumers)
- [nats.go: jetstream](https://pkg.go.dev/github.com/nats-io/nats.go/jetstream)
