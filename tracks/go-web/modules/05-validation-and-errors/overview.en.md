---
title: "05 · Validation and errors"
lang: en
track: go-web
kind: module
doc: overview
slug: 05-validation-and-errors
part: 2
levels: [1, 2, 3, 4]
tags: [golang, validation, error-handling, problem-details, json]
versions: "Go 1.27; validator 10.30"
status: draft
updated: 2026-12-31
---

# 05 · Validation and errors

🌐 [Русский](overview.ru.md) · **English**

> Input is checked at the boundary, and errors are turned into responses in one place and one format.

## In short

The module covers strict JSON parsing, value checks, the `validator` library and one error format.

## Key ideas

- The body is limited in size and parsed strictly.
- Parsing and checking the meaning are different steps.
- The client gets all field errors at once.
- A handler returns `error`, the response is built in one place.
- Internal details go to the log, not to the response.

## Minimal example

```go
package main

import (
	"encoding/json"
	"errors"
	"fmt"
	"log/slog"
	"net/http"
	"net/http/httptest"
	"os"
	"strings"
)

var ErrNotFound = errors.New("product not found")

type ValidationError map[string]string

func (v ValidationError) Error() string { return "validation failed" }

type handler func(http.ResponseWriter, *http.Request) error

func (h handler) ServeHTTP(w http.ResponseWriter, r *http.Request) {
	err := h(w, r)
	if err == nil {
		return
	}
	body := map[string]any{"status": 500, "title": "Internal error"}
	var invalid ValidationError
	switch {
	case errors.As(err, &invalid):
		body = map[string]any{"status": 422, "title": "Invalid request", "errors": invalid}
	case errors.Is(err, ErrNotFound):
		body = map[string]any{"status": 404, "title": "Product not found"}
	default:
		slog.New(slog.NewTextHandler(os.Stdout, &slog.HandlerOptions{ReplaceAttr: noTime})).
			Error("request failed", "path", r.URL.Path, "err", err)
	}
	w.Header().Set("Content-Type", "application/problem+json")
	w.WriteHeader(body["status"].(int))
	json.NewEncoder(w).Encode(body)
}

func noTime(_ []string, a slog.Attr) slog.Attr {
	if a.Key == slog.TimeKey {
		return slog.Attr{}
	}
	return a
}

func product(w http.ResponseWriter, r *http.Request) error {
	switch r.PathValue("id") {
	case "0":
		return ValidationError{"id": "must be positive"}
	case "8":
		return fmt.Errorf("lookup 8: %w", ErrNotFound)
	case "13":
		return errors.New("db password=secret rejected")
	}
	_, err := fmt.Fprint(w, "ok")
	return err
}

func main() {
	mux := http.NewServeMux()
	mux.Handle("GET /products/{id}", handler(product))
	for _, id := range []string{"7", "0", "8", "13"} {
		rec := httptest.NewRecorder()
		mux.ServeHTTP(rec, httptest.NewRequest("GET", "/products/"+id, nil))
		fmt.Println(rec.Code, strings.TrimSpace(rec.Body.String()))
	}
}
```

```text
200 ok
422 {"errors":{"id":"must be positive"},"status":422,"title":"Invalid request"}
404 {"status":404,"title":"Product not found"}
level=ERROR msg="request failed" path=/products/13 err="db password=secret rejected"
500 {"status":500,"title":"Internal error"}
```

## When to use it and when not

| Amount of checks | Tool |
|---|---|
| a few fields | a `Validate` method |
| many structs, nesting | `validator` |
| a rule depends on the database | a check in the business layer and database constraints |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | strict body parsing, checks, one error format |
| [2. Advanced](advanced.en.md) | `validator`, custom rules, JSON field names, error codes |
| [3. Expert](expert.en.md) | zero value versus absence, layers of checks, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-web 05-validation-and-errors level 5` |
| 6. Tests | not created yet — `/learn go-web 05-validation-and-errors level 6` |

## Related materials

- [Requests and responses](../02-requests-and-responses/overview.en.md)
- [Authentication and security](../06-authentication/overview.en.md)
- [Errors in Go](../../../golang/modules/05-errors/overview.en.md)
- [05 · Errors and input validation (Rust web)](../../../rust-web/modules/05-errors-and-validation/overview.en.md)
- [07 · Contract and OpenAPI (Go web)](../07-openapi/overview.en.md)
- [09 · Testing (Go web)](../09-testing/overview.en.md)
