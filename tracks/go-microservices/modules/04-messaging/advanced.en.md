---
title: "04 · Message brokers: advanced"
lang: en
track: go-microservices
kind: module
doc: advanced
slug: 04-messaging
part: 1
tags: [go, microservices, messaging, nats, kafka, consumer-group]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 04 · Message brokers: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~50 min

## Kafka from Go

A container to check with: `docker run --name learn-kafka -p 127.0.0.1:9092:9092 -d apache/kafka:4.3.1`. The client: `go get github.com/twmb/franz-go`.

```go
package main

import (
	"context"
	"fmt"
	"log"
	"time"

	"github.com/twmb/franz-go/pkg/kgo"
)

func main() {
	ctx, cancel := context.WithTimeout(context.Background(), 20*time.Second)
	defer cancel()
	producer, err := kgo.NewClient(kgo.SeedBrokers("127.0.0.1:9092"), kgo.AllowAutoTopicCreation())
	if err != nil {
		log.Fatal(err)
	}
	defer producer.Close()
	for _, event := range []struct{ order, text string }{
		{"1001", "created"}, {"1002", "created"}, {"1001", "paid"}, {"1001", "sent"}, {"1002", "cancelled"},
	} {
		record := &kgo.Record{Topic: "orders", Key: []byte(event.order), Value: []byte(event.text)}
		if err := producer.ProduceSync(ctx, record).FirstErr(); err != nil {
			log.Fatal(err)
		}
	}

	consumer, err := kgo.NewClient(
		kgo.SeedBrokers("127.0.0.1:9092"),
		kgo.ConsumerGroup("stock"), kgo.ConsumeTopics("orders"),
		kgo.ConsumeResetOffset(kgo.NewOffset().AtStart()),
		kgo.DisableAutoCommit(),
	)
	if err != nil {
		log.Fatal(err)
	}
	defer consumer.Close()
	history := map[string][]string{}
	for got := 0; got < 5; {
		fetches := consumer.PollFetches(ctx)
		if err := fetches.Err(); err != nil {
			log.Fatal(err)
		}
		fetches.EachRecord(func(r *kgo.Record) {
			history[string(r.Key)] = append(history[string(r.Key)], string(r.Value))
			got++
		})
		if err := consumer.CommitUncommittedOffsets(ctx); err != nil { // only after the work
			log.Fatal(err)
		}
	}
	fmt.Println("1001:", history["1001"])
	fmt.Println("1002:", history["1002"])
}
```

```text
1001: [created paid sent]
1002: [created cancelled]
```

- The **key** is the order number: events of one order get into one partition and come in order. There is no order between different orders.
- `ProduceSync` waits for a confirmation. A real service more often uses `Produce` with a callback: the client gathers batches itself.
- `DisableAutoCommit` and `CommitUncommittedOffsets` after the work are the same "signature after the deed". An automatic mark by a timer may confirm what is not done yet.
- The mark is put on a **place in a partition** and not on a message. One cannot skip a message and return to it later.

The last one is the main difference from NATS: an unlucky message in Kafka holds the whole partition behind it.

| What to do with a failure in Kafka | Plus | Minus |
|---|---|---|
| repeat in place | the order is kept | the partition stands |
| send to a retry topic `orders.retry` | the others go on | the order is broken |
| send to `orders.dead` | does not hinder | a human is needed |

The usual scheme: two or three quick attempts in place, then the retry topic, then `dead`.

Clients for Go: `twmb/franz-go` (pure Go, the full protocol), `confluent-kafka-go` (a wrapper over a C library), `segmentio/kafka-go` (simple, develops more slowly).

## The decision to repeat is a separate function

```go
package main

import (
	"errors"
	"fmt"
	"time"
)

var ErrPermanent = errors.New("permanent")

type Decision struct {
	Action string // ack, retry, dead
	Delay  time.Duration
}

func Decide(err error, attempt, maxAttempts int) Decision {
	switch {
	case err == nil:
		return Decision{Action: "ack"}
	case errors.Is(err, ErrPermanent), attempt >= maxAttempts:
		return Decision{Action: "dead"}
	default:
		return Decision{"retry", min(time.Second<<(attempt-1), time.Minute)}
	}
}

func main() {
	busy := errors.New("the bank is busy")
	fmt.Println(Decide(nil, 1, 8))
	for _, attempt := range []int{1, 2, 7, 8} {
		fmt.Println(attempt, Decide(busy, attempt, 8))
	}
	fmt.Println(Decide(fmt.Errorf("parse: %w", ErrPermanent), 1, 8))
}
```

```text
{ack 0s}
1 {retry 1s}
2 {retry 2s}
7 {retry 1m0s}
8 {dead 0s}
{dead 0s}
```

There is no broker in it, so it is easy to test. The pause grows: 1, 2, 4… up to a minute. `ErrPermanent` is wrapped where the error is understood: when the message is parsed.

## What to put into an event

```json
{
  "id": "01JGS3…", "type": "orders.created.v1",
  "time": "2027-01-01T12:00:00Z", "order": 1001,
  "data": {"sku": "sencha", "count": 2}
}
```

- The receiver needs `id` to recognise a repeat.
- A fact in the past tense: "created" and not "create".
- Enough data for the receiver not to call back; but not the whole table.
- A common format of the envelope is CloudEvents.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| all errors are repeated | garbage takes the queue | separate temporary and permanent ones |
| nobody reads the DLQ | a delayed loss | an alert on its size |
| the work is longer than `AckWait` | handled twice at the same time | `InProgress` or a longer term |
| a service in one copy "to keep the order" | does not grow | order by key |
| `Publish` inside a database transaction | there is an event and no order | the [outbox](../05-data-and-outbox/overview.en.md) |

## Related materials

- [gRPC](../02-grpc/overview.en.md)
- [Data and the outbox](../05-data-and-outbox/overview.en.md)
- [Kafka](../../../kafka/overview.en.md)
- [RabbitMQ](../../../rabbitmq/overview.en.md)
- [Event-driven architecture](../../../microservices/modules/08-event-driven/overview.en.md)

## Sources

- [franz-go](https://pkg.go.dev/github.com/twmb/franz-go/pkg/kgo)
- [Kafka: message delivery semantics](https://kafka.apache.org/documentation/#semantics)
- [CloudEvents](https://cloudevents.io/)
