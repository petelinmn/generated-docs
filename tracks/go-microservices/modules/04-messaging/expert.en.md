---
title: "04 · Message brokers: expert"
lang: en
track: go-microservices
kind: module
doc: expert
slug: 04-messaging
part: 1
tags: [go, microservices, messaging, nats, kafka, consumer-group]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 04 · Message brokers: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~40 min

## Faster but in order

One goroutine handles messages one by one. A goroutine per message loses the order: "paid" overtakes "created". The solution is several queues, and the key chooses its own:

```go
package main

import (
	"fmt"
	"hash/fnv"
	"sync"
	"time"
)

type event struct{ order, text string }

// process handles different orders at the same time and the events of one order in turn.
func process(events []event, workers int, handle func(event)) {
	queues := make([]chan event, workers)
	var wg sync.WaitGroup
	for i := range queues {
		queues[i] = make(chan event, 16)
		wg.Go(func() {
			for e := range queues[i] {
				handle(e)
			}
		})
	}
	for _, e := range events {
		h := fnv.New32a()
		h.Write([]byte(e.order))
		queues[h.Sum32()%uint32(workers)] <- e
	}
	for _, queue := range queues {
		close(queue)
	}
	wg.Wait()
}

func main() {
	var events []event
	for _, text := range []string{"created", "paid", "sent"} {
		for order := range 8 {
			events = append(events, event{fmt.Sprint(1000 + order), text})
		}
	}
	var mu sync.Mutex
	history := map[string]string{}
	start := time.Now()
	process(events, 8, func(e event) {
		time.Sleep(20 * time.Millisecond)
		mu.Lock()
		defer mu.Unlock()
		history[e.order] += e.text + " "
	})
	fmt.Println(history["1000"], "|", history["1007"])
	fmt.Println("faster than one by one:", time.Since(start) < 24*20*time.Millisecond)
}
```

```text
created paid sent  | created paid sent
faster than one by one: true
```

The channels are limited: when a queue is full, reading from the broker slows down by itself. Acknowledging has to be careful then: in Kafka the mark is moved only up to the first **unfinished** message. franz-go has `MarkCommitRecords` and a handler per partition for this.

## Duplicates when publishing

The receipt was lost, and the sender repeated. The broker can recognise a repeat:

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
	ctx := context.Background()
	conn, err := nats.Connect("127.0.0.1:4222")
	if err != nil {
		log.Fatal(err)
	}
	defer conn.Close()
	js, _ := jetstream.New(conn)
	stream, err := js.CreateOrUpdateStream(ctx, jetstream.StreamConfig{
		Name: "REFUNDS", Subjects: []string{"refunds.*"}, Duplicates: 2 * time.Minute,
	})
	if err != nil {
		log.Fatal(err)
	}
	defer js.DeleteStream(ctx, "REFUNDS")
	for range 3 { // the publisher did not get an answer and repeats
		ack, err := js.Publish(ctx, "refunds.created", []byte("1001"), jetstream.WithMsgID("refund-1001"))
		fmt.Println(ack.Sequence, "duplicate:", ack.Duplicate, err)
	}
	info, _ := stream.Info(ctx)
	fmt.Println("messages in the stream:", info.State.Msgs)
}
```

```text
1 duplicate: false <nil>
1 duplicate: true <nil>
1 duplicate: true <nil>
messages in the stream: 1
```

`WithMsgID` works within the window `Duplicates` (2 minutes by default). In Kafka an idempotent producer, on by default, gives a similar protection, but only within one run of the program. Neither protects from repeated **handling**.

## Stopping a consumer

1. Stop taking new messages: `Drain` in NATS, `PauseFetchTopics` in Kafka.
2. Wait for the handlers in progress, but no longer than a deadline.
3. Acknowledge what is done.
4. Close the client: Kafka gives the partitions to other copies at once and not after `session.timeout`.

A copy that fell without this holds its partitions for tens of seconds.

## Reference

| NATS JetStream | Meaning | By default |
|---|---|---|
| `AckWait` | wait for an acknowledgement | 30 s |
| `MaxDeliver` | attempts in total | no limit |
| `BackOff` | a list of pauses between repeats | none |
| `MaxAckPending` | unsigned at the same time | 1000 |
| `MaxAge`, `MaxBytes` of a stream | how much to store | no limit |
| `Retention` | `Limits`, `Interest`, `WorkQueue` | `Limits` |

| Kafka | Meaning |
|---|---|
| `acks=all` | all in-sync copies confirm |
| `max.poll.interval.ms` | how long one may think between reads |
| `auto.offset.reset` | where a new group reads from |
| the number of partitions | the biggest number of working copies in a group |

## Gotchas

- **The dead letter queue got into the same stream.** A stream `payments.*` and a subject `payments.dead`: the consumer reads it too, sets it aside again, and the circle is endless. That is why the example has a separate stream `DEAD`.
- **`MaxDeliver` is exhausted**: NATS simply stops sending the message; it does not get to a DLQ by itself. There is a service event `$JS.EVENT.ADVISORY.CONSUMER.MAX_DELIVERIES`.
- **A new Kafka group** begins from the end by default: it does not see former events.
- **Senders have different clocks:** the broker defines the order and not the field `time`.
- **A stream without a limit** fills the disk.

## Interview questions

<details>
<summary>Why does "exactly once" almost never happen?</summary>


There is always a moment between the work and the acknowledgement when one can fall. The way out is to recognise repeats.


</details>

<details>
<summary>When to acknowledge a message?</summary>


After the result is saved.


</details>

<details>
<summary>How to keep the order and handle in parallel?</summary>


Divide by key: one key, one queue.


</details>

<details>
<summary>How does `Nak` differ from `Term`?</summary>


The first asks to repeat, the second not to send any more.


</details>

<details>
<summary>What to do with a message that cannot be parsed?</summary>


Set it aside with the reason, alert, go on.


</details>

<details>
<summary>There are more consumer copies than Kafka partitions. What about the extra ones?</summary>


They are idle.


</details>

<details>
<summary>Handling lasts longer than `AckWait`. What does it threaten?</summary>


A second copy begins the same work. `InProgress` is needed.


</details>

<details>
<summary>Why is a failure in Kafka more dangerous than in NATS?</summary>


The mark is a position; one message holds the whole partition.


</details>

<details>
<summary>How does an event differ from a command?</summary>


An event is a fact for everyone, a command is a request to one.


</details>

<details>
<summary>What to watch at a consumer?</summary>


The lag, the age of the oldest message, the share of repeats, the size of the DLQ.


</details>

## Code review checklist

- A publishing error is handled.
- The acknowledgement comes after the result is saved.
- Temporary and permanent errors are separated.
- Repeats are limited, the DLQ has an alert.
- The key is chosen so that the order is kept where it is needed.
- The stream has a storage limit.
- Stopping finishes what was begun.

## Related materials

- [gRPC](../02-grpc/overview.en.md)
- [Data and the outbox](../05-data-and-outbox/overview.en.md)
- [Kafka](../../../kafka/overview.en.md)
- [RabbitMQ](../../../rabbitmq/overview.en.md)
- [Event-driven architecture](../../../microservices/modules/08-event-driven/overview.en.md)

## Sources

- [NATS: consumer configuration](https://docs.nats.io/nats-concepts/jetstream/consumers)
- [NATS: message deduplication](https://docs.nats.io/using-nats/developer/develop_jetstream/model_deep_dive)
- [Kafka: consumer configs](https://kafka.apache.org/documentation/#consumerconfigs)
