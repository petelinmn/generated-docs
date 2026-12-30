---
title: "02 · Requests and responses: basics"
lang: en
track: go-web
kind: module
doc: basics
slug: 02-requests-and-responses
part: 1
tags: [golang, net-http, json, multipart, validation]
versions: "Go 1.27"
status: draft
updated: 2026-12-30
---

# 02 · Requests and responses: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 01](../01-net-http/basics.en.md), [encoding in Go](../../../golang/modules/11-io-and-encoding/basics.en.md) · **Time:** ~2 h

## What this module is about

"Tea Stall" starts taking orders. A client sends data, and the service has to read it, check it and answer clearly — errors included. By the end of the module the reader can:

- read the path, query string, headers and cookies;
- decode JSON and answer with JSON;
- accept forms and files;
- choose a status code.

## Model: an envelope and a letter

A request consists of an address (method and URL), labels (headers) and an enclosure (body). Headers and the URL are already parsed when the handler is called. The **body** is a stream: it is read once and as it arrives.

| From | How to read |
|---|---|
| path | `r.PathValue("id")` |
| query string | `r.URL.Query().Get("limit")` |
| header | `r.Header.Get("Authorization")` |
| cookie | `r.Cookie("session")` |
| JSON body | `json.NewDecoder(r.Body)` |
| form | `r.PostFormValue("user")` |
| file | `r.FormFile("photo")` |

## JSON in and out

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

Walkthrough:

- `json:"…"` tags bind fields to keys; fields must be exported.
- `omitempty` removed the empty `note` from the response.
- A string instead of a number and truncated JSON give 400.
- Response order: header, `WriteHeader`, body.
- The decoder's error text goes to the client here for clarity; in production it is replaced with your own.

## Parameters, headers, cookies

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
	"strconv"
	"strings"
)

func handler(w http.ResponseWriter, r *http.Request) {
	query := r.URL.Query()
	limit := 10
	if raw := query.Get("limit"); raw != "" {
		n, err := strconv.Atoi(raw)
		if err != nil || n < 1 || n > 100 {
			http.Error(w, "limit must be 1..100", http.StatusBadRequest)
			return
		}
		limit = n
	}
	agent := r.Header.Get("x-client")
	session := "-"
	if c, err := r.Cookie("session"); err == nil {
		session = c.Value
	}
	fmt.Fprintf(w, "limit=%d tags=%q client=%q session=%s", limit, query["tag"], agent, session)
}

func main() {
	for _, url := range []string{"/?tag=green&tag=black", "/?limit=5", "/?limit=abc"} {
		req := httptest.NewRequest("GET", url, nil)
		req.Header.Set("X-Client", "cli")
		req.AddCookie(&http.Cookie{Name: "session", Value: "s1"})
		rec := httptest.NewRecorder()
		handler(rec, req)
		fmt.Println(rec.Code, strings.TrimSpace(rec.Body.String()))
	}
}
```

```text
200 limit=10 tags=["green" "black"] client="cli" session=s1
200 limit=5 tags=[] client="cli" session=s1
400 limit must be 1..100
```

- `Get` returns the first value; all of them are `query["tag"]`.
- Values are strings: numbers are parsed and range-checked.
- Header names are case-insensitive.

## Forms and files

```go
package main

import (
	"bytes"
	"fmt"
	"io"
	"mime/multipart"
	"net/http"
	"net/http/httptest"
	"net/url"
	"strings"
)

func login(w http.ResponseWriter, r *http.Request) {
	fmt.Fprintf(w, "user=%s", r.PostFormValue("user"))
}

func upload(w http.ResponseWriter, r *http.Request) {
	file, header, err := r.FormFile("photo")
	if err != nil {
		http.Error(w, err.Error(), http.StatusBadRequest)
		return
	}
	defer file.Close()
	data, _ := io.ReadAll(file)
	fmt.Fprintf(w, "%s: %d bytes, title=%s", header.Filename, len(data), r.FormValue("title"))
}

func main() {
	form := url.Values{"user": {"anna"}}
	req := httptest.NewRequest("POST", "/login", strings.NewReader(form.Encode()))
	req.Header.Set("Content-Type", "application/x-www-form-urlencoded")
	rec := httptest.NewRecorder()
	login(rec, req)
	fmt.Println(rec.Body.String())

	var body bytes.Buffer
	writer := multipart.NewWriter(&body)
	writer.WriteField("title", "leaf")
	part, _ := writer.CreateFormFile("photo", "sencha.jpg")
	part.Write([]byte("image-bytes"))
	writer.Close()

	req = httptest.NewRequest("POST", "/photos", &body)
	req.Header.Set("Content-Type", writer.FormDataContentType())
	rec = httptest.NewRecorder()
	upload(rec, req)
	fmt.Println(rec.Body.String())
}
```

```text
user=anna
sencha.jpg: 11 bytes, title=leaf
```

- `PostFormValue` reads the body only; `FormValue` reads the body and the query string.
- Both silently ignore parse errors; to see them, call `r.ParseForm` or `r.ParseMultipartForm`.
- The file name comes from the client: it must not be used as a path on disk.

## Status codes

| Code | When |
|---|---|
| 200 | success with a body |
| 201 | created |
| 204 | success without a body |
| 400 | the request cannot be parsed |
| 404 | no such object |
| 413 | the body is too large |
| 422 | parsed, but values are invalid |
| 500 | server error, no details outside |

## When to use

**JSON** for APIs. A **form** when an HTML page sends the data. **Multipart** for files. Very large files are better uploaded straight to object storage by a temporary link.

## Try it yourself

<details>
<summary>What does `createOrder` return for `{}`?</summary>


201 with `{"product":"","quantity":0}`: the decoder does not check required fields.


</details>

<details>
<summary>What happens if `r.Body` is read twice?</summary>


The second read returns `EOF`: the stream is exhausted.


</details>

## Beginner mistakes

- ❌ Lower-case struct field names → ✅ exported ones with tags.
- ❌ Assuming the decoder checks required fields → ✅ check them yourself.
- ❌ Trusting a file name → ✅ generate your own.
- ❌ `WriteHeader` after the body → ✅ before it.

## Summary

- Parameters and headers are parsed, the body is a stream.
- Decoding and validation are different steps.
- The status code is chosen deliberately.

**Next:** a body limit, logging and panic recovery are needed by all routes at once. They are moved into middleware — [module 03](../03-middleware/overview.en.md).

## Related materials

- [Inside net/http](../01-net-http/overview.en.md)
- [IO and encoding](../../../golang/modules/11-io-and-encoding/overview.en.md)
- [Errors](../../../golang/modules/05-errors/overview.en.md)
- [Application security](../../../application-security/overview.en.md)

## Sources

- [encoding/json](https://pkg.go.dev/encoding/json)
- [Request.FormFile](https://pkg.go.dev/net/http#Request.FormFile)
- [mime/multipart](https://pkg.go.dev/mime/multipart)
