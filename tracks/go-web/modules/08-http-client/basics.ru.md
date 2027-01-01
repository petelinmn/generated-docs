---
title: "08 · HTTP-клиент: базовая теория"
lang: ru
track: go-web
kind: module
doc: basics
slug: 08-http-client
part: 2
tags: [go, http-client, timeouts, retries, connection-pool, ssrf]
versions: "Go 1.27"
status: draft
updated: 2026-12-31
---

# 08 · HTTP-клиент: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 02](../02-requests-and-responses/basics.ru.md), [context](../../../golang/modules/10-synchronization-and-context/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Лавка спрашивает у поставщика цену. Однажды поставщик не упал, а просто замолчал — и все обработчики лавки повисли в ожидании. Чужой сбой стал своим. К концу модуля читатель умеет:

- написать клиента с таймаутом и понятными ошибками;
- не терять соединения;
- объяснить, что считать ошибкой.

## Модель: звонок поставщику

Клиент — сотрудник с телефоном. Набрать номер и поздороваться долго, поэтому трубку не кладут, а держат линию для следующего вопроса. Свободные линии — это **пул соединений**. Прежде чем задать следующий вопрос, ответ нужно дослушать до конца: это чтение тела. **Таймаут** — правило «молчат пять секунд — клади трубку». А фраза «товара нет» — не обрыв связи, а нормальный ответ: код 404.

```mermaid
flowchart LR
  A[request] --> B{connection free?}
  B -->|yes| D[send]
  B -->|no| C[DNS, TCP, TLS] --> D
  D --> E{answer in time?}
  E -->|no| T[err: timeout]
  E -->|yes| S{status}
  S -->|2xx| O[read the body]
  S -->|other| F[your error]
```

## Клиент поставщика

Программа запускает маленький сервер-заглушку и сама к нему обращается:

```go
package main

import (
	"context"
	"encoding/json"
	"errors"
	"fmt"
	"io"
	"net/http"
	"net/http/httptest"
	"net/url"
	"time"
)

type Tea struct {
	Name  string `json:"name"`
	Price int    `json:"price"`
}

var ErrNotFound = errors.New("tea not found")

type StatusError struct {
	Code int
	Body string
}

func (e *StatusError) Error() string { return fmt.Sprintf("supplier answered %d: %s", e.Code, e.Body) }

type Supplier struct {
	base string
	http *http.Client
}

func NewSupplier(base string) *Supplier {
	return &Supplier{base: base, http: &http.Client{Timeout: 200 * time.Millisecond}}
}

func (s *Supplier) Tea(ctx context.Context, name string) (Tea, error) {
	request, err := http.NewRequestWithContext(ctx, "GET", s.base+"/teas/"+url.PathEscape(name), nil)
	if err != nil {
		return Tea{}, err
	}
	request.Header.Set("Accept", "application/json")

	response, err := s.http.Do(request)
	if err != nil {
		return Tea{}, fmt.Errorf("ask the supplier: %w", err)
	}
	defer response.Body.Close()
	body := io.LimitReader(response.Body, 1<<20) // a megabyte is enough for one tea

	switch response.StatusCode {
	case http.StatusOK:
		var tea Tea
		if err := json.NewDecoder(body).Decode(&tea); err != nil {
			return Tea{}, fmt.Errorf("read the answer: %w", err)
		}
		return tea, nil
	case http.StatusNotFound:
		return Tea{}, ErrNotFound
	default:
		text, _ := io.ReadAll(io.LimitReader(body, 200))
		return Tea{}, &StatusError{Code: response.StatusCode, Body: string(text)}
	}
}

func main() {
	mux := http.NewServeMux()
	mux.HandleFunc("GET /teas/{name}", func(w http.ResponseWriter, r *http.Request) {
		switch name := r.PathValue("name"); name {
		case "lost":
			http.NotFound(w, r)
		case "broken":
			http.Error(w, "database is down", http.StatusInternalServerError)
		case "slow":
			time.Sleep(400 * time.Millisecond)
		default:
			fmt.Fprintf(w, `{"name":%q,"price":450}`, name)
		}
	})
	server := httptest.NewServer(mux)
	defer server.Close()

	supplier := NewSupplier(server.URL)
	for _, name := range []string{"Sencha", "lost", "broken", "slow"} {
		tea, err := supplier.Tea(context.Background(), name)
		var failed *StatusError
		var network *url.Error
		switch {
		case errors.Is(err, ErrNotFound):
			fmt.Println(name, "-> no such tea")
		case errors.As(err, &failed):
			fmt.Println(name, "-> status", failed.Code)
		case errors.As(err, &network) && network.Timeout():
			fmt.Println(name, "-> timeout")
		case err != nil:
			fmt.Println(name, "->", err)
		default:
			fmt.Println(name, "->", tea)
		}
	}
}
```

