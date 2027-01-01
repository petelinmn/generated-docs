---
title: "09 · Testing: basics"
lang: en
track: go-web
kind: module
doc: basics
slug: 09-testing
part: 2
tags: [go, testing, httptest, fuzzing, test-doubles]
versions: "Go 1.27"
status: draft
updated: 2026-12-31
---

# 09 · Testing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 05](../05-validation-and-errors/basics.en.md), [module 08](../08-http-client/basics.en.md) · **Time:** ~1 h

## What this module is about

After every change somebody opens Postman and clicks ten requests. The eleventh, "no such tea", is forgotten, and it breaks in front of a customer. By the end of the module the reader can:

- check a handler without a network;
- collect cases in a table;
- tell when a real server is needed.

## Model: fitting on a mannequin

A tailor does not call the customer for every seam: the jacket is put on a mannequin. `httptest.NewRecorder` is such a mannequin: instead of the network the answer is received by an object that remembers the status, headers and body. Before handing over one fitting on a person is needed: `httptest.NewServer`, a real server on a random port. A **fake** is a simple replacement of a neighbouring part: a `map` instead of a database.

```mermaid
flowchart LR
  T[test] -->|NewRequest| H[handler]
  H -->|status, headers, body| R[ResponseRecorder]
  H --> F[fake store]
  T -->|checks| R
```

## What is checked

The file `shop.go`:

```go
package shop

import (
	"context"
	"encoding/json"
	"errors"
	"net/http"
	"strconv"
	"strings"
)

type Tea struct {
	ID    int    `json:"id"`
	Name  string `json:"name"`
	Price int    `json:"price"`
}

var ErrNotFound = errors.New("tea not found")

type Store interface {
	Tea(ctx context.Context, id int) (Tea, error)
}

func Handler(store Store) http.Handler {
	mux := http.NewServeMux()
	mux.HandleFunc("GET /teas/{id}", func(w http.ResponseWriter, r *http.Request) {
		id, err := strconv.Atoi(r.PathValue("id"))
		if err != nil {
			http.Error(w, "id must be a number", http.StatusBadRequest)
			return
		}
		tea, err := store.Tea(r.Context(), id)
		switch {
		case errors.Is(err, ErrNotFound):
			http.Error(w, "no such tea", http.StatusNotFound)
		case err != nil:
			http.Error(w, "internal error", http.StatusInternalServerError)
		default:
			w.Header().Set("Content-Type", "application/json")
			json.NewEncoder(w).Encode(tea)
		}
	})
	return mux
}

// ParsePrice turns "4.50" into 450 cents.
func ParsePrice(text string) (int, error) {
	whole, part, _ := strings.Cut(text, ".")
	euros, err := strconv.Atoi(whole)
	if err != nil {
		return 0, err
	}
	cents, err := strconv.Atoi((part + "00")[:2])
	if err != nil {
		return 0, err
	}
	return euros*100 + cents, nil
}
```

The handler depends on the interface `Store` of one method. So a dictionary replaces the database in a test.

## A table of cases

The file `shop_test.go`:

```go
package shop

import (
	"context"
	"errors"
	"net/http/httptest"
	"strings"
	"testing"
)

type fakeStore map[int]Tea

func (s fakeStore) Tea(_ context.Context, id int) (Tea, error) {
	if id == 13 {
		return Tea{}, errors.New("db password=secret rejected")
	}
	tea, found := s[id]
	if !found {
		return Tea{}, ErrNotFound
	}
	return tea, nil
}

func TestTea(t *testing.T) {
	handler := Handler(fakeStore{7: {ID: 7, Name: "Sencha", Price: 450}})

	tests := map[string]struct {
		path   string
		status int
		body   string
	}{
		"found":         {"/teas/7", 200, `{"id":7,"name":"Sencha","price":450}`},
		"unknown":       {"/teas/8", 404, "no such tea"},
		"not a number":  {"/teas/green", 400, "id must be a number"},
		"broken store":  {"/teas/13", 500, "internal error"},
	}
	for name, test := range tests {
		t.Run(name, func(t *testing.T) {
			w := httptest.NewRecorder()
			handler.ServeHTTP(w, httptest.NewRequest("GET", test.path, nil))
			if w.Code != test.status {
				t.Errorf("status = %d, want %d", w.Code, test.status)
			}
			if body := strings.TrimSpace(w.Body.String()); body != test.body {
				t.Errorf("body = %s, want %s", body, test.body)
			}
		})
	}
}
```

