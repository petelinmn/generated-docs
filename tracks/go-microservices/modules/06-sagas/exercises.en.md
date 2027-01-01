---
title: "Exercises: 06 · Sagas"
lang: en
track: go-microservices
kind: module
doc: exercises
slug: 06-sagas
part: 2
tags: [go, microservices, saga, distributed-transactions, compensation]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Exercises: 06 · Sagas

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. A warehouse that remembers cancellations

**Task:** `Reserve` and `Release` come with repeats and in any order. The stock has to be right.

<details>
<summary>Hint</summary>


Remember a cancellation even if there is no reservation.


</details>

<details>
<summary>Solution</summary>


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

In a database it is one table `reservations(order_id, state)` with the states `reserved` and `released`; `released` is final.


</details>

## 2. Arrange the steps

**Task:** put in order and name the undos: issue an electronic receipt; take the money; set the goods aside; hand over to a courier; add bonuses; check the address.

<details>
<summary>Hint</summary>


Where is the pivot step?


</details>

<details>
<summary>Solution</summary>

1. Check the address: no undo is needed.
2. Set the goods aside ↔ return.
3. Take the money ↔ return. A hold is better.
4. Hand over to a courier is the **pivot**: back only by a return.
5. The receipt: repeat until success.
6. Bonuses: repeat until success.

If there is a hold at 3, the money is taken after the handover, and there are almost no refunds.

</details>

## 3. Add a step

**Task:** add delivery to the table of transitions from the [advanced theory](advanced.en.md): `Book` and `Unbook`. A refusal of delivery has to return the money and the tea. What to do with sagas already going on?

<details>
<summary>Hint</summary>


The states `book`, `refund` are needed. Which transitions do they have?


</details>

<details>
<summary>Solution</summary>

```go
"reserve": {call: Services.Reserve, next: "charge", onRefuse: "cancelled"},
"charge":  {call: Services.Charge, next: "book", onRefuse: "release"},
"book":    {call: Services.Book, next: "completed", onRefuse: "refund"},
"refund":  {call: Services.Refund, next: "release"},
"release": {call: Services.Release, next: "cancelled"},
```

`Unbook` was not needed: there are no steps able to refuse after delivery. Running sagas are compatible: the former states stayed, a saga in `charge` goes through `book` too after the release. On a rollback the old version does not know sagas in `book` and `refund` and takes them for finished: `Advance` returns `nil`. So an unknown state is better considered an error.

</details>
