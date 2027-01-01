---
title: "Exercises: 09 · Security"
lang: en
track: go-microservices
kind: module
doc: exercises
slug: 09-security
part: 3
tags: [go, microservices, security, mtls, jwt, authorization, zero-trust]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Exercises: 09 · Security

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. Someone else's order

**Task:** return an order only to its owner. The answer for someone else's order and for a non-existent one is the same.

<details>
<summary>Hint</summary>


One error for both cases.


</details>

<details>
<summary>Solution</summary>


```go
package main

import (
	"errors"
	"fmt"
)

type Order struct {
	Number   int
	Customer string
}

var ErrNotFound = errors.New("order not found")

// FindOrder checks the owner: a valid token is not yet a right to any order.
func FindOrder(orders map[int]Order, number int, customer string) (Order, error) {
	order, ok := orders[number]
	if !ok || order.Customer != customer {
		return Order{}, ErrNotFound // the same answer: do not reveal that the order exists
	}
	return order, nil
}

func main() {
	orders := map[int]Order{1001: {1001, "customer-7"}, 1002: {1002, "customer-8"}}
	fmt.Println(FindOrder(orders, 1001, "customer-7"))
	fmt.Println(FindOrder(orders, 1002, "customer-7"))
	fmt.Println(FindOrder(orders, 1003, "customer-7"))
}
```

```text
{1001 customer-7} <nil>
{0 } order not found
{0 } order not found
```

In a database the condition is written right in the query, then it is harder to forget the check. Write attempts at other people's numbers to the audit log.


</details>

## 2. A table of rights

**Task:** the shop has orders, a warehouse, a bank, a catalogue, reports. Make a list "who may do what", not allowed by default.

<details>
<summary>Hint</summary>


Go from methods and not from services.


</details>

<details>
<summary>Solution</summary>

| Method | For whom | Is a customer needed |
|---|---|---|
| `stock.Reserve`, `stock.Release` | orders | yes |
| `stock.Left` | orders, catalogue | no |
| `bank.Charge`, `bank.Refund` | orders | yes |
| `orders.Get` | the gateway | yes, the owner |
| `orders.Export` | reports | no |

The catalogue cannot reserve, reports do not see the bank. Breaking into reports gives reading of orders but not money, so personal data are removed from `Export`.

</details>

## 3. A stolen key

**Task:** the private key of the order service got into a public repository. The certificate is valid for 90 days. What to do now and what to change?

<details>
<summary>Hint</summary>


Removing the file from the history does not help.


</details>

<details>
<summary>Solution</summary>

Now:
1. Issue a new key and certificate, roll them out.
2. Close the old one: put the serial number into a list of revoked ones and check it in `VerifyPeerCertificate` or `VerifyConnection`; Go does not check revocation itself.
3. Look at the audit log: who called with this number.

Change: a lifetime of hours (then a theft is almost useless), a key is created in place and does not leave the machine, a search for secrets in CI.

</details>
