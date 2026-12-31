---
title: "08 · HTTP-клиент: продвинутая теория"
lang: ru
track: go-web
kind: module
doc: advanced
slug: 08-http-client
part: 2
tags: [go, http-client, timeouts, retries, connection-pool, ssrf]
versions: "Go 1.27"
status: draft
updated: 2026-12-31
---

# 08 · HTTP-клиент: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Повторы

Повтор удобно вставить в `RoundTripper` — слой между клиентом и сетью:

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"io"
	"math/rand/v2"
	"net/http"
	"net/http/httptest"
	"strconv"
	"time"
)

// Retry repeats safe requests when the server is overloaded or the network failed.
type Retry struct {
	Next     http.RoundTripper
	Attempts int
	Base     time.Duration
}

func (t *Retry) RoundTrip(request *http.Request) (*http.Response, error) {
	repeatable := request.Method == "GET" || request.Method == "HEAD" ||
		request.Method == "PUT" || request.Method == "DELETE" || request.Header.Get("Idempotency-Key") != ""

	for attempt := 1; ; attempt++ {
		current := request.Clone(request.Context())
		if request.GetBody != nil {
			body, err := request.GetBody() // a body is read once, so every attempt gets a new one
			if err != nil {
				return nil, err
			}
			current.Body = body
		}
		response, err := t.Next.RoundTrip(current)
		if !repeatable || attempt == t.Attempts || !temporary(response, err) {
			return response, err
		}
		pause := rand.N(t.Base << attempt) // full jitter: clients do not come back together
		if response != nil {
			if seconds, err := strconv.Atoi(response.Header.Get("Retry-After")); err == nil {
				pause = time.Duration(seconds) * time.Second
			}
			io.Copy(io.Discard, io.LimitReader(response.Body, 4<<10))
			response.Body.Close()
		}
		select {
		case <-time.After(pause):
		case <-request.Context().Done():
			return nil, request.Context().Err()
		}
	}
}

func temporary(response *http.Response, err error) bool {
	if err != nil {
		return !errors.Is(err, context.Canceled) && !errors.Is(err, context.DeadlineExceeded)
	}
	switch response.StatusCode {
	case 429, 502, 503, 504:
		return true
	}
	return false
}

func main() {
	calls := 0
	server := httptest.NewServer(http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		calls++
		if calls < 3 {
			w.WriteHeader(http.StatusServiceUnavailable)
			return
		}
		fmt.Fprint(w, "Sencha")
	}))
	defer server.Close()
	client := &http.Client{
		Timeout:   2 * time.Second,
		Transport: &Retry{Next: http.DefaultTransport, Attempts: 4, Base: 20 * time.Millisecond},
	}

	response, err := client.Get(server.URL)
	if err != nil {
		panic(err)
	}
	fmt.Println("GET:", response.StatusCode, "calls:", calls)
	response.Body.Close()

	calls = 0
	response, err = client.Post(server.URL, "application/json", nil)
	if err != nil {
		panic(err)
	}
	fmt.Println("POST:", response.StatusCode, "calls:", calls)
	response.Body.Close()
}
```

```text
GET: 200 calls: 3
POST: 503 calls: 1
```

- `GET` повторён дважды и получил ответ. `POST` без ключа не повторяется: первый запрос мог создать заказ.
- Пауза растёт вдвое и случайна (**jitter**): иначе все клиенты вернутся одновременно и снова уронят сервер.
- `Retry-After` важнее своей паузы.
- `Timeout` клиента ограничивает все попытки вместе.
- Число попыток мало. Если повторяют на каждом уровне из трёх, один запрос превращается в 4³ = 64.

## Размер пула

```go
package main

import (
	"fmt"
	"io"
	"net/http"
	"net/http/httptest"
	"net/http/httptrace"
	"sync"
	"sync/atomic"
	"time"
)

func fresh(url string, transport *http.Transport) (total int64) {
	var opened atomic.Int64
	client := &http.Client{Transport: transport}
	defer client.CloseIdleConnections()
	trace := &httptrace.ClientTrace{GotConn: func(i httptrace.GotConnInfo) {
		if !i.Reused {
			opened.Add(1)
		}
	}}
	for range 5 { // five waves of twenty parallel requests
		var group sync.WaitGroup
		for range 20 {
			group.Go(func() {
				request, _ := http.NewRequest("GET", url, nil)
				response, err := client.Do(request.WithContext(httptrace.WithClientTrace(request.Context(), trace)))
				if err != nil {
					panic(err)
				}
				io.Copy(io.Discard, response.Body)
				response.Body.Close()
			})
		}
		group.Wait()
		time.Sleep(20 * time.Millisecond)
	}
	return opened.Load()
}

func main() {
	server := httptest.NewServer(http.HandlerFunc(func(w http.ResponseWriter, _ *http.Request) {
		time.Sleep(20 * time.Millisecond)
		fmt.Fprint(w, "ok")
	}))
	defer server.Close()

	usual := http.DefaultTransport.(*http.Transport).Clone()
	fmt.Println("MaxIdleConnsPerHost 2: ", fresh(server.URL, usual) > 60, "(more than 60 of 100 requests opened a connection)")
	tuned := http.DefaultTransport.(*http.Transport).Clone()
	tuned.MaxIdleConnsPerHost = 20
	fmt.Println("MaxIdleConnsPerHost 20:", fresh(server.URL, tuned), "connections")
}
```

```text
MaxIdleConnsPerHost 2:  true (more than 60 of 100 requests opened a connection)
MaxIdleConnsPerHost 20: 20 connections
```

По умолчанию хранятся всего **две** свободные линии на адрес. При двадцати одновременных вызовах остальные закрываются и открываются заново. Поднимите `MaxIdleConnsPerHost` до обычной параллельности, а `MaxConnsPerHost` ограничит общее число.

Транспорт копируют из стандартного (`Clone`): там уже есть таймауты соединения, прокси и HTTP/2.

| Поле `Transport` | По умолчанию | Смысл |
|---|---|---|
| `DialContext` | 30 с | установка TCP |
| `TLSHandshakeTimeout` | 10 с | рукопожатие |
| `ResponseHeaderTimeout` | нет | ожидание первого байта ответа |
| `IdleConnTimeout` | 90 с | жизнь свободной линии |
| `MaxIdleConns` | 100 | свободных линий всего |
| `MaxIdleConnsPerHost` | 2 | на один адрес |
| `MaxConnsPerHost` | без предела | всех линий на адрес |

## Связанные материалы

- [Middleware](../03-middleware/overview.ru.md)
- [Контракт и OpenAPI](../07-openapi/overview.ru.md)
- [HTTP-клиент в Rust](../../../rust-web/modules/08-http-client/overview.ru.md)

## Источники

- [net/http: Transport](https://pkg.go.dev/net/http#Transport)
- [Exponential backoff and jitter](https://aws.amazon.com/blogs/architecture/exponential-backoff-and-jitter/)
