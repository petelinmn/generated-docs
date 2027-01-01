---
title: "10 · Testing: expert"
lang: en
track: go-microservices
kind: module
doc: expert
slug: 10-testing
part: 3
tags: [go, microservices, testing, contract-testing, testcontainers, integration-testing]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 10 · Testing: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~40 min

## How many of which tests

The pyramid: many quick ones, few slow ones. In microservices one service often has little logic but many connections, and the middle, contracts and the database, is thicker. This is called a "honeycomb". The form does not matter, two questions do: what this test catches and how much waiting for it costs.

## Events are a contract too

An event has no 400 answer: a subscriber simply reads a zero. So the form is fixed with a golden file:

`event_test.go`:

```go
package orders

import (
	"encoding/json"
	"flag"
	"os"
	"path/filepath"
	"testing"
)

type OrderCreated struct {
	Number int64  `json:"number"`
	SKU    string `json:"sku"`
	Count  int    `json:"count"`
}

var update = flag.Bool("update", false, "rewrite the golden files")

func TestEventKeepsItsForm(t *testing.T) {
	got, err := json.MarshalIndent(OrderCreated{1001, "sencha", 2}, "", "  ")
	if err != nil {
		t.Fatal(err)
	}
	file := filepath.Join("testdata", "order_created.v1.json")
	if *update {
		os.MkdirAll("testdata", 0o755)
		if err := os.WriteFile(file, got, 0o644); err != nil {
			t.Fatal(err)
		}
	}
	want, err := os.ReadFile(file)
	if err != nil {
		t.Fatal(err)
	}
	if string(got) != string(want) {
		t.Errorf("the event changed:\n%s\nwas:\n%s", got, want)
	}
}
```

```bash
go test . -update
sed -i 's/json:"sku"/json:"article"/' event_test.go        # a careless rename
go test .
```

```text
ok  	shop
--- FAIL: TestEventKeepsItsForm
    event_test.go:36: the event changed:
        {
          "number": 1001,
          "article": "sencha",
          "count": 2
        }
        was:
        {
          "number": 1001,
          "sku": "sencha",
          "count": 2
        }
FAIL
FAIL	shop
FAIL
```

A careless renaming is caught. The flag `-update` rewrites the sample, and the change is seen at a review as a separate file. A subscriber checks that it reads **all** old samples: the event log holds messages of past years.

## Who may be released

Contracts answer the question "may this version of the warehouse be released now?". Pact Broker records which versions of consumers work and with which contracts they were verified: `can-i-deploy` checks the table. Without a broker a rule gives the same: verify against the contracts from the main branch **and** from the working version of every consumer.

## Failures on purpose

| What to break | With what | What must happen |
|---|---|---|
| the neighbour is silent | a handler waiting for `r.Context().Done()` | a refusal in time |
| the network is slow | Toxiproxy | the [circuit breaker](../07-resilience/overview.en.md) opened |
| the answer is lost | do it and close the connection | a repeat without a second charge |
| a message twice | send it twice | one result |
| the process is killed | `kill -9` in the middle | finished after a start |

## A check in production

A test environment is never equal to production. So these are added:

- **A canary**: [module 11](../11-delivery/overview.en.md).
- **A test order** every minute: a special customer whom reports do not count.
- **Shadow traffic:** a copy of requests goes to the new version, the answers are compared and thrown away. Writing is turned off meanwhile.

## Flaky tests

A test that fails once in fifty runs teaches people not to believe red. With 200 such tests almost every run is red: 1 − 0.98²⁰⁰ ≈ 98%.

To find: `go test -run Name -count=200 -race -shuffle=on`. Frequent reasons: waiting by time, a common order, walking a `map`, the current date. They are repaired or removed but not repeated "until green".

## Gotchas

- **The cache of `go test`:** "(cached)" did not run the test. For tests with a database use `-count=1`.
- **`t.Fatal` from another goroutine** does not stop the test: use `t.Error` and a channel.
- **`t.Context()`** is cancelled before `Cleanup`: cleaning needs a context of its own.
- **100% coverage** does not say that it was checked: the line ran, and the result was not compared.
- **A contract checks the form:** the warehouse can answer 201 and reserve nothing.

## Interview questions

<details>
<summary>How does a contract test differ from an integration one?</summary>


The sides are checked separately against a common file.


</details>

<details>
<summary>Who writes the contract?</summary>


The consumer: it knows which fields it uses.


</details>

<details>
<summary>Why is a fake dangerous?</summary>


It repeats our assumptions and not the behaviour of the neighbour.


</details>

<details>
<summary>When is a real database needed?</summary>


When SQL, keys, locks matter.


</details>

<details>
<summary>How to check an hour of retries?</summary>


With fake time: `synctest` or a clock as a parameter.


</details>

<details>
<summary>Why few end-to-end tests?</summary>


They are slow, fragile, do not show the place of the breakage.


</details>

<details>
<summary>What to do with a flaky test?</summary>


Find the reason or remove it; do not repeat.


</details>

<details>
<summary>How to check that an event was not broken?</summary>


With a sample and reading old samples.


</details>

<details>
<summary>A test is skipped in CI. What is bad?</summary>


Nobody notices that there is no check.


</details>

<details>
<summary>How to check idempotency?</summary>


Call twice, simultaneously too, and compare the state.


</details>

## Code review checklist

- A refusal and a silence of the neighbour are checked.
- A changed answer or event is reflected in the contract.
- There are no `time.Sleep`, fixed ports and common data.
- The database in tests is of the same version.
- Skips in CI are forbidden.
- The test fails if the fix is removed.

## Related materials

- [Contracts](../03-contracts/overview.en.md)
- [Delivery](../11-delivery/overview.en.md)
- [Database tests in Go](../../../go-databases/modules/08-testing/overview.en.md)
- [Testing microservices](../../../microservices/modules/11-testing/overview.en.md)

## Sources

- [Pact: can-i-deploy](https://docs.pact.io/pact_broker/can_i_deploy)
- [Go: testing flags](https://pkg.go.dev/cmd/go#hdr-Testing_flags)
- [Testing of microservices (honeycomb)](https://engineering.atspotify.com/2018/01/testing-of-microservices)
