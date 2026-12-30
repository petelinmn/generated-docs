---
title: "Exercises: 03 · Middleware"
lang: en
track: go-web
kind: module
doc: exercises
slug: 03-middleware
part: 1
tags: [golang, net-http, middleware, logging, recovery]
versions: "Go 1.27"
status: draft
updated: 2026-12-30
---

# Exercises: 03 · Middleware

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Security headers

**Task:** middleware adding `X-Content-Type-Options: nosniff`.

<details>
<summary>Hint</summary>


The header goes before calling `next`.


</details>

<details>
<summary>Solution</summary>


```go
func secure(next http.Handler) http.Handler {
	return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		w.Header().Set("X-Content-Type-Options", "nosniff")
		next.ServeHTTP(w, r)
	})
}
```


</details>

## 2. Limiting requests

**Task:** no more than N requests at once, 503 for the rest.

<details>
<summary>Hint</summary>


A buffered channel and `select` with `default`.


</details>

<details>
<summary>Solution</summary>


```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
	"time"
)

func inFlight(max int, next http.Handler) http.Handler {
	slots := make(chan struct{}, max)
	return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		select {
		case slots <- struct{}{}:
			defer func() { <-slots }()
			next.ServeHTTP(w, r)
		default:
			w.Header().Set("Retry-After", "1")
			http.Error(w, "busy", http.StatusServiceUnavailable)
		}
	})
}

func main() {
	release := make(chan struct{})
	entered := make(chan struct{})
	slow := http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		entered <- struct{}{}
		<-release
	})
	handler := inFlight(1, slow)

	done := make(chan int)
	go func() {
		rec := httptest.NewRecorder()
		handler.ServeHTTP(rec, httptest.NewRequest("GET", "/", nil))
		done <- rec.Code
	}()
	<-entered

	rec := httptest.NewRecorder()
	handler.ServeHTTP(rec, httptest.NewRequest("GET", "/", nil))
	fmt.Println("second:", rec.Code, rec.Header().Get("Retry-After"))
	close(release)
	select {
	case code := <-done:
		fmt.Println("first:", code)
	case <-time.After(time.Second):
		fmt.Println("timeout")
	}
}
```

```text
second: 503 1
first: 200
```


</details>

## 3. A per-request timeout

**Task:** middleware setting a deadline in the context.

<details>
<summary>Hint</summary>


`context.WithTimeout` and `defer cancel()`.


</details>

<details>
<summary>Solution</summary>


```go
func deadline(d time.Duration) func(http.Handler) http.Handler {
	return func(next http.Handler) http.Handler {
		return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
			ctx, cancel := context.WithTimeout(r.Context(), d)
			defer cancel()
			next.ServeHTTP(w, r.WithContext(ctx))
		})
	}
}
```

The handler is not interrupted by itself: it has to pass the context on and check errors.


</details>

## 4. Metrics per route

**Task:** count requests by the pair "pattern, status".

<details>
<summary>Hint</summary>


Read `r.Pattern` after `next.ServeHTTP`; the wrapper from the module.


</details>

<details>
<summary>Solution</summary>


```go
type key struct {
	route  string
	status int
}

func metrics(counts map[key]int, mu *sync.Mutex, next http.Handler) http.Handler {
	return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		rec := &recorder{ResponseWriter: w}
		next.ServeHTTP(rec, r)
		mu.Lock()
		defer mu.Unlock()
		counts[key{r.Pattern, rec.status}]++
	})
}
```


</details>
