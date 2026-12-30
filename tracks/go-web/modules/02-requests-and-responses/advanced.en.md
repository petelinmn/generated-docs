---
title: "02 · Requests and responses: advanced"
lang: en
track: go-web
kind: module
doc: advanced
slug: 02-requests-and-responses
part: 1
tags: [golang, net-http, json, multipart, validation]
versions: "Go 1.27"
status: draft
updated: 2026-12-30
---

# 02 · Requests and responses: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1.5 h

## Strict decoding with a limit

```go
package main

import (
	"encoding/json"
	"errors"
	"fmt"
	"io"
	"net/http"
	"net/http/httptest"
	"strings"
)

type Order struct {
	Product  string `json:"product"`
	Quantity int    `json:"quantity"`
}

// decode reads exactly one JSON object no larger than 64 bytes.
func decode(w http.ResponseWriter, r *http.Request, dst any) (int, error) {
	r.Body = http.MaxBytesReader(w, r.Body, 64)
	decoder := json.NewDecoder(r.Body)
	decoder.DisallowUnknownFields()
	if err := decoder.Decode(dst); err != nil {
		if tooLarge, ok := errors.AsType[*http.MaxBytesError](err); ok {
			return http.StatusRequestEntityTooLarge, fmt.Errorf("body over %d bytes", tooLarge.Limit)
		}
		return http.StatusBadRequest, err
	}
	if decoder.Decode(&struct{}{}) != io.EOF {
		return http.StatusBadRequest, errors.New("body must hold a single JSON value")
	}
	return 0, nil
}

func main() {
	for _, body := range []string{
		`{"product":"sencha","quantity":1}`,
		`{"product":"sencha","quantty":1}`,
		`{"product":"sencha"}{"product":"assam"}`,
		`{"product":"` + strings.Repeat("x", 100) + `"}`,
	} {
		var order Order
		req := httptest.NewRequest("POST", "/", strings.NewReader(body))
		status, err := decode(httptest.NewRecorder(), req, &order)
		fmt.Println(status, err, order.Quantity)
	}
}
```

```text
0 <nil> 1
400 json: unknown field "quantty" 0
400 body must hold a single JSON value 0
413 body over 64 bytes 0
```

- Without `MaxBytesReader` a client can send gigabytes.
- `DisallowUnknownFields` catches typos in names but gets in the way of clients sending new fields.
- One `Decode` reads one value: the remainder has to be checked separately.
- `errors.AsType` is the generic form of `errors.As`.

## Validation and the error format

```go
package main

import (
	"encoding/json"
	"fmt"
	"net/http"
	"net/http/httptest"
)

type Order struct {
	Product  string
	Quantity int
}

func (o Order) Validate() map[string]string {
	problems := map[string]string{}
	if o.Product == "" {
		problems["product"] = "is required"
	}
	if o.Quantity < 1 {
		problems["quantity"] = "must be positive"
	}
	return problems
}

// Problem follows RFC 9457 (application/problem+json).
type Problem struct {
	Title  string            `json:"title"`
	Status int               `json:"status"`
	Errors map[string]string `json:"errors,omitempty"`
}

func writeJSON(w http.ResponseWriter, status int, contentType string, value any) {
	w.Header().Set("Content-Type", contentType)
	w.WriteHeader(status)
	json.NewEncoder(w).Encode(value)
}

func main() {
	rec := httptest.NewRecorder()
	if problems := (Order{}).Validate(); len(problems) > 0 {
		writeJSON(rec, http.StatusUnprocessableEntity, "application/problem+json",
			Problem{Title: "Invalid order", Status: 422, Errors: problems})
	}
	fmt.Println(rec.Code, rec.Header().Get("Content-Type"))
	fmt.Print(rec.Body.String())
}
```

```text
422 application/problem+json
{"title":"Invalid order","status":422,"errors":{"product":"is required","quantity":"must be positive"}}
```

The `application/problem+json` format (RFC 9457) gives clients one error structure. For complex rules a validation library is used, but the boundary stays: decode → validate → act.

## Streaming responses

```go
package main

import (
	"bufio"
	"fmt"
	"net/http"
	"net/http/httptest"
	"time"
)

func events(w http.ResponseWriter, r *http.Request) {
	w.Header().Set("Content-Type", "text/event-stream")
	controller := http.NewResponseController(w)
	for i := 1; i <= 3; i++ {
		select {
		case <-r.Context().Done(): // the client has gone
			return
		case <-time.After(10 * time.Millisecond):
		}
		fmt.Fprintf(w, "data: step %d\n\n", i)
		controller.Flush()
	}
}

func main() {
	server := httptest.NewServer(http.HandlerFunc(events))
	defer server.Close()
	response, _ := http.Get(server.URL)
	defer response.Body.Close()
	fmt.Println(response.TransferEncoding)
	scanner := bufio.NewScanner(response.Body)
	for scanner.Scan() {
		if line := scanner.Text(); line != "" {
			fmt.Println(line)
		}
	}
}
```

```text
[chunked]
data: step 1
data: step 2
data: step 3
```

- The length is unknown in advance, so chunked encoding is used.
- `Flush` sends what has accumulated to the client.
- `r.Context().Done()` stops the work when the client disconnects.
- The server's `WriteTimeout` cuts a long stream; `ResponseController.SetWriteDeadline` extends the deadline for a particular request.

## Large files

`r.ParseMultipartForm(maxMemory)` keeps up to that much in memory and writes the rest into temporary files: it is not a size limit. For streaming processing the parts are read with `r.MultipartReader()`.

## Outgoing requests

- Your own `http.Client` with a `Timeout`: `DefaultClient` has none.
- `http.NewRequestWithContext` ties the call to the incoming request.
- The response body is read and closed, otherwise the connection is not reused.

## Related materials

- [Inside net/http](../01-net-http/overview.en.md)
- [IO and encoding](../../../golang/modules/11-io-and-encoding/overview.en.md)
- [Errors](../../../golang/modules/05-errors/overview.en.md)
- [Application security](../../../application-security/overview.en.md)

## Sources

- [MaxBytesReader](https://pkg.go.dev/net/http#MaxBytesReader)
- [RFC 9457: Problem Details](https://www.rfc-editor.org/rfc/rfc9457)
- [Server-sent events](https://developer.mozilla.org/en-US/docs/Web/API/Server-sent_events)
