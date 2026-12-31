---
title: "05 · Validation and errors: basics"
lang: en
track: go-web
kind: module
doc: basics
slug: 05-validation-and-errors
part: 2
tags: [golang, validation, error-handling, problem-details, json]
versions: "Go 1.27; validator 10.30"
status: draft
updated: 2026-12-31
---

# 05 · Validation and errors: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 02](../02-requests-and-responses/basics.en.md), [module 04](../04-routers-and-frameworks/basics.en.md), [errors in Go](../../../golang/modules/05-errors/overview.en.md) · **Time:** ~1.5 h

## What this module is about

The "Tea Stall" API accepts orders from other programs. A price arrives as a string, a field name has a typo, the body is empty, or megabytes of garbage come. Without checks nonsense gets into the database, and the client receives now text, now JSON, now an internal driver message. By the end of the module the reader can:

- parse a body strictly and with a limit;
- collect all field errors;
- give errors in one format.

## Model: a checkpoint

Input is checked in stages, like at a checkpoint: the size of the parcel, readability, then the contents.

```mermaid
flowchart LR
  B[body] --> S{"size"} -- ok --> J{"JSON"} -- ok --> V{"rules"} -- ok --> L[business logic]
  S -- 413 --> E[problem response]
  J -- 400 --> E
  V -- 422 --> E
  L -- "404 / 409 / 500" --> E
```

## Strict parsing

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

type Product struct {
	Name  string `json:"name"`
	Price int    `json:"price"`
}

func decode(w http.ResponseWriter, r *http.Request, target any) (int, string) {
	r.Body = http.MaxBytesReader(w, r.Body, 100)
	decoder := json.NewDecoder(r.Body)
	decoder.DisallowUnknownFields()

	err := decoder.Decode(target)
	var syntax *json.SyntaxError
	var wrongType *json.UnmarshalTypeError
	var tooLarge *http.MaxBytesError
	switch {
	case errors.As(err, &tooLarge):
		return 413, "body is too large"
	case errors.As(err, &syntax), errors.Is(err, io.ErrUnexpectedEOF):
		return 400, "malformed JSON"
	case errors.Is(err, io.EOF):
		return 400, "empty body"
	case errors.As(err, &wrongType):
		return 400, "wrong type of field " + wrongType.Field
	case err != nil:
		return 400, strings.TrimPrefix(err.Error(), "json: ")
	}
	if decoder.Decode(&struct{}{}) != io.EOF {
		return 400, "more than one JSON value"
	}
	return 200, "ok"
}

func main() {
	for _, body := range []string{
		`{"name":"Sencha","price":450}`,
		``,
		`{"name":`,
		`{"name":"Sencha","price":"450"}`,
		`{"name":"Sencha","cost":450}`,
		`{"name":"Sencha"}{"name":"Assam"}`,
		`{"name":"` + strings.Repeat("x", 200) + `"}`,
	} {
		var p Product
		r := httptest.NewRequest("POST", "/products", strings.NewReader(body))
		status, message := decode(httptest.NewRecorder(), r, &p)
		fmt.Printf("%-36.36q %d %s\n", body, status, message)
	}
}
```

```text
"{\"name\":\"Sencha\",\"price\":450}" 200 ok
""                                   400 empty body
"{\"name\":"                         400 malformed JSON
"{\"name\":\"Sencha\",\"price\":\"450\"}" 400 wrong type of field price
"{\"name\":\"Sencha\",\"cost\":450}" 400 unknown field "cost"
"{\"name\":\"Sencha\"}{\"name\":\"Assam\"}" 400 more than one JSON value
"{\"name\":\"xxxxxxxxxxxxxxxxxxxxxxxxxxx" 413 body is too large
```

- `MaxBytesReader` does not let more than the limit be read.
- `DisallowUnknownFields` catches the typo `cost` instead of `price`: without it the field would silently disappear.
- `Decode` reads **one** value; the second call checks that nothing follows.
- Error types are told apart with `errors.As` and turned into clear messages.

## Checking the meaning

Correct JSON may be meaningless: a negative price, an empty name.

```go
package main

import (
	"fmt"
	"slices"
	"strings"
	"unicode/utf8"
)

type NewProduct struct {
	Name  string
	Price int
	Tags  []string
}

// Problems maps a field to what is wrong with it.
type Problems map[string]string

func (p NewProduct) Validate() Problems {
	problems := Problems{}
	if n := utf8.RuneCountInString(strings.TrimSpace(p.Name)); n < 2 || n > 50 {
		problems["name"] = "must be 2 to 50 characters"
	}
	if p.Price <= 0 {
		problems["price"] = "must be positive"
	}
	if len(slices.Compact(slices.Sorted(slices.Values(p.Tags)))) != len(p.Tags) {
		problems["tags"] = "must be unique"
	}
	return problems
}

func main() {
	fmt.Println(NewProduct{Name: "Sencha", Price: 450}.Validate())
	fmt.Println(NewProduct{Name: " x ", Tags: []string{"new", "new"}}.Validate())
}
```

```text
map[]
map[name:must be 2 to 50 characters price:must be positive tags:must be unique]
```

- The method returns **all** problems: the client does not fix them one by one.
- `utf8.RuneCountInString` counts characters; `len` would give the number of bytes, and a non-Latin name would "not fit" twice as early.

## One error format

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

Walkthrough:

- A handler returns an error, and the `handler` type turns it into a response. Adding a status is a change in one place.
- `errors.Is` finds `ErrNotFound` through the `%w` wrapper.
- Everything unrecognised is 500 with a general title; the text with the password went to the log only.
- The format with `status` and `title` follows **Problem Details** (RFC 9457).

## When to use

| Code | When |
|---|---|
| 400 | the body cannot be parsed |
| 413 | the body is over the limit |
| 422 | parsed but breaks rules |
| 404 | no such object |
| 409 | contradicts the state |
| 500 | a server error |

Rules depending on data (a name already taken) are checked with a unique database constraint: a "read first" check lets simultaneous requests through.

## Try it yourself

<details>
<summary>Remove `DisallowUnknownFields`. What does the body with `cost` return?</summary>


200: `Price` stays 0, the `cost` field is ignored.


</details>

<details>
<summary>Replace `%w` with `%v` in the `"8"` case. What status results?</summary>


500: the error chain is broken, `errors.Is` does not find `ErrNotFound`.


</details>

## Beginner mistakes

- ❌ Reading a body without a limit → ✅ `MaxBytesReader`.
- ❌ `http.Error(w, err.Error(), 500)` → ✅ a general text and a log record.
- ❌ Returning only the first field error → ✅ all at once.
- ❌ `WriteHeader` after writing the body → ✅ headers and status first.

## Summary

- Size first, then parsing, then rules.
- Errors have types, and the status is chosen by them.
- One format for the whole API.
- Details go to the log.

**Next:** the request is checked, but who sent it? [Module 06](../06-authentication/overview.en.md).

## Related materials

- [Requests and responses](../02-requests-and-responses/overview.en.md)
- [Authentication and security](../06-authentication/overview.en.md)
- [Errors in Go](../../../golang/modules/05-errors/overview.en.md)

## Sources

- [encoding/json](https://pkg.go.dev/encoding/json)
- [http.MaxBytesReader](https://pkg.go.dev/net/http#MaxBytesReader)
- [RFC 9457: Problem Details](https://www.rfc-editor.org/rfc/rfc9457.html)
