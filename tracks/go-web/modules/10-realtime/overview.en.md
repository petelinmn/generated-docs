---
title: "10 · WebSocket and streaming responses"
lang: en
track: go-web
kind: module
doc: overview
slug: 10-realtime
part: 3
levels: [1, 2, 3, 4]
tags: [go, sse, websocket, streaming, realtime]
versions: "Go 1.27, coder/websocket 1.8"
status: draft
updated: 2026-12-31
---

# 10 · WebSocket and streaming responses

🌐 [Русский](overview.ru.md) · **English**

> An ordinary answer comes as a whole. A streaming one stays open, and the server adds news to it when they appear.

## In short

The module shows an order status in real time: server-sent events (SSE) for a one-way stream and WebSocket for a two-way chat.

## Key ideas

- SSE is an ordinary HTTP answer that does not end; a browser reconnects itself.
- `http.ResponseController` sends what has accumulated and changes the write deadline.
- WebSocket is a permanent two-way connection.
- A slow receiver must not stop the others.
- Several copies of a server are connected by a common channel: Redis, NATS, Kafka.

## Minimal example

```go
package main

import (
	"bufio"
	"context"
	"fmt"
	"net/http"
	"net/http/httptest"
	"strings"
	"sync"
	"time"
)

type Broker struct {
	mu      sync.Mutex
	clients map[chan string]bool
}

func (b *Broker) Subscribe() chan string {
	b.mu.Lock()
	defer b.mu.Unlock()
	client := make(chan string, 8)
	b.clients[client] = true
	return client
}

func (b *Broker) Unsubscribe(client chan string) {
	b.mu.Lock()
	defer b.mu.Unlock()
	delete(b.clients, client)
}

func (b *Broker) Publish(status string) {
	b.mu.Lock()
	defer b.mu.Unlock()
	for client := range b.clients {
		select {
		case client <- status:
		default: // a slow reader must not stop the others
		}
	}
}

func (b *Broker) Len() int {
	b.mu.Lock()
	defer b.mu.Unlock()
	return len(b.clients)
}

func (b *Broker) ServeHTTP(w http.ResponseWriter, r *http.Request) {
	w.Header().Set("Content-Type", "text/event-stream")
	w.Header().Set("Cache-Control", "no-cache")
	stream := http.NewResponseController(w)
	client := b.Subscribe()
	defer b.Unsubscribe(client)
	if err := stream.Flush(); err != nil { // send the headers now
		return
	}

	alive := time.NewTicker(15 * time.Second)
	defer alive.Stop()
	for {
		select {
		case <-r.Context().Done(): // the browser closed the page
			return
		case <-alive.C:
			fmt.Fprint(w, ": ping\n\n")
		case status := <-client:
			fmt.Fprintf(w, "event: status\ndata: %s\n\n", status)
		}
		if err := stream.Flush(); err != nil {
			return
		}
	}
}

func main() {
	broker := &Broker{clients: map[chan string]bool{}}
	server := httptest.NewServer(broker)
	defer server.Close()

	ctx, cancel := context.WithCancel(context.Background())
	request, _ := http.NewRequestWithContext(ctx, "GET", server.URL, nil)
	response, err := http.DefaultClient.Do(request)
	if err != nil {
		panic(err)
	}
	defer response.Body.Close()
	fmt.Println(response.StatusCode, response.Header.Get("Content-Type"), "subscribers:", broker.Len())

	broker.Publish("packed")
	broker.Publish("sent")
	lines := bufio.NewScanner(response.Body)
	for received := 0; received < 2 && lines.Scan(); {
		if data, found := strings.CutPrefix(lines.Text(), "data: "); found {
			fmt.Println("order is", data)
			received++
		}
	}
	cancel()
	time.Sleep(50 * time.Millisecond)
	fmt.Println("subscribers:", broker.Len())
}
```

```text
200 text/event-stream subscribers: 1
order is packed
order is sent
subscribers: 0
```

## When to use it and when not

| Task | Choice |
|---|---|
| an order status, a feed, progress | SSE |
| a chat, a game, joint editing | WebSocket |
| an update once a minute | an ordinary request on a timer |
| communication between servers | gRPC, a queue |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | SSE, WebSocket, a broker, the choice |
| [2. Advanced](advanced.en.md) | the write deadline, wrappers, missed events, several copies |
| [3. Expert](expert.en.md) | protocols, authentication, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-web 10-realtime level 5` |
| 6. Tests | not created yet — `/learn go-web 10-realtime level 6` |

## Related materials

- [Middleware](../03-middleware/overview.en.md)
- [WebSocket and streams in FastAPI](../../../fastapi/modules/11-websockets-and-streaming/overview.en.md)
- [Realtime and RPC](../../../networks/modules/09-realtime-and-rpc/overview.en.md)
