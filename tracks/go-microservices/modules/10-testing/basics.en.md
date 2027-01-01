---
title: "10 · Testing: basics"
lang: en
track: go-microservices
kind: module
doc: basics
slug: 10-testing
part: 3
tags: [go, microservices, testing, contract-testing, testcontainers, integration-testing]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 10 · Testing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [tests in Go](../../../golang/modules/07-testing/overview.en.md), [contracts](../03-contracts/overview.en.md) · **Time:** ~50 min

## What this module is about

The warehouse renamed the field `count` to `quantity`. All tests of the warehouse passed, all tests of orders passed: they have a fake warehouse that still expects `count`. In production every order got an error. By the end of the module the reader can:

- check logic without neighbours;
- write a contract and check it from two sides;
- catch such a change before the release.

## Model: a socket and a plug

A kettle is made at one factory, sockets at another. Nobody carries the kettle around all houses. There is a **drawing** of the plug: the kettle is compared with the drawing, and so is the socket. Both checks passed, and they fit. The drawing is the contract.

```mermaid
flowchart LR
  A["tests of orders"] --> C["the contract<br>orders-stock.json"]
  B["tests of the warehouse"] --> C
```

## Preparation: the order service

`orders.go`:

```go
package orders

import (
	"bytes"
	"context"
	"encoding/json"
	"errors"
	"fmt"
	"net/http"
	"time"
)

var ErrSoldOut = errors.New("sold out")

type Stock interface {
	Reserve(ctx context.Context, sku string, count int) error
}

type Service struct{ Stock Stock }

func (s *Service) Create(ctx context.Context, sku string, count int) (string, error) {
	if count <= 0 {
		return "", errors.New("count must be positive")
	}
	err := s.Stock.Reserve(ctx, sku, count)
	switch {
	case errors.Is(err, ErrSoldOut):
		return "refused", nil
	case err != nil:
		return "", fmt.Errorf("reserve: %w", err)
	}
	return "created", nil
}

// StockClient is the real neighbour over HTTP.
type StockClient struct {
	URL  string
	HTTP *http.Client
}

func (c *StockClient) Reserve(ctx context.Context, sku string, count int) error {
	ctx, cancel := context.WithTimeout(ctx, 2*time.Second)
	defer cancel()
	body, _ := json.Marshal(map[string]any{"sku": sku, "count": count})
	req, err := http.NewRequestWithContext(ctx, http.MethodPost, c.URL+"/reservations", bytes.NewReader(body))
	if err != nil {
		return err
	}
	req.Header.Set("Content-Type", "application/json")
	resp, err := c.HTTP.Do(req)
	if err != nil {
		return err
	}
	defer resp.Body.Close()
	switch resp.StatusCode {
	case http.StatusCreated:
		return nil
	case http.StatusConflict:
		return ErrSoldOut
	default:
		return fmt.Errorf("stock answered %d", resp.StatusCode)
	}
}
```

The service knows its neighbour through the interface `Stock`: in a test a fake is put there.

## Logic with a fake neighbour

`orders_test.go`:

```go
package orders

import (
	"context"
	"errors"
	"testing"
)

type stockFunc func(sku string, count int) error

func (f stockFunc) Reserve(_ context.Context, sku string, count int) error { return f(sku, count) }

func TestCreate(t *testing.T) {
	down := errors.New("no connection")
	for name, c := range map[string]struct {
		stock error
		want  string
		err   error
	}{
		"enough":   {nil, "created", nil},
		"sold out": {ErrSoldOut, "refused", nil},
		"down":     {down, "", down},
	} {
		t.Run(name, func(t *testing.T) {
			service := Service{Stock: stockFunc(func(string, int) error { return c.stock })}
			got, err := service.Create(t.Context(), "sencha", 2)
			if got != c.want || !errors.Is(err, c.err) {
				t.Fatalf("got %q, %v", got, err)
			}
		})
	}
}
```

Three cases: there were enough goods, there were not, the neighbour is unavailable. The last one cannot be reproduced on a real warehouse, and here it is one line.

But a fake does what **we think** of the warehouse. If we are wrong, the test stays green.

## A contract

The agreement is written as a file that both teams see:

`testdata/orders-stock.json`:

```json
[
  {"name": "reserved", "given": {"sencha": 5},
   "request": {"sku": "sencha", "count": 2}, "status": 201},
  {"name": "sold out", "given": {"sencha": 1},
   "request": {"sku": "sencha", "count": 2}, "status": 409}
]
```

The side of orders: our client sends exactly such a request and understands such answers.

`contract_test.go`:

```go
package orders

import (
	"encoding/json"
	"errors"
	"io"
	"net/http"
	"net/http/httptest"
	"os"
	"testing"
)

type interaction struct {
	Name    string          `json:"name"`
	Request json.RawMessage `json:"request"`
	Status  int             `json:"status"`
}

// The client is checked against the contract: it sends exactly this and understands exactly these answers.
func TestClientFollowsContract(t *testing.T) {
	data, err := os.ReadFile("testdata/orders-stock.json")
	if err != nil {
		t.Fatal(err)
	}
	var contract []interaction
	if err := json.Unmarshal(data, &contract); err != nil {
		t.Fatal(err)
	}
	wantErr := map[int]error{201: nil, 409: ErrSoldOut}
	for _, c := range contract {
		t.Run(c.Name, func(t *testing.T) {
			stub := httptest.NewServer(http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
				body, _ := io.ReadAll(r.Body)
				if r.URL.Path != "/reservations" || !sameJSON(body, c.Request) {
					t.Errorf("the client sent %s %s", r.URL.Path, body)
				}
				w.WriteHeader(c.Status)
			}))
			defer stub.Close()
			client := StockClient{URL: stub.URL, HTTP: stub.Client()}
			if err := client.Reserve(t.Context(), "sencha", 2); !errors.Is(err, wantErr[c.Status]) {
				t.Fatal(err)
			}
		})
	}
}

func sameJSON(a, b []byte) bool {
	var x, y map[string]any
	if json.Unmarshal(a, &x) != nil || json.Unmarshal(b, &y) != nil || len(x) != len(y) {
		return false
	}
	for key := range x {
		if x[key] != y[key] {
			return false
		}
	}
	return true
}
```