```text
Sencha -> {Sencha 450}
lost -> no such tea
broken -> status 500
slow -> timeout
```

Разбор:

- `Timeout` ограничивает всё: соединение, ожидание и чтение тела. У `http.Get` и `http.DefaultClient` ограничения нет.
- `NewRequestWithContext` связывает запрос с `ctx`: ушёл посетитель — отменяется и вопрос поставщику.
- `url.PathEscape` не даёт имени с `/` или `?` изменить адрес.
- `err != nil` означает, что ответа нет: сеть, DNS, таймаут. Код 500 приходит с `err == nil`, поэтому нужен `switch` по статусу.
- `defer response.Body.Close()` ставят сразу после проверки `err`.
- `LimitReader` защищает от ответа на гигабайт.
- Вызывающий код видит понятия лавки: `ErrNotFound`, `*StatusError` — а не детали HTTP.

## Почему тело читают до конца

```go
package main

import (
	"fmt"
	"io"
	"net/http"
	"net/http/httptest"
	"net/http/httptrace"
	"strings"
)

func ask(url string, finish func(*http.Response)) int {
	fresh := 0
	trace := &httptrace.ClientTrace{GotConn: func(info httptrace.GotConnInfo) {
		if !info.Reused {
			fresh++
		}
	}}
	client := &http.Client{Transport: &http.Transport{}}
	defer client.CloseIdleConnections()
	for range 10 {
		request, _ := http.NewRequest("GET", url, nil)
		request = request.WithContext(httptrace.WithClientTrace(request.Context(), trace))
		response, err := client.Do(request)
		if err != nil {
			panic(err)
		}
		finish(response)
	}
	return fresh
}

func main() {
	server := httptest.NewServer(http.HandlerFunc(func(w http.ResponseWriter, _ *http.Request) {
		io.WriteString(w, strings.Repeat("tea ", 200_000))
	}))
	defer server.Close()

	fmt.Println("read and closed:", ask(server.URL, func(r *http.Response) {
		io.Copy(io.Discard, r.Body)
		r.Body.Close()
	}), "connection")
	fmt.Println("closed unread:  ", ask(server.URL, func(r *http.Response) { r.Body.Close() }), "connections")
}
```

```text
read and closed: 1 connection
closed unread:   10 connections
```

`Close` без чтения большого тела закрывает соединение: следующий запрос снова платит за TCP и TLS. Небольшой остаток библиотека дочитает сама, но полагаться на это не стоит.

## Один клиент на программу

`http.Client` безопасен для многих горутин, соединения живут в его `Transport`. Новый `Transport` на каждый запрос — новый пустой пул и утечка старых соединений. Создайте клиента при запуске и передайте туда, где он нужен.

## Когда использовать

| Критерий | `http.Client` | resty | Созданный клиент | SDK сервиса |
|---|---|---|---|---|
| зависимостей | нет | одна | одна | много |
| кода на вызов | больше | мало | нет | нет |
| повторы | свои | есть | свои | есть |
| контроль | полный | хороший | через `http.Client` | настройками |

## Попробуйте сами

<details>
<summary>Уберите `Timeout` и передайте `context.WithTimeout` на 100 мс.</summary>


Результат тот же: сработает срок контекста, а `network.Timeout()` тоже вернёт `true`. Когда заданы оба, действует меньший.


</details>

<details>
<summary>Закройте сервер перед запросом.</summary>


Придёт `*url.Error` с причиной «connection refused», а `Timeout()` будет `false`.


</details>

## Ошибки новичка

- ❌ `http.Get` в рабочем коде → ✅ свой клиент с `Timeout`.
- ❌ Проверить только `err` → ✅ ещё и статус.
- ❌ `defer Close()` до проверки `err` → ✅ после: при ошибке `response` равен `nil`.
- ❌ Склеить адрес из строк → ✅ `url.PathEscape`, `url.Values`.
- ❌ Новый `Transport` на запрос → ✅ один общий.

## Итоги

- Срок есть у каждого внешнего вызова.
- «Нет ответа» и «плохой ответ» — разные случаи.
- Прочитанное и закрытое тело возвращает соединение.

**Дальше:** повторы, настройка пула и подмена транспорта — [продвинутая теория](advanced.ru.md). Как проверять обработчики и клиентов тестами — [модуль 09](../09-testing/overview.ru.md).

## Связанные материалы

- [Middleware](../03-middleware/overview.ru.md)
- [Контракт и OpenAPI](../07-openapi/overview.ru.md)
- [HTTP-клиент в Rust](../../../rust-web/modules/08-http-client/overview.ru.md)

## Источники

- [net/http: Client](https://pkg.go.dev/net/http#Client)
- [net/http: Response](https://pkg.go.dev/net/http#Response)
