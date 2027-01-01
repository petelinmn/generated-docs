---
title: "10 · WebSocket and streaming responses: basics"
lang: en
track: go-web
kind: module
doc: basics
slug: 10-realtime
part: 3
tags: [go, sse, websocket, streaming, realtime]
versions: "Go 1.27, coder/websocket 1.8"
status: draft
updated: 2026-12-31
---

# 10 · WebSocket and streaming responses: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 01](../01-net-http/basics.en.md), [channels and context](../../../golang/modules/10-synchronization-and-context/basics.en.md) · **Time:** ~1 h

## What this module is about

A customer refreshes the page every five seconds: "has it been sent yet?" A thousand such customers are two hundred requests per second, almost all with the answer "no". It is better if the server says itself when something changes. By the end of the module the reader can:

- send events through SSE;
- hold a conversation through WebSocket;
- choose between them.

## Model: a radio and a telephone

**SSE** (server-sent events) is a radio: the station speaks, the listener listens. If the signal is lost, the receiver catches the wave again itself. **WebSocket** is a telephone: both speak, but the line has to be held, and after a break you call again yourself.

In the middle is a **broker**: a dispatcher who knows all listeners and hands the news out to them. Every listener has a box of their own, a buffered channel.

```mermaid
flowchart LR
  O[order changed] --> B[broker]
  B --> A1[channel of anna] --> R1[open response]
  B --> A2[channel of boris] --> R2[open response]
```

## Setup

SSE is in the standard library. For WebSocket:

```bash
go get github.com/coder/websocket
```

## Server events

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

Walkthrough:

- The format is text: `event:`, `data:` and an empty line at the end of every event.
- `Flush` sends what has accumulated. Without it events would lie in the buffer until it fills up.
- `r.Context().Done()` fires when the browser has closed the page: the subscription is deleted, zero subscribers remain in the output.
- The line `: ping` is a comment. It does not let intermediaries close a silent connection.
- The `select` with `default` in `Publish` does not wait for a slow listener: the event is lost for them, the others do not suffer.

Three lines are enough in a browser:

```js
const events = new EventSource("/orders/7/events");
events.addEventListener("status", e => show(e.data));
events.onerror = () => console.log("the browser reconnects itself");
```

## WebSocket

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"log"
	"net/http"
	"net/http/httptest"
	"sync"
	"time"

	"github.com/coder/websocket"
	"github.com/coder/websocket/wsjson"
)

type Message struct {
	From string `json:"from"`
	Text string `json:"text"`
}

type Chat struct {
	mu      sync.Mutex
	members map[*member]bool
}

type member struct {
	queue chan Message
	drop  context.CancelFunc
}

func (c *Chat) send(message Message) {
	c.mu.Lock()
	defer c.mu.Unlock()
	for m := range c.members {
		select {
		case m.queue <- message:
		default:
			m.drop() // the queue is full: this connection is too slow
		}
	}
}

func (c *Chat) ServeHTTP(w http.ResponseWriter, r *http.Request) {
	connection, err := websocket.Accept(w, r, nil)
	if err != nil {
		return // Accept has already answered
	}
	defer connection.CloseNow()
	connection.SetReadLimit(4 << 10)

	ctx, cancel := context.WithCancel(r.Context())
	defer cancel()
	m := &member{queue: make(chan Message, 16), drop: cancel}
	c.mu.Lock()
	c.members[m] = true
	c.mu.Unlock()
	defer func() {
		c.mu.Lock()
		delete(c.members, m)
		c.mu.Unlock()
	}()

	go func() { // the only writer of this connection
		defer cancel()
		for {
			select {
			case <-ctx.Done():
				return
			case message := <-m.queue:
				limited, stop := context.WithTimeout(ctx, 5*time.Second)
				err := wsjson.Write(limited, connection, message)
				stop()
				if err != nil {
					return
				}
			}
		}
	}()

	for {
		var message Message
		if err := wsjson.Read(ctx, connection, &message); err != nil {
			return
		}
		message.From = r.URL.Query().Get("name")
		c.send(message)
	}
}

