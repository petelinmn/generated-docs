---
title: "Exercises: 04 · Message brokers"
lang: en
track: go-microservices
kind: module
doc: exercises
slug: 04-messaging
part: 1
tags: [go, microservices, messaging, nats, kafka, consumer-group]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Exercises: 04 · Message brokers

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. The rule of repeating

**Task:** a function decides whether to acknowledge, repeat or set aside. The pause doubles but is no longer than a minute; after eight attempts the message is set aside.

<details>
<summary>Hint</summary>


`time.Second << (attempt-1)` and `min`.


</details>

<details>
<summary>Solution</summary>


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

A permanent error is set aside at the first attempt. A random part should be added to the pause so that a thousand messages do not return in one second.


</details>

## 2. Choose a key

**Task:** which key to take for events: (a) the states of an order; (b) the stock of goods; (c) a customer's clicks for analytics; (d) an exchange rate?

<details>
<summary>Hint</summary>


What has to go in order? Will one partition become hot?


</details>

<details>
<summary>Solution</summary>

- (a) the order number.
- (b) the article number. If one item gives half of the stream, its partition is overloaded: dividing by `article + warehouse` helps.
- (c) the customer number if the sequence matters; otherwise without a key, evenly.
- (d) the currency code.

</details>

## 3. Look into an accident

**Task:** the warehouse's lag grows, the processor is free, the log has the same error "unknown sku" every 5 seconds. Kafka, one partition. What happened and what to do?

<details>
<summary>Hint</summary>


How does a temporary error differ from a permanent one?


</details>

<details>
<summary>Solution</summary>

One message with an unknown article number is repeated in place and holds the whole partition.

Now: set it aside in `orders.dead` and move the mark. For ever: "unknown article" is a permanent error and has no place in a retry loop. Plus a limit of attempts and an alert on the age of the oldest message: it would have noticed the trouble in a minute.

</details>
