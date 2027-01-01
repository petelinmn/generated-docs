---
title: "06 · Sagas: expert"
lang: en
track: go-microservices
kind: module
doc: expert
slug: 06-sagas
part: 2
tags: [go, microservices, saga, distributed-transactions, compensation]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 06 · Sagas: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~45 min

## The undo overtook the action

Orders sent `Reserve`, did not get an answer and sent `Release`. The first request got stuck in the network and came **after** the cancellation. A naive warehouse sets tea aside for a cancelled order, for ever.

```go
package main

import "fmt"

type Stock struct {
	left     int
	reserved map[int]int  // order → count
	released map[int]bool // orders whose reservation was cancelled
}

func (s *Stock) Reserve(order, count int) string {
	if s.released[order] {
		return "ignored: the order is already cancelled"
	}
	if _, ok := s.reserved[order]; ok {
		return "already reserved"
	}
	s.left -= count
	s.reserved[order] = count
	return "reserved"
}

func (s *Stock) Release(order int) string {
	if s.released[order] {
		return "already released"
	}
	s.released[order] = true // remember even if there was no reservation yet
	s.left += s.reserved[order]
	delete(s.reserved, order)
	return "released"
}

func main() {
	stock := &Stock{left: 10, reserved: map[int]int{}, released: map[int]bool{}}
	fmt.Println(stock.Reserve(1001, 2), "/", stock.Reserve(1001, 2), "/", stock.Release(1001), "/", stock.Release(1001))
	fmt.Println(stock.Release(1002), "/", stock.Reserve(1002, 3)) // the cancellation came first
	fmt.Println("left:", stock.left)
}
```

```text
reserved / already reserved / released / already released
released / ignored: the order is already cancelled
left: 10
```

The warehouse remembers the cancellation even if there was no reservation and refuses a late one. Such a record is called an **empty compensation** (a tombstone).

## The unfinished is visible

A saga has no isolation: between the steps others see an intermediate state. The devices:

| Device | How |
|---|---|
| a semantic lock | the status "being placed": such an order cannot be cancelled or changed |
| rearrange the steps | the dangerous later |
| a reservation instead of a write-off | "2 set aside" and not "8 left" |
| read again before a step | has the price changed? |
| a hold at the bank | freeze the sum, take it after shipping |

The last ones remove most of the troubles: instead of "do and undo" it is "hold, then confirm". The scheme "try, confirm, cancel" is called TCC. A hold always has a term: a forgotten one is released by itself.

## The term of a saga

A saga that waits for ever holds the tea. Every state has a time limit: "no payment in 30 minutes → cancel". A late answer of the bank after the cancellation is handled too: return the money.

## A ready engine

Temporal, DBOS and Restate write down every step done and after a fall replay the function, putting in the former results. A saga looks like an ordinary Go function with `defer` for undoing; waiting for a week is one line.

The price: a server and its database, the rule of determinism (a scenario must not read the time and random numbers directly), versions of running scenarios. Your own table of transitions is good up to five or six steps; further on an engine is cheaper.

## Changing a saga on the way

The database has unfinished sagas of the former version. Adding a new state is simple. Removing one is possible only when there is not a single saga in it. A big change: a version number in the row, new sagas go by the new table, old ones live out.

## What to watch

- the number of sagas in every state and the age of the oldest;
- the share of cancelled ones with the reason;
- the number of attempts: growth means that a neighbour is ill;
- a daily reconciliation: paid at the bank = completed here.

The reconciliation finds what "cannot be", and it always happens.

## Gotchas

- **The pivot step at the beginning:** after it one cannot refuse, and the other steps can.
- **Undoing depends on data that no longer exist:** keep everything needed in the saga.
- **Nested sagas** are hard to debug: one conductor is better.
- **Two sagas for one order:** the primary key on the order number forbids it.
- **A human is a participant too:** buttons "repeat" and "cancel by hand" are needed.

## Interview questions

<details>
<summary>How does a saga differ from a transaction?</summary>


There is no isolation and rollback: the intermediate is visible, undoing is a new action.


</details>

<details>
<summary>The bank did not answer. What does the saga do?</summary>


Repeats with the same key or asks for the state; it does not cancel blindly.


</details>

<details>
<summary>Why is the state written after the call?</summary>


Otherwise a step would be considered done after a fall.


</details>

<details>
<summary>What if undoing fails?</summary>


Repeat with a growing pause, tell a human.


</details>

<details>
<summary>What is a pivot step?</summary>


After it the saga only goes forward.


</details>

<details>
<summary>When is choreography worse?</summary>


When there are many steps: the order is not visible anywhere as a whole.


</details>

<details>
<summary>How to cope with the lack of isolation?</summary>


With statuses, reservations, the order of steps, checking again.


</details>

<details>
<summary>The cancellation came earlier than the action. What to do?</summary>


Remember it and refuse the late action.


</details>

<details>
<summary>How to find stuck sagas?</summary>


By the age in a state; an alert.


</details>

<details>
<summary>When to take Temporal?</summary>


Many steps, long waits, several such processes.


</details>

## Code review checklist

- Every step before the pivot has an undo.
- All calls are idempotent, the key is passed.
- A timeout is not considered a refusal.
- The state is written after the call.
- States have a time limit.
- Stuck sagas are visible and manageable.

## Related materials

- [Data and the outbox](../05-data-and-outbox/overview.en.md)
- [Resilience](../07-resilience/overview.en.md)
- [Sagas and consistency](../../../microservices/modules/07-sagas-and-consistency/overview.en.md)
- [Distributed systems](../../../distributed-systems/overview.en.md)

## Sources

- [Temporal: Go SDK](https://docs.temporal.io/develop/go)
- [Sagas, Garcia-Molina and Salem, 1987](https://www.cs.cornell.edu/andru/cs711/2002fa/reading/sagas.pdf)
- [Azure: Saga design pattern](https://learn.microsoft.com/azure/architecture/patterns/saga)