func main() {
	chat := &Chat{members: map[*member]bool{}}
	server := httptest.NewServer(chat)
	defer server.Close()
	ctx, cancel := context.WithTimeout(context.Background(), 5*time.Second)
	defer cancel()

	join := func(name string) *websocket.Conn {
		connection, _, err := websocket.Dial(ctx, server.URL+"?name="+name, nil)
		if err != nil {
			log.Fatal(err)
		}
		return connection
	}
	anna, boris := join("anna"), join("boris")
	time.Sleep(50 * time.Millisecond)
	if err := wsjson.Write(ctx, anna, Message{Text: "is Sencha in stock?"}); err != nil {
		log.Fatal(err)
	}
	var got Message
	if err := wsjson.Read(ctx, boris, &got); err != nil {
		log.Fatal(err)
	}
	fmt.Printf("boris received from %s: %s\n", got.From, got.Text)

	fmt.Println("close:", anna.Close(websocket.StatusNormalClosure, "bye"))
	boris.Close(websocket.StatusNormalClosure, "")

	_, response, err := websocket.Dial(ctx, server.URL, &websocket.DialOptions{
		HTTPHeader: http.Header{"Origin": {"https://evil.example"}},
	})
	fmt.Println("a page of another site:", response.StatusCode, err != nil)

	carol := join("carol")
	big := make([]byte, 5<<10)
	carol.Write(ctx, websocket.MessageText, big)
	_, _, err = carol.Read(ctx)
	var closed websocket.CloseError
	errors.As(err, &closed)
	fmt.Println("too large a message:", closed.Code)
}
```

```text
boris received from anna: is Sencha in stock?
close: <nil>
a page of another site: 403 true
too large a message: StatusMessageTooBig
```

Walkthrough:

- `websocket.Accept` turns an HTTP request into a permanent connection.
- The main goroutine reads, a separate one writes from its own queue. So slow writing does not disturb reading.
- If the queue overflows, the member is disconnected: they reconnect and load the history.
- A page of another site got 403: `Accept` compares the `Origin` header. CORS does not apply to WebSocket, so the check is mandatory.
- `SetReadLimit` closed the connection with the code "message too big".

## When to use

| Criterion | Polling on a timer | SSE | WebSocket |
|---|---|---|---|
| direction | question–answer | from the server | both |
| reconnecting | not needed | by itself | your own |
| proxies and HTTP/2 | ordinary | ordinary | support is needed |
| data | any | text | text and bytes |
| complexity | small | small | noticeable |

## Try it yourself

<details>
<summary>Remove `stream.Flush()` after writing an event.</summary>


The client hangs on reading: the events stayed in the server's buffer.


</details>

<details>
<summary>Publish 20 events in a row before the client starts reading.</summary>


Some may be lost: the channel holds 8. For an order status this is tolerable if every event contains the full state.


</details>

## Beginner mistakes

- ❌ Sending into a listener's channel without `default` → ✅ skip or disconnect a slow one.
- ❌ Not deleting a subscription → ✅ `defer Unsubscribe`.
- ❌ Writing into a WebSocket from many places without order → ✅ one queue per connection.
- ❌ WebSocket "for the future" → ✅ SSE if only the server speaks.

## Summary

- SSE is an open HTTP answer with simple text.
- WebSocket is needed for a two-way conversation.
- Every listener has their own queue and their own right to be disconnected.

**Next:** open connections and load make you think about overload and stopping: [module 11](../11-reliability/overview.en.md).

## Related materials

- [Middleware](../03-middleware/overview.en.md)
- [WebSocket and streams in FastAPI](../../../fastapi/modules/11-websockets-and-streaming/overview.en.md)
- [Realtime and RPC](../../../networks/modules/09-realtime-and-rpc/overview.en.md)

## Sources

- [WHATWG: Server-sent events](https://html.spec.whatwg.org/multipage/server-sent-events.html)
- [coder/websocket](https://pkg.go.dev/github.com/coder/websocket)
