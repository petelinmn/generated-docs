---
title: "Упражнения: 12 · HTTP-сервисы"
lang: ru
track: golang
kind: module
doc: exercises
slug: 12-http-services
part: 2
tags: [golang, http, rest-api, middleware, graceful-shutdown]
versions: "Go 1.27; net/http"
status: draft
updated: 2026-12-07
---

# Упражнения: 12 · HTTP-сервисы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Счётчик посещений

**Задача:** обработчик `POST /visits/{page}` увеличивает счётчик и возвращает его.

**Ожидаемый результат:** Ответы `1`, `2`, `1`.

<details><summary>Подсказка</summary>

`map` под мьютексом.

</details>

<details><summary>Решение</summary>

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
	"strings"
	"sync"
)

func main() {
	var mu sync.Mutex
	visits := map[string]int{}
	mux := http.NewServeMux()
	mux.HandleFunc("POST /visits/{page}", func(w http.ResponseWriter, r *http.Request) {
		mu.Lock()
		defer mu.Unlock()
		visits[r.PathValue("page")]++
		fmt.Fprint(w, visits[r.PathValue("page")])
	})
	call(mux, "POST", "/visits/home", "")
	call(mux, "POST", "/visits/home", "")
	call(mux, "POST", "/visits/about", "")
}

// call sends a request to the handler without a network.
func call(h http.Handler, method, path, body string) {
	rec := httptest.NewRecorder()
	h.ServeHTTP(rec, httptest.NewRequest(method, path, strings.NewReader(body)))
	fmt.Printf("%s %s -> %d %s\n", method, path, rec.Code, strings.TrimSpace(rec.Body.String()))
}
```

```text
POST /visits/home -> 200 1
POST /visits/home -> 200 2
POST /visits/about -> 200 1
```

</details>

## 2. Идентификатор запроса

**Задача:** middleware кладёт идентификатор из заголовка (или `none`) в контекст, обработчик его выводит.

**Ожидаемый результат:** `abc` и `none`.

<details><summary>Подсказка</summary>

Ключ своего неэкспортируемого типа и `r.WithContext`.

</details>

<details><summary>Решение</summary>

```go
package main

import (
	"cmp"
	"context"
	"fmt"
	"net/http"
	"net/http/httptest"
)

type requestID struct{}

func withID(next http.Handler) http.Handler {
	return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		id := cmp.Or(r.Header.Get("X-Request-ID"), "none")
		next.ServeHTTP(w, r.WithContext(context.WithValue(r.Context(), requestID{}, id)))
	})
}

func main() {
	h := withID(http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		fmt.Println(r.Context().Value(requestID{}))
	}))
	req := httptest.NewRequest("GET", "/", nil)
	req.Header.Set("X-Request-ID", "abc")
	h.ServeHTTP(httptest.NewRecorder(), req)
	h.ServeHTTP(httptest.NewRecorder(), httptest.NewRequest("GET", "/", nil))
}
```

```text
abc
none
```

</details>

## 3. Повтор запроса

**Задача:** клиент повторяет `GET` при ответах 503 до трёх раз.

**Ожидаемый результат:** `200 after 3 attempts`.

<details><summary>Подсказка</summary>

Закрывайте тело перед повтором.

</details>

<details><summary>Решение</summary>

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
	"sync/atomic"
	"time"
)

func main() {
	var calls atomic.Int32
	server := httptest.NewServer(http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		if calls.Add(1) < 3 {
			w.WriteHeader(http.StatusServiceUnavailable)
		}
	}))
	defer server.Close()

	for attempt := 1; attempt <= 3; attempt++ {
		res, err := http.Get(server.URL)
		if err != nil {
			panic(err)
		}
		res.Body.Close()
		if res.StatusCode != http.StatusServiceUnavailable {
			fmt.Println(res.StatusCode, "after", attempt, "attempts")
			return
		}
		time.Sleep(time.Duration(attempt) * 10 * time.Millisecond)
	}
	fmt.Println("gave up")
}
```

```text
200 after 3 attempts
```

</details>
