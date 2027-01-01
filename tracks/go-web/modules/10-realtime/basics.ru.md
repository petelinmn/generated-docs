---
title: "10 · WebSocket и потоковые ответы: базовая теория"
lang: ru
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

# 10 · WebSocket и потоковые ответы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 01](../01-net-http/basics.ru.md), [каналы и context](../../../golang/modules/10-synchronization-and-context/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Покупатель обновляет страницу каждые пять секунд: «уже отправили?» Тысяча таких покупателей — двести запросов в секунду, почти все с ответом «нет». Лучше, если сервер сам скажет, когда что-то изменится. К концу модуля читатель умеет:

- отправлять события через SSE;
- вести разговор через WebSocket;
- выбрать между ними.

## Модель: радио и телефон

**SSE** (server-sent events) — радио: станция говорит, слушатель слушает. Пропал сигнал — приёмник сам ловит волну снова. **WebSocket** — телефон: говорят оба, но линию нужно держать, а после обрыва перезванивать самому.

Посередине — **брокер** (broker): диспетчер, который знает всех слушателей и раздаёт им новость. У каждого слушателя свой ящик — буферизованный канал.

```mermaid
flowchart LR
  O[order changed] --> B[broker]
  B --> A1[channel of anna] --> R1[open response]
  B --> A2[channel of boris] --> R2[open response]
```

## Подготовка

SSE есть в стандартной библиотеке. Для WebSocket:

```bash
go get github.com/coder/websocket
```

## События сервера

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

Разбор:

- Формат — текст: `event:`, `data:` и пустая строка в конце каждого события.
- `Flush` отправляет накопленное. Без него события лежали бы в буфере, пока он не заполнится.
- `r.Context().Done()` срабатывает, когда браузер закрыл страницу: подписка удаляется, в выводе остаётся ноль подписчиков.
- Строка `: ping` — комментарий. Она не даёт посредникам закрыть молчащее соединение.
- `select` с `default` в `Publish` не ждёт медленного слушателя: событие для него пропадает, остальные не страдают.

В браузере хватает трёх строк:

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

Разбор:

- `websocket.Accept` превращает запрос HTTP в постоянное соединение.
- Читает основная горутина, пишет одна отдельная — из своей очереди. Так медленная запись не мешает чтению.
- Очередь переполнилась — участника отключают: он переподключится и загрузит историю.
- Страница чужого сайта получила 403: `Accept` сверяет заголовок `Origin`. CORS на WebSocket не действует, поэтому проверка обязательна.
- `SetReadLimit` закрыл соединение с кодом «слишком большое сообщение».

## Когда использовать

| Критерий | Опрос по таймеру | SSE | WebSocket |
|---|---|---|---|
| направление | вопрос–ответ | от сервера | оба |
| переподключение | не нужно | само | своё |
| прокси и HTTP/2 | обычные | обычные | нужна поддержка |
| данные | любые | текст | текст и байты |
| сложность | мала | мала | заметна |

## Попробуйте сами

<details>
<summary>Удалите `stream.Flush()` после записи события.</summary>


Клиент зависнет на чтении: события остались в буфере сервера.


</details>

<details>
<summary>Опубликуйте 20 событий подряд до того, как клиент начнёт читать.</summary>


Часть может пропасть: канал вмещает 8. Для статуса заказа это терпимо, если каждое событие содержит полное состояние.


</details>

## Ошибки новичка

- ❌ Слать в канал слушателя без `default` → ✅ пропустить или отключить медленного.
- ❌ Не удалять подписку → ✅ `defer Unsubscribe`.
- ❌ Писать в WebSocket из многих мест без порядка → ✅ одна очередь на соединение.
- ❌ WebSocket «на вырост» → ✅ SSE, если говорит только сервер.

## Итоги

- SSE — открытый ответ HTTP с простым текстом.
- WebSocket нужен для разговора в обе стороны.
- У каждого слушателя своя очередь и своё право быть отключённым.

**Дальше:** открытые соединения и нагрузка заставляют думать, что будет при перегрузке и остановке, — [модуль 11](../11-reliability/overview.ru.md).

## Связанные материалы

- [Middleware](../03-middleware/overview.ru.md)
- [WebSocket и потоки в FastAPI](../../../fastapi/modules/11-websockets-and-streaming/overview.ru.md)
- [Реальное время и RPC](../../../networks/modules/09-realtime-and-rpc/overview.ru.md)

## Источники

- [WHATWG: Server-sent events](https://html.spec.whatwg.org/multipage/server-sent-events.html)
- [coder/websocket](https://pkg.go.dev/github.com/coder/websocket)
