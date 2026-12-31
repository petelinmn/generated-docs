---
title: "10 · WebSocket и потоковые ответы"
lang: ru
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

# 10 · WebSocket и потоковые ответы

🌐 **Русский** · [English](overview.en.md)

> Обычный ответ приходит целиком. Потоковый остаётся открытым, и сервер дописывает в него новости, когда они появляются.

## Коротко

Модуль показывает статус заказа в реальном времени: серверные события (SSE) для потока в одну сторону и WebSocket для чата в обе.

## Ключевые идеи

- SSE — обычный ответ HTTP, который не заканчивается; браузер переподключается сам.
- `http.ResponseController` отправляет накопленное и меняет срок записи.
- WebSocket — постоянное соединение в обе стороны.
- Медленный получатель не должен останавливать остальных.
- Несколько копий сервера связывает общий канал: Redis, NATS, Kafka.

## Минимальный пример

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

## Когда использовать и когда нет

| Задача | Выбор |
|---|---|
| статус заказа, лента, прогресс | SSE |
| чат, игра, совместное редактирование | WebSocket |
| обновление раз в минуту | обычный запрос по таймеру |
| связь между серверами | gRPC, очередь |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | SSE, WebSocket, брокер, выбор |
| [2. Продвинутая теория](advanced.ru.md) | срок записи, обёртки, пропущенные события, несколько копий |
| [3. Экспертная теория](expert.ru.md) | протоколы, аутентификация, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-web 10-realtime level 5` |
| 6. Тесты | пока не создан — `/learn go-web 10-realtime level 6` |

## Связанные материалы

- [Middleware](../03-middleware/overview.ru.md)
- [WebSocket и потоки в FastAPI](../../../fastapi/modules/11-websockets-and-streaming/overview.ru.md)
- [Реальное время и RPC](../../../networks/modules/09-realtime-and-rpc/overview.ru.md)
