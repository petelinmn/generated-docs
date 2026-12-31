---
title: "Exercises: 10 · WebSocket and streaming responses"
lang: en
track: go-web
kind: module
doc: exercises
slug: 10-realtime
part: 3
tags: [go, sse, websocket, streaming, realtime]
versions: "Go 1.27, coder/websocket 1.8"
status: draft
updated: 2026-12-31
---

# Exercises: 10 · WebSocket and streaming responses

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. An export without accumulation

**Task:** give a thousand orders as one JSON per line without collecting them in memory. What do you do if an error happens in the middle?

<details>
<summary>Hint</summary>


The status 200 has already been sent; what remains is breaking the connection.


</details>

<details>
<summary>Solution</summary>


```go
package main

import (
	"encoding/json"
	"fmt"
	"io"
	"iter"
	"net/http"
	"net/http/httptest"
)

type Order struct {
	ID    int `json:"id"`
	Total int `json:"total"`
}

func orders(count int) iter.Seq2[Order, error] {
	return func(yield func(Order, error) bool) {
		for i := range count {
			if !yield(Order{i + 1, 450}, nil) {
				return
			}
		}
	}
}

func export(w http.ResponseWriter, r *http.Request) {
	w.Header().Set("Content-Type", "application/x-ndjson")
	control := http.NewResponseController(w)
	encoder := json.NewEncoder(w) // adds a line break after every value
	sent := 0
	for order, err := range orders(1000) {
		if err != nil || r.Context().Err() != nil {
			panic(http.ErrAbortHandler) // break the connection: the client must see that the file is incomplete
		}
		if encoder.Encode(order) != nil {
			return
		}
		if sent++; sent%100 == 0 {
			control.Flush()
		}
	}
}

func main() {
	server := httptest.NewServer(http.HandlerFunc(export))
	defer server.Close()
	response, err := http.Get(server.URL)
	if err != nil {
		panic(err)
	}
	defer response.Body.Close()
	decoder := json.NewDecoder(response.Body)
	count, total := 0, 0
	for {
		var order Order
		if err := decoder.Decode(&order); err == io.EOF {
			break
		} else if err != nil {
			panic(err)
		}
		count++
		total += order.Total
	}
	fmt.Println(response.TransferEncoding, count, total)
}
```

```text
[chunked] 1000 450000
```

`panic(http.ErrAbortHandler)` closes the connection without a log record: the client gets a read error and not a "complete" file.


</details>

## 2. Close WebSockets on a stop

**Task:** when the server stops, chat members must receive the code 1001 and reconnect to another copy.

<details>
<summary>Hint</summary>


`Server.RegisterOnShutdown`.


</details>

<details>
<summary>Solution</summary>


Register a function that sends a signal to every member under the mutex. On it the handler calls `connection.Close(websocket.StatusGoingAway, "restart")` and leaves. `Shutdown` does not wait for these connections: wait for them with your own `sync.WaitGroup` and a time limit. A client reconnects after a random pause.


</details>

## 3. Merge events

**Task:** a price changes a hundred times per second, and only the last one matters to a client. How do you change the queue?

<details>
<summary>Solution</summary>


```go
type latest struct {
	mu    sync.Mutex
	price int
	ready chan struct{} // capacity 1: "there is something new"
}

func (l *latest) Set(price int) {
	l.mu.Lock()
	l.price = price
	l.mu.Unlock()
	select {
	case l.ready <- struct{}{}:
	default: // the reader has already been told
	}
}
```

The reader waits for `ready`, then takes the current price. The memory is constant, a slow client simply receives less often.


</details>
