---
title: "Exercises: 02 · Requests and responses"
lang: en
track: go-web
kind: module
doc: exercises
slug: 02-requests-and-responses
part: 1
tags: [golang, net-http, json, multipart, validation]
versions: "Go 1.27"
status: draft
updated: 2026-12-30
---

# Exercises: 02 · Requests and responses

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Pagination

**Task:** a function reads `limit` (1–100, default 20) and `offset` (≥0).

<details>
<summary>Hint</summary>


`url.Values.Get` and `strconv.Atoi`.


</details>

<details>
<summary>Solution</summary>


```go
package main

import (
	"fmt"
	"net/url"
	"strconv"
)

func page(query url.Values) (limit, offset int, err error) {
	limit, offset = 20, 0
	for _, p := range []struct {
		name     string
		dst      *int
		min, max int
	}{{"limit", &limit, 1, 100}, {"offset", &offset, 0, 1_000_000}} {
		raw := query.Get(p.name)
		if raw == "" {
			continue
		}
		n, err := strconv.Atoi(raw)
		if err != nil || n < p.min || n > p.max {
			return 0, 0, fmt.Errorf("%s must be %d..%d", p.name, p.min, p.max)
		}
		*p.dst = n
	}
	return limit, offset, nil
}

func main() {
	for _, raw := range []string{"", "limit=5&offset=10", "limit=500"} {
		query, _ := url.ParseQuery(raw)
		limit, offset, err := page(query)
		fmt.Println(limit, offset, err)
	}
}
```

```text
20 0 <nil>
5 10 <nil>
0 0 limit must be 1..100
```


</details>

## 2. Generic decoding

**Task:** a function `Decode[T any](w, r) (T, error)` with a 1 MB limit.

<details>
<summary>Hint</summary>


A generic type and `MaxBytesReader`.


</details>

<details>
<summary>Solution</summary>


```go
func Decode[T any](w http.ResponseWriter, r *http.Request) (T, error) {
	var value T
	r.Body = http.MaxBytesReader(w, r.Body, 1<<20)
	decoder := json.NewDecoder(r.Body)
	decoder.DisallowUnknownFields()
	err := decoder.Decode(&value)
	return value, err
}
```


</details>

## 3. Partial update

**Task:** PATCH changes only the fields sent.

<details>
<summary>Hint</summary>


Pointer fields.


</details>

<details>
<summary>Solution</summary>


```go
type Patch struct {
	Name  *string `json:"name"`
	Price *int    `json:"price"`
}

func apply(p *Product, patch Patch) {
	if patch.Name != nil {
		p.Name = *patch.Name
	}
	if patch.Price != nil {
		p.Price = *patch.Price
	}
}
```


</details>

## 4. A safe response

**Task:** a `writeJSON` that answers 500 on an encoding error.

<details>
<summary>Hint</summary>


Encode into a `bytes.Buffer`.


</details>

<details>
<summary>Solution</summary>


```go
func writeJSON(w http.ResponseWriter, status int, value any) {
	var buf bytes.Buffer
	if err := json.NewEncoder(&buf).Encode(value); err != nil {
		http.Error(w, "internal error", http.StatusInternalServerError)
		return
	}
	w.Header().Set("Content-Type", "application/json")
	w.WriteHeader(status)
	buf.WriteTo(w)
}
```


</details>
