---
title: "Exercises: 10 · Testing"
lang: en
track: go-microservices
kind: module
doc: exercises
slug: 10-testing
part: 3
tags: [go, microservices, testing, contract-testing, testcontainers, integration-testing]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Exercises: 10 · Testing

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. A sample of an event

**Task:** fix the form of the event `order_created` with a file and make sure that renaming a field fails the test.

<details>
<summary>Hint</summary>


The flag `-update` writes the file.


</details>

<details>
<summary>Solution</summary>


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

A new **optional** field changes the sample too, and this is good: a person makes the decision at a review.


</details>

## 2. What to check and with what

**Task:** distribute the checks: a discount of 10% from three packs; two customers take the last pack; the bank answers 402 when money is short; an order is created on the real site; a repeat in 30 minutes.

<details>
<summary>Hint</summary>


Which cheapest test catches the error?


</details>

<details>
<summary>Solution</summary>

| Check | Test |
|---|---|
| the discount | an ordinary one, a table of cases |
| the last pack | with a database, two goroutines |
| 402 | a contract one |
| an order on the site | end-to-end, one |
| a repeat in 30 minutes | `synctest` |

</details>

## 3. Removing a field

**Task:** the warehouse wants to remove the field `comment` from an answer. How to learn that it may?

<details>
<summary>Hint</summary>


Who reads it?


</details>

<details>
<summary>Solution</summary>

1. Gather the contracts of all consumers. The field is named nowhere, and the warehouse may remove it.
2. Check consumers without contracts: the log, a search in the code.
3. Mark it deprecated, release, wait and remove.

This is why the consumer writes the contract: it holds only what is really needed.

</details>