```bash
go test -v . | grep -- "--- \|^ok"
```

```text
    --- PASS: TestClientFollowsContract/reserved
    --- PASS: TestClientFollowsContract/sold_out
    --- PASS: TestCreate/down
    --- PASS: TestCreate/enough
    --- PASS: TestCreate/sold_out
--- PASS: TestClientFollowsContract
--- PASS: TestCreate
ok  	shop
```

The side of the warehouse: the same file gives requests to the real handler.

`stock_test.go`:

```go
package stock

import (
	"bytes"
	"encoding/json"
	"net/http"
	"net/http/httptest"
	"os"
	"testing"
)

func NewHandler(left map[string]int) http.Handler { // the code of the warehouse
	mux := http.NewServeMux()
	mux.HandleFunc("POST /reservations", func(w http.ResponseWriter, r *http.Request) {
		var req struct {
			SKU   string `json:"sku"`
			Count int    `json:"quantity"` // somebody renamed the field
		}
		if err := json.NewDecoder(r.Body).Decode(&req); err != nil || req.Count <= 0 {
			http.Error(w, "bad request", http.StatusBadRequest)
			return
		}
		if left[req.SKU] < req.Count {
			http.Error(w, "sold out", http.StatusConflict)
			return
		}
		left[req.SKU] -= req.Count
		w.WriteHeader(http.StatusCreated)
	})
	return mux
}

// The same file is checked on the side of the warehouse.
func TestProviderFollowsContract(t *testing.T) {
	data, err := os.ReadFile("testdata/orders-stock.json")
	if err != nil {
		t.Fatal(err)
	}
	var contract []struct {
		Name    string          `json:"name"`
		Given   map[string]int  `json:"given"`
		Request json.RawMessage `json:"request"`
		Status  int             `json:"status"`
	}
	if err := json.Unmarshal(data, &contract); err != nil {
		t.Fatal(err)
	}
	for _, c := range contract {
		t.Run(c.Name, func(t *testing.T) {
			rec := httptest.NewRecorder()
			NewHandler(c.Given).ServeHTTP(rec, httptest.NewRequest("POST", "/reservations", bytes.NewReader(c.Request)))
			if rec.Code != c.Status {
				t.Errorf("status %d, the contract says %d", rec.Code, c.Status)
			}
		})
	}
}
```

```bash
go test .
```

```text
--- FAIL: TestProviderFollowsContract
    --- FAIL: TestProviderFollowsContract/reserved
        stock_test.go:53: status 400, the contract says 201
    --- FAIL: TestProviderFollowsContract/sold_out
        stock_test.go:53: status 400, the contract says 409
FAIL
FAIL	shop
FAIL
```

Here it is, the renaming change: in place of 201 came 400. The warehouse learned about it in its own check, before the release. The field `given` says how many goods there must be before the request.

Where to keep the file: in a common repository or in a contract broker (Pact Broker). It is written by the **consumer**: the consumer knows what it needs.

## When to use

| Kind | Time | What it catches | What it does not see |
|---|---|---|---|
| with a fake | ms | logic | a difference with the neighbour |
| a contract one | ms | the form of requests | the meaning |
| with a database | seconds | SQL | neighbours |
| end-to-end | minutes | everything together | where exactly it broke |

For [gRPC](../02-grpc/overview.en.md) the form is already held by `.proto`, and compatibility by `buf breaking`. A contract test there checks error codes.

**Does not fit:** contract tests with someone else's API whose owner will not run them. There a check on a schedule against its test environment is used.

## Try it yourself

<details>
<summary>Return `json:"count"` to the handler of the warehouse.</summary>


The test passes.


</details>

<details>
<summary>Let the warehouse add a new field to the answer.</summary>


The contract is intact: the consumer does not check the extra.


</details>

## Beginner mistakes

- ❌ Checking that a fake returned what it was told → ✅ check the decision of the service.
- ❌ A contract only on one side → ✅ on both.
- ❌ Checking everything with end-to-end tests → ✅ only the main path with them.
- ❌ `time.Sleep` in a test → ✅ wait for an event or fake the time.

## Summary

- A fake checks our code, a contract checks the fake.
- One file, two checks.
- The more expensive a test, the fewer of them.

**Next:** a checked service has to be packed and released, see [module 11](../11-delivery/overview.en.md).

## Related materials

- [Contracts](../03-contracts/overview.en.md)
- [Delivery](../11-delivery/overview.en.md)
- [Database tests in Go](../../../go-databases/modules/08-testing/overview.en.md)
- [Testing microservices](../../../microservices/modules/11-testing/overview.en.md)

## Sources

- [testing](https://pkg.go.dev/testing)
- [Pact: how it works](https://docs.pact.io/getting_started/how_pact_works)
- [Martin Fowler: Contract test](https://martinfowler.com/bliki/ContractTest.html)
