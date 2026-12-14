---
title: "12 · HTTP-сервисы: базовая теория"
lang: ru
track: golang
kind: module
doc: basics
slug: 12-http-services
part: 2
tags: [golang, http, rest-api, middleware, graceful-shutdown]
versions: "Go 1.27; net/http"
status: draft
updated: 2026-12-08
---

# 12 · HTTP-сервисы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Сервер и клиент.

## Маршруты

Шаблон `ServeMux` включает метод и параметры пути. В примерах `call` — помощник, вызывающий обработчик без сети через `httptest`.

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
	"strings"
)

func main() {
	mux := http.NewServeMux()
	mux.HandleFunc("GET /users/{id}", func(w http.ResponseWriter, r *http.Request) {
		fmt.Fprintf(w, "user %s", r.PathValue("id"))
	})
	mux.HandleFunc("GET /users/me", func(w http.ResponseWriter, r *http.Request) {
		fmt.Fprint(w, "that is you") // the more specific pattern wins
	})
	mux.HandleFunc("GET /files/{path...}", func(w http.ResponseWriter, r *http.Request) {
		fmt.Fprint(w, r.PathValue("path"))
	})

	call(mux, "GET", "/users/42", "")
	call(mux, "GET", "/users/me", "")
	call(mux, "GET", "/files/a/b.txt", "")
	call(mux, "DELETE", "/users/42", "")
	call(mux, "GET", "/nothing", "")
}

// call sends a request to the handler without a network.
func call(h http.Handler, method, path, body string) {
	rec := httptest.NewRecorder()
	h.ServeHTTP(rec, httptest.NewRequest(method, path, strings.NewReader(body)))
	fmt.Printf("%s %s -> %d %s\n", method, path, rec.Code, strings.TrimSpace(rec.Body.String()))
}
```

```text
GET /users/42 -> 200 user 42
GET /users/me -> 200 that is you
GET /files/a/b.txt -> 200 a/b.txt
DELETE /users/42 -> 405 Method Not Allowed
GET /nothing -> 404 404 page not found
```

Неподходящий метод даёт 405, неизвестный путь — 404.

## JSON API

```go
package main

import (
	"encoding/json"
	"errors"
	"fmt"
	"net/http"
	"net/http/httptest"
	"strings"
)

type CreateUser struct {
	Name string `json:"name"`
}

func writeJSON(w http.ResponseWriter, status int, v any) {
	w.Header().Set("Content-Type", "application/json") // before WriteHeader
	w.WriteHeader(status)
	json.NewEncoder(w).Encode(v)
}

func create(w http.ResponseWriter, r *http.Request) {
	dec := json.NewDecoder(http.MaxBytesReader(w, r.Body, 64))
	dec.DisallowUnknownFields()
	var in CreateUser
	if err := dec.Decode(&in); err != nil {
		var tooBig *http.MaxBytesError
		if errors.As(err, &tooBig) {
			writeJSON(w, http.StatusRequestEntityTooLarge, map[string]string{"error": "body too large"})
			return
		}
		writeJSON(w, http.StatusBadRequest, map[string]string{"error": "invalid JSON"})
		return // forgetting this return is a classic bug
	}
	if in.Name == "" {
		writeJSON(w, http.StatusUnprocessableEntity, map[string]string{"error": "name is required"})
		return
	}
	writeJSON(w, http.StatusCreated, in)
}

func main() {
	h := http.HandlerFunc(create)
	call(h, "POST", "/users", `{"name":"Ann"}`)
	call(h, "POST", "/users", `{"name":""}`)
	call(h, "POST", "/users", `{"nme":"x"}`)
	call(h, "POST", "/users", `{"name":"`+strings.Repeat("a", 100)+`"}`)
}

// call sends a request to the handler without a network.
func call(h http.Handler, method, path, body string) {
	rec := httptest.NewRecorder()
	h.ServeHTTP(rec, httptest.NewRequest(method, path, strings.NewReader(body)))
	fmt.Printf("%s %s -> %d %s\n", method, path, rec.Code, strings.TrimSpace(rec.Body.String()))
}
```

```text
POST /users -> 201 {"name":"Ann"}
POST /users -> 422 {"error":"name is required"}
POST /users -> 400 {"error":"invalid JSON"}
POST /users -> 413 {"error":"body too large"}
```

## Клиент

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"io"
	"net"
	"net/http"
	"net/http/httptest"
	"time"
)

func main() {
	server := httptest.NewServer(http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		if r.URL.Path == "/slow" {
			time.Sleep(300 * time.Millisecond)
		}
		if r.URL.Path == "/missing" {
			http.NotFound(w, r)
			return
		}
		fmt.Fprint(w, "ok")
	}))
	defer server.Close()

	client := &http.Client{Timeout: 100 * time.Millisecond} // the default client has no timeout
	for _, path := range []string{"/fast", "/missing", "/slow"} {
		res, err := client.Get(server.URL + path)
		if err != nil {
			var netErr net.Error
			fmt.Println(path, "error, timeout:", errors.As(err, &netErr) && netErr.Timeout())
			continue
		}
		body, _ := io.ReadAll(res.Body)
		res.Body.Close()
		fmt.Printf("%s %d %q\n", path, res.StatusCode, body) // 404 is not an error
	}

	ctx, cancel := context.WithTimeout(context.Background(), 20*time.Millisecond)
	defer cancel()
	req, _ := http.NewRequestWithContext(ctx, "GET", server.URL+"/slow", nil)
	_, err := http.DefaultClient.Do(req)
	fmt.Println("context:", errors.Is(err, context.DeadlineExceeded))
}
```

```text
/fast 200 "ok"
/missing 404 "404 page not found\n"
/slow error, timeout: true
context: true
```

Тело ответа всегда закрывайте и дочитывайте: тогда соединение переиспользуется. Клиент и его транспорт создают один раз и разделяют между горутинами.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [10 · Синхронизация и context](../../modules/10-synchronization-and-context/overview.ru.md)
- [11 · Ввод-вывод и кодирование](../../modules/11-io-and-encoding/overview.ru.md)
- [Проектирование API](../../../system-design/modules/05-api-design/overview.ru.md)
- [Minimal API в ASP.NET Core](../../../csharp/modules/14-aspnet-core-minimal-api/overview.ru.md)
- [FastAPI](../../../python/modules/19-web-fastapi/overview.ru.md)

## Источники

- [net/http](https://pkg.go.dev/net/http)
- [Routing enhancements](https://go.dev/blog/routing-enhancements)
- [httptest](https://pkg.go.dev/net/http/httptest)
- [Server.Shutdown](https://pkg.go.dev/net/http#Server.Shutdown)
- [CrossOriginProtection](https://pkg.go.dev/net/http#CrossOriginProtection)
- [Go 1.25 release notes](https://go.dev/doc/go1.25)
