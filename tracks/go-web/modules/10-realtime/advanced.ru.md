---
title: "10 · WebSocket и потоковые ответы: продвинутая теория"
lang: ru
track: go-web
kind: module
doc: advanced
slug: 10-realtime
part: 3
tags: [go, sse, websocket, streaming, realtime]
versions: "Go 1.27, coder/websocket 1.8"
status: draft
updated: 2026-12-31
---

# 10 · WebSocket и потоковые ответы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md), [middleware](../03-middleware/basics.ru.md) · **Время:** ~1 ч

## Таймаут записи и потоки

`WriteTimeout` сервера ограничивает весь ответ. Поток он оборвёт:

```go
package main

import (
	"fmt"
	"io"
	"net/http"
	"net/http/httptest"
	"time"
)

func stream(extend bool) http.HandlerFunc {
	return func(w http.ResponseWriter, r *http.Request) {
		control := http.NewResponseController(w)
		for i := range 5 {
			if extend {
				control.SetWriteDeadline(time.Now().Add(100 * time.Millisecond))
			}
			fmt.Fprint(w, i, " ")
			if err := control.Flush(); err != nil {
				return
			}
			time.Sleep(50 * time.Millisecond)
		}
	}
}

func main() {
	mux := http.NewServeMux()
	mux.Handle("/usual", stream(false))
	mux.Handle("/extended", stream(true))
	server := httptest.NewUnstartedServer(mux)
	server.Config.WriteTimeout = 120 * time.Millisecond
	server.Start()
	defer server.Close()

	for _, path := range []string{"/usual", "/extended"} {
		response, err := http.Get(server.URL + path)
		if err != nil {
			panic(err)
		}
		body, err := io.ReadAll(response.Body)
		response.Body.Close()
		fmt.Printf("%s %q %v\n", path, body, err)
	}
}
```

```text
/usual "0 1 2 " unexpected EOF
/extended "0 1 2 3 4 " <nil>
```

`SetWriteDeadline` перед каждой записью даёт новый срок: зависший клиент отключится, а живой поток продолжится. Отключать таймаут всему серверу не нужно.

## Обёртка, которая прячет `Flush`

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
)

type counter struct {
	http.ResponseWriter
	bytes int
}

func (c *counter) Write(p []byte) (int, error) {
	n, err := c.ResponseWriter.Write(p)
	c.bytes += n
	return n, err
}

type honest struct{ *counter }

func (h honest) Unwrap() http.ResponseWriter { return h.ResponseWriter }

func main() {
	w := httptest.NewRecorder()
	hidden := &counter{ResponseWriter: w}

	_, direct := any(hidden).(http.Flusher)
	fmt.Println("type assertion:", direct)
	fmt.Println("without Unwrap:", http.NewResponseController(hidden).Flush())
	fmt.Println("with Unwrap:   ", http.NewResponseController(honest{hidden}).Flush())
}
```

```text
type assertion: false
without Unwrap: feature not supported
with Unwrap:    <nil>
```

Middleware для журнала часто оборачивает `ResponseWriter`. Встроенный интерфейс не показывает методов `Flush` и `Hijack`, и потоки перестают работать. Метод `Unwrap` возвращает их `ResponseController`.

## Пропущенные события

При переподключении браузер присылает `Last-Event-ID` — номер последнего полученного события:

```go
package main

import (
	"fmt"
	"io"
	"net/http"
	"net/http/httptest"
	"strconv"
	"strings"
	"sync"
)

type Event struct {
	ID   int
	Data string
}

// Log keeps the latest events, so that a returning client loses nothing.
type Log struct {
	mu     sync.Mutex
	last   int
	events []Event
	keep   int
}

func (l *Log) Add(data string) {
	l.mu.Lock()
	defer l.mu.Unlock()
	l.last++
	l.events = append(l.events, Event{l.last, data})
	if len(l.events) > l.keep {
		l.events = l.events[len(l.events)-l.keep:]
	}
}

// After returns missed events; complete is false when some of them are already gone.
func (l *Log) After(id int) (missed []Event, complete bool) {
	l.mu.Lock()
	defer l.mu.Unlock()
	for _, event := range l.events {
		if event.ID > id {
			missed = append(missed, event)
		}
	}
	return missed, len(l.events) == 0 || l.events[0].ID <= id+1
}

func (l *Log) ServeHTTP(w http.ResponseWriter, r *http.Request) {
	w.Header().Set("Content-Type", "text/event-stream")
	last, _ := strconv.Atoi(r.Header.Get("Last-Event-ID"))
	missed, complete := l.After(last)
	if !complete {
		fmt.Fprint(w, "event: reload\ndata: {}\n\n")
	}
	for _, event := range missed {
		fmt.Fprintf(w, "id: %d\ndata: %s\n\n", event.ID, event.Data)
	}
}

func main() {
	log := &Log{keep: 3}
	for _, status := range []string{"accepted", "paid", "packed", "sent", "delivered"} {
		log.Add(status)
	}
	for _, id := range []string{"3", "1"} {
		w := httptest.NewRecorder()
		r := httptest.NewRequest("GET", "/events", nil)
		r.Header.Set("Last-Event-ID", id)
		log.ServeHTTP(w, r)
		body, _ := io.ReadAll(w.Body)
		fmt.Printf("after %s: %s\n", id, strings.ReplaceAll(strings.TrimSpace(string(body)), "\n", " | "))
	}
}
```

```text
after 3: id: 4 | data: sent |  | id: 5 | data: delivered
after 1: event: reload | data: {} |  | id: 3 | data: packed |  | id: 4 | data: sent |  | id: 5 | data: delivered
```

После третьего события отправлены только четвёртое и пятое. Клиент с номером 1 отстал слишком далеко: второе событие уже удалено, поэтому сервер просит загрузить состояние заново. Молча отдать неполную историю было бы хуже.

## Несколько копий сервера

Покупатель подключён к копии A, а заказ изменила копия B. Копии публикуют события в общий канал ([Redis Pub/Sub](../../../redis/overview.ru.md), NATS, [Kafka](../../../kafka/overview.ru.md)), и каждая раздаёт их своим слушателям.

## Связанные материалы

- [Middleware](../03-middleware/overview.ru.md)
- [WebSocket и потоки в FastAPI](../../../fastapi/modules/11-websockets-and-streaming/overview.ru.md)
- [Реальное время и RPC](../../../networks/modules/09-realtime-and-rpc/overview.ru.md)

## Источники

- [net/http: ResponseController](https://pkg.go.dev/net/http#ResponseController)
- [MDN: Using server-sent events](https://developer.mozilla.org/en-US/docs/Web/API/Server-sent_events/Using_server-sent_events)