```bash
go test -v -run TestTea .
go test -cover -run TestTea .
```

```text
--- PASS: TestTea (0.00s)
    --- PASS: TestTea/found (0.00s)
    --- PASS: TestTea/unknown (0.00s)
    --- PASS: TestTea/not_a_number (0.00s)
    --- PASS: TestTea/broken_store (0.00s)
PASS
ok  	demo/shop	(cached)
ok  	demo/shop	(cached)	coverage: 61.9% of statements
```

Walkthrough:

- Every row of the table is a case with a name. A new case is one line.
- `t.Run` makes a separate test of it: it is visible which one failed, and it can be run alone: `-run 'TestTea/unknown'`.
- `t.Errorf` continues the test, `t.Fatal` stops it: the first is for checks, the second for when going on makes no sense.
- The case `broken store` checks an important thing: the password from the error text did not get into the answer.
- The **coverage** of 61.9% shows which share of the code was run. This is not the share checked: `ParsePrice` was not called once.

## A real server

```go
package shop

import (
	"io"
	"net/http"
	"net/http/httptest"
	"testing"
)

func TestOverTheNetwork(t *testing.T) {
	server := httptest.NewServer(Handler(fakeStore{7: {ID: 7, Name: "Sencha", Price: 450}}))
	t.Cleanup(server.Close)

	request, err := http.NewRequestWithContext(t.Context(), "GET", server.URL+"/teas/7", nil)
	if err != nil {
		t.Fatal(err)
	}
	response, err := server.Client().Do(request)
	if err != nil {
		t.Fatal(err)
	}
	defer response.Body.Close()
	body, err := io.ReadAll(response.Body)
	if err != nil {
		t.Fatal(err)
	}
	if got := response.Header.Get("Content-Type"); got != "application/json" {
		t.Errorf("Content-Type = %q", got)
	}
	t.Logf("%s %s", response.Status, body)
}
```

```text
    server_test.go:30: 200 OK {"id":7,"name":"Sencha","price":450}
--- PASS: TestOverTheNetwork (0.00s)
PASS
ok  	demo/shop	(cached)
```

`NewServer` listens on a random port, `t.Cleanup` closes it even when the test fails. `t.Context()` is cancelled at the end of the test. Such a test is needed for a client, cookies, redirects, streams and middleware that changes the connection. The rest is cheaper to check with a recorder.

## When to use

| Criterion | `NewRecorder` | `NewServer` | testcontainers | A contract check |
|---|---|---|---|---|
| speed | microseconds | milliseconds | seconds | milliseconds |
| the network and headers | partly | yes | yes | no |
| SQL | no | no | yes | no |
| what it catches | logic | assembly of parts | queries | a difference from the description |

## Try it yourself

<details>
<summary>Replace `errors.Is(err, ErrNotFound)` with `err == ErrNotFound` and wrap the error in the fake: `fmt.Errorf("tea: %w", ErrNotFound)`.</summary>


The case `unknown` fails with the status 500: the comparison `==` does not see a wrapped error.


</details>

<details>
<summary>Add a case `/teas/` with an empty number.</summary>


A 404 comes from the router with the text "404 page not found": the request does not reach the handler.


</details>

## Beginner mistakes

- ❌ Checking only success → ✅ every branch of the `switch`.
- ❌ Calling the handler method past the `mux` → ✅ through the router: otherwise `PathValue` is empty.
- ❌ A constant port `:8080` → ✅ `NewServer`.
- ❌ Waiting with `time.Sleep` "so that it makes it" → ✅ a channel, `synctest`.

## Summary

- A handler is checked like a function.
- A table of cases makes a forgotten branch noticeable.
- Few tests need a real server.

**Next:** an answer that does not end, events and WebSocket: [module 10](../10-realtime/overview.en.md).

## Related materials

- [An HTTP client](../08-http-client/overview.en.md)
- [Testing in Rust](../../../rust-web/modules/09-testing/overview.en.md)

## Sources

- [net/http/httptest](https://pkg.go.dev/net/http/httptest)
- [testing](https://pkg.go.dev/testing)
