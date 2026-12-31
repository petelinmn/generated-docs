---
title: "10 · WebSocket and streaming responses: advanced"
lang: en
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

# 10 · WebSocket and streaming responses: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md), [middleware](../03-middleware/basics.en.md) · **Time:** ~1 h

## The write timeout and streams

The `WriteTimeout` of the server limits the whole answer. It breaks a stream:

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

`SetWriteDeadline` before every write gives a new deadline: a hung client is disconnected and a live stream goes on. There is no need to turn the timeout off for the whole server.

## A wrapper that hides `Flush`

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

Logging middleware often wraps the `ResponseWriter`. An embedded interface does not show the methods `Flush` and `Hijack`, and streams stop working. The method `Unwrap` returns them to `ResponseController`.

## Missed events

On reconnecting a browser sends `Last-Event-ID`, the number of the last event received:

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

After the third event only the fourth and fifth were sent. The client with the number 1 lagged too far behind: the second event has already been deleted, so the server asks to load the state again. Silently giving an incomplete history would be worse.

## Several copies of a server

A customer is connected to the copy A, and the order was changed by the copy B. The copies publish events into a common channel ([Redis Pub/Sub](../../../redis/overview.en.md), NATS, [Kafka](../../../kafka/overview.en.md)), and each hands them out to its own listeners.

## Related materials

- [Middleware](../03-middleware/overview.en.md)
- [WebSocket and streams in FastAPI](../../../fastapi/modules/11-websockets-and-streaming/overview.en.md)
- [Realtime and RPC](../../../networks/modules/09-realtime-and-rpc/overview.en.md)

## Sources

- [net/http: ResponseController](https://pkg.go.dev/net/http#ResponseController)
- [MDN: Using server-sent events](https://developer.mozilla.org/en-US/docs/Web/API/Server-sent_events/Using_server-sent_events)
