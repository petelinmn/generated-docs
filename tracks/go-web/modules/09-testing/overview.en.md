---
title: "09 · Testing"
lang: en
track: go-web
kind: module
doc: overview
slug: 09-testing
part: 2
levels: [1, 2, 3, 4]
tags: [go, testing, httptest, fuzzing, test-doubles]
versions: "Go 1.27"
status: draft
updated: 2026-12-31
---

# 09 · Testing

🌐 [Русский](overview.ru.md) · **English**

> A handler in Go is an ordinary function: it can be given a request and the answer can be looked at without opening a port.

## In short

The module checks the stall's API: table tests with `httptest`, a real server on a random port, fuzzing of price parsing and a half-hour test that runs instantly.

## Key ideas

- `httptest.NewRecorder` is fast, without a network; `httptest.NewServer` is the whole chain with headers.
- A table of cases and `t.Run` instead of copies of a test.
- Dependencies are interfaces, a simple fake replaces them in a test.
- Fuzzing looks for an input that breaks a rule itself.
- `testing/synctest` replaces the time.

## Minimal example

The package `shop` is described in [the basics](basics.en.md):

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
gofmt -w shop_test.go
go test -v -run TestTea . | grep -v "=== RUN" | sed 's/([0-9.]*s)/(0.00s)/; s/[0-9.]*s$/0.2s/'
go test -cover -run TestTea . | sed 's/[0-9.]*s\t/0.2s\t/'
```

```text
--- PASS: TestTea (0.00s)
    --- PASS: TestTea/found (0.00s)
    --- PASS: TestTea/unknown (0.00s)
    --- PASS: TestTea/not_a_number (0.00s)
    --- PASS: TestTea/broken_store (0.00s)
PASS
ok  	demo/shop	0.2s
ok  	demo/shop	0.2s	coverage: 61.9% of statements
```

## When to use it and when not

| What to check | Tool |
|---|---|
| the logic of a handler | `NewRecorder` |
| a client, cookies, streams | `NewServer` |
| database queries | [a real database](../../../go-databases/overview.en.md) |
| parsing of foreign data | fuzzing |
| a page in a browser | Playwright |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `httptest`, a table of cases, fakes |
| [2. Advanced](advanced.en.md) | fuzzing, time, golden files |
| [3. Expert](expert.en.md) | measurements, flags, parallelism, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-web 09-testing level 5` |
| 6. Tests | not created yet — `/learn go-web 09-testing level 6` |

## Related materials

- [An HTTP client](../08-http-client/overview.en.md)
- [Testing in Rust](../../../rust-web/modules/09-testing/overview.en.md)
