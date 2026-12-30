---
title: "02 · Requests and responses"
lang: en
track: go-web
kind: module
doc: overview
slug: 02-requests-and-responses
part: 1
levels: [1, 2, 3, 4]
tags: [golang, net-http, json, multipart, validation]
versions: "Go 1.27"
status: draft
updated: 2026-12-30
---

# 02 · Requests and responses

🌐 [Русский](overview.ru.md) · **English**

> A handler reads input from the path, the query string, headers and the body, and answers with a status, headers and a body. All of it is explicit code, and limits and checks are written along with it.

## In short

The module covers reading parameters, JSON, forms and files, then protection from large and invalid bodies, data validation, one error format and streaming responses.

## Key ideas

- The body is an `io.Reader` stream, read once.
- JSON is decoded into a struct; unknown fields are skipped by default.
- `MaxBytesReader` limits the body size.
- Value validation is written separately from decoding.
- Errors are returned in one format.

## Minimal example

```go
package main

import (
	"encoding/json"
	"fmt"
	"net/http"
	"net/http/httptest"
	"strings"
)

type Order struct {
	Product  string `json:"product"`
	Quantity int    `json:"quantity"`
	Note     string `json:"note,omitempty"`
}

func createOrder(w http.ResponseWriter, r *http.Request) {
	var order Order
	if err := json.NewDecoder(r.Body).Decode(&order); err != nil {
		http.Error(w, "bad json: "+err.Error(), http.StatusBadRequest)
		return
	}
	w.Header().Set("Content-Type", "application/json")
	w.WriteHeader(http.StatusCreated)
	json.NewEncoder(w).Encode(order)
}

func main() {
	for _, body := range []string{
		`{"product":"sencha","quantity":2}`,
		`{"product":"sencha","quantity":"2"}`,
		`{"product":`,
	} {
		rec := httptest.NewRecorder()
		createOrder(rec, httptest.NewRequest("POST", "/orders", strings.NewReader(body)))
		fmt.Printf("%d %s", rec.Code, rec.Body.String())
	}
}
```

```text
201 {"product":"sencha","quantity":2}
400 bad json: json: cannot unmarshal string into Go struct field Order.quantity of type int
400 bad json: unexpected EOF
```

## When to use it and when not

| Task | Tool |
|---|---|
| An API | JSON |
| An HTML form | `PostFormValue` |
| File upload | multipart |
| A long stream of events | Server-Sent Events |
| A strict contract between services | [gRPC](../../../grpc-and-protobuf/overview.en.md) |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | parameters, JSON, forms, files |
| [2. Advanced](advanced.en.md) | limits, strict decoding, validation, error format, streaming responses |
| [3. Expert](expert.en.md) | `encoding/json`, decoding gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-web 02-requests-and-responses level 5` |
| 6. Tests | not created yet — `/learn go-web 02-requests-and-responses level 6` |

## Related materials

- [Inside net/http](../01-net-http/overview.en.md)
- [IO and encoding](../../../golang/modules/11-io-and-encoding/overview.en.md)
- [Errors](../../../golang/modules/05-errors/overview.en.md)
- [Application security](../../../application-security/overview.en.md)
