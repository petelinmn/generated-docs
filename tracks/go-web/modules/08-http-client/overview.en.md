---
title: "08 · HTTP client"
lang: en
track: go-web
kind: module
doc: overview
slug: 08-http-client
part: 2
levels: [1, 2, 3, 4]
tags: [go, http-client, timeouts, retries, connection-pool, ssrf]
versions: "Go 1.27"
status: draft
updated: 2026-12-31
---

# 08 · HTTP client

🌐 [Русский](overview.ru.md) · **English**

> `http.Get` works while the supplier answers fast. A real client knows how long to wait, what to repeat and when to give up.

## In short

The module writes a client for the supplier's API: timeouts, error handling, a connection pool, retries with a pause and protection from foreign addresses.

## Key ideas

- `http.DefaultClient` has no timeout.
- The code 500 is not an `err`: the status is checked separately.
- A body is read and closed, otherwise the connection does not return to the pool.
- Only safe requests are repeated, with a growing random pause.
- One client per program and not per request.

## Minimal example

```go
package main

import (
	"context"
	"encoding/json"
	"errors"
	"fmt"
	"io"
	"net/http"
	"net/http/httptest"
	"net/url"
	"time"
)

type Tea struct {
	Name  string `json:"name"`
	Price int    `json:"price"`
}

var ErrNotFound = errors.New("tea not found")

type StatusError struct {
	Code int
	Body string
}

func (e *StatusError) Error() string { return fmt.Sprintf("supplier answered %d: %s", e.Code, e.Body) }

type Supplier struct {
	base string
	http *http.Client
}

func NewSupplier(base string) *Supplier {
	return &Supplier{base: base, http: &http.Client{Timeout: 200 * time.Millisecond}}
}

func (s *Supplier) Tea(ctx context.Context, name string) (Tea, error) {
	request, err := http.NewRequestWithContext(ctx, "GET", s.base+"/teas/"+url.PathEscape(name), nil)
	if err != nil {
		return Tea{}, err
	}
	request.Header.Set("Accept", "application/json")

	response, err := s.http.Do(request)
	if err != nil {
		return Tea{}, fmt.Errorf("ask the supplier: %w", err)
	}
	defer response.Body.Close()
	body := io.LimitReader(response.Body, 1<<20) // a megabyte is enough for one tea

	switch response.StatusCode {
	case http.StatusOK:
		var tea Tea
		if err := json.NewDecoder(body).Decode(&tea); err != nil {
			return Tea{}, fmt.Errorf("read the answer: %w", err)
		}
		return tea, nil
	case http.StatusNotFound:
		return Tea{}, ErrNotFound
	default:
		text, _ := io.ReadAll(io.LimitReader(body, 200))
		return Tea{}, &StatusError{Code: response.StatusCode, Body: string(text)}
	}
}

func main() {
	mux := http.NewServeMux()
	mux.HandleFunc("GET /teas/{name}", func(w http.ResponseWriter, r *http.Request) {
		switch name := r.PathValue("name"); name {
		case "lost":
			http.NotFound(w, r)
		case "broken":
			http.Error(w, "database is down", http.StatusInternalServerError)
		case "slow":
			time.Sleep(400 * time.Millisecond)
		default:
			fmt.Fprintf(w, `{"name":%q,"price":450}`, name)
		}
	})
	server := httptest.NewServer(mux)
	defer server.Close()

	supplier := NewSupplier(server.URL)
	for _, name := range []string{"Sencha", "lost", "broken", "slow"} {
		tea, err := supplier.Tea(context.Background(), name)
		var failed *StatusError
		var network *url.Error
		switch {
		case errors.Is(err, ErrNotFound):
			fmt.Println(name, "-> no such tea")
		case errors.As(err, &failed):
			fmt.Println(name, "-> status", failed.Code)
		case errors.As(err, &network) && network.Timeout():
			fmt.Println(name, "-> timeout")
		case err != nil:
			fmt.Println(name, "->", err)
		default:
			fmt.Println(name, "->", tea)
		}
	}
}
```

```text
Sencha -> {Sencha 450}
lost -> no such tea
broken -> status 500
slow -> timeout
```

## When to use it and when not

| Task | Choice |
|---|---|
| several calls to someone's API | `http.Client` and a thin wrapper of your own |
| there is an OpenAPI file | [a created client](../07-openapi/overview.en.md) on top of the same `http.Client` |
| a large cloud service | the official SDK |
| retries and pauses without your own code | `hashicorp/go-retryablehttp` |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | a timeout, errors, the body, one client |
| [2. Advanced](advanced.en.md) | retries, the size of the pool |
| [3. Expert](expert.en.md) | SSRF, redirects, transport layers, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-web 08-http-client level 5` |
| 6. Tests | not created yet — `/learn go-web 08-http-client level 6` |

## Related materials

- [Middleware](../03-middleware/overview.en.md)
- [Contract and OpenAPI](../07-openapi/overview.en.md)
- [An HTTP client in Rust](../../../rust-web/modules/08-http-client/overview.en.md)
