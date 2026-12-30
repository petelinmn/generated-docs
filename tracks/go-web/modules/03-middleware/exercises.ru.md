---
title: "Упражнения: 03 · Middleware"
lang: ru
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

# Упражнения: 03 · Middleware

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Заголовки безопасности

**Задача:** middleware, добавляющий `X-Content-Type-Options: nosniff`.

<details>
<summary>Подсказка</summary>


Заголовок — до вызова `next`.


</details>

<details>
<summary>Решение</summary>


```go
func secure(next http.Handler) http.Handler {
	return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		w.Header().Set("X-Content-Type-Options", "nosniff")
		next.ServeHTTP(w, r)
	})
}
```


</details>

## 2. Ограничение числа запросов

**Задача:** не больше N запросов одновременно, остальным — 503.

<details>
<summary>Подсказка</summary>


Буферизованный канал и `select` с `default`.


</details>

<details>
<summary>Решение</summary>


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

## 3. Таймаут на запрос

**Задача:** middleware, задающий дедлайн в контексте.

<details>
<summary>Подсказка</summary>


`context.WithTimeout` и `defer cancel()`.


</details>

<details>
<summary>Решение</summary>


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

Обработчик не прерывается сам: он должен передавать контекст дальше и проверять ошибки.


</details>

## 4. Метрики по маршрутам

**Задача:** считать запросы по паре «шаблон, статус».

<details>
<summary>Подсказка</summary>


`r.Pattern` читается после `next.ServeHTTP`; обёртка из модуля.


</details>

<details>
<summary>Решение</summary>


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
