---
title: "Упражнения: 10 · WebSocket и потоковые ответы"
lang: ru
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

# Упражнения: 10 · WebSocket и потоковые ответы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Выгрузка без накопления

**Задача:** отдайте тысячу заказов по одному JSON на строку, не собирая их в памяти. Что делать, если ошибка случилась посередине?

<details>
<summary>Подсказка</summary>


Статус 200 уже отправлен; остаётся оборвать соединение.


</details>

<details>
<summary>Решение</summary>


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

`panic(http.ErrAbortHandler)` закрывает соединение без записи в журнал: клиент получит ошибку чтения, а не «полный» файл.


</details>

## 2. Закрыть WebSocket при остановке

**Задача:** при остановке сервера участники чата должны получить код 1001 и переподключиться к другой копии.

<details>
<summary>Подсказка</summary>


`Server.RegisterOnShutdown`.


</details>

<details>
<summary>Решение</summary>


Зарегистрировать функцию, которая под мьютексом отправляет каждому участнику сигнал. Обработчик по нему вызывает `connection.Close(websocket.StatusGoingAway, "restart")` и выходит. `Shutdown` эти соединения не ждёт: дождитесь их своей `sync.WaitGroup` с пределом времени. Клиент переподключается после случайной паузы.


</details>

## 3. Объединять события

**Задача:** цена меняется сто раз в секунду, а клиенту важна только последняя. Как изменить очередь?

<details>
<summary>Решение</summary>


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

Читатель ждёт `ready`, затем берёт текущую цену. Память постоянна, медленный клиент просто получает реже.


</details>
