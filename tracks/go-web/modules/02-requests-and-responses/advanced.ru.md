---
title: "02 · Запросы и ответы: продвинутая теория"
lang: ru
track: go-web
kind: module
doc: advanced
slug: 02-requests-and-responses
part: 1
tags: [golang, net-http, json, multipart, validation]
versions: "Go 1.27"
status: draft
updated: 2026-12-30
---

# 02 · Запросы и ответы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1,5 ч

## Строгий разбор с лимитом

```go
package main

import (
	"encoding/json"
	"errors"
	"fmt"
	"io"
	"net/http"
	"net/http/httptest"
	"strings"
)

type Order struct {
	Product  string `json:"product"`
	Quantity int    `json:"quantity"`
}

// decode reads exactly one JSON object no larger than 64 bytes.
func decode(w http.ResponseWriter, r *http.Request, dst any) (int, error) {
	r.Body = http.MaxBytesReader(w, r.Body, 64)
	decoder := json.NewDecoder(r.Body)
	decoder.DisallowUnknownFields()
	if err := decoder.Decode(dst); err != nil {
		if tooLarge, ok := errors.AsType[*http.MaxBytesError](err); ok {
			return http.StatusRequestEntityTooLarge, fmt.Errorf("body over %d bytes", tooLarge.Limit)
		}
		return http.StatusBadRequest, err
	}
	if decoder.Decode(&struct{}{}) != io.EOF {
		return http.StatusBadRequest, errors.New("body must hold a single JSON value")
	}
	return 0, nil
}

func main() {
	for _, body := range []string{
		`{"product":"sencha","quantity":1}`,
		`{"product":"sencha","quantty":1}`,
		`{"product":"sencha"}{"product":"assam"}`,
		`{"product":"` + strings.Repeat("x", 100) + `"}`,
	} {
		var order Order
		req := httptest.NewRequest("POST", "/", strings.NewReader(body))
		status, err := decode(httptest.NewRecorder(), req, &order)
		fmt.Println(status, err, order.Quantity)
	}
}
```

```text
0 <nil> 1
400 json: unknown field "quantty" 0
400 body must hold a single JSON value 0
413 body over 64 bytes 0
```

- Без `MaxBytesReader` клиент может прислать гигабайты.
- `DisallowUnknownFields` ловит опечатки в именах, но мешает клиентам, присылающим новые поля.
- Один `Decode` читает одно значение: остаток нужно проверить отдельно.
- `errors.AsType` — обобщённая форма `errors.As`.

## Проверка и формат ошибок

```go
package main

import (
	"encoding/json"
	"fmt"
	"net/http"
	"net/http/httptest"
)

type Order struct {
	Product  string
	Quantity int
}

func (o Order) Validate() map[string]string {
	problems := map[string]string{}
	if o.Product == "" {
		problems["product"] = "is required"
	}
	if o.Quantity < 1 {
		problems["quantity"] = "must be positive"
	}
	return problems
}

// Problem follows RFC 9457 (application/problem+json).
type Problem struct {
	Title  string            `json:"title"`
	Status int               `json:"status"`
	Errors map[string]string `json:"errors,omitempty"`
}

func writeJSON(w http.ResponseWriter, status int, contentType string, value any) {
	w.Header().Set("Content-Type", contentType)
	w.WriteHeader(status)
	json.NewEncoder(w).Encode(value)
}

func main() {
	rec := httptest.NewRecorder()
	if problems := (Order{}).Validate(); len(problems) > 0 {
		writeJSON(rec, http.StatusUnprocessableEntity, "application/problem+json",
			Problem{Title: "Invalid order", Status: 422, Errors: problems})
	}
	fmt.Println(rec.Code, rec.Header().Get("Content-Type"))
	fmt.Print(rec.Body.String())
}
```

```text
422 application/problem+json
{"title":"Invalid order","status":422,"errors":{"product":"is required","quantity":"must be positive"}}
```

Формат `application/problem+json` (RFC 9457) даёт клиентам одну структуру ошибки. Для сложных правил берут библиотеку проверки, но граница остаётся той же: разбор → проверка → действие.

## Потоковые ответы

```go
package main

import (
	"bufio"
	"fmt"
	"net/http"
	"net/http/httptest"
	"time"
)

func events(w http.ResponseWriter, r *http.Request) {
	w.Header().Set("Content-Type", "text/event-stream")
	controller := http.NewResponseController(w)
	for i := 1; i <= 3; i++ {
		select {
		case <-r.Context().Done(): // the client has gone
			return
		case <-time.After(10 * time.Millisecond):
		}
		fmt.Fprintf(w, "data: step %d\n\n", i)
		controller.Flush()
	}
}

func main() {
	server := httptest.NewServer(http.HandlerFunc(events))
	defer server.Close()
	response, _ := http.Get(server.URL)
	defer response.Body.Close()
	fmt.Println(response.TransferEncoding)
	scanner := bufio.NewScanner(response.Body)
	for scanner.Scan() {
		if line := scanner.Text(); line != "" {
			fmt.Println(line)
		}
	}
}
```

```text
[chunked]
data: step 1
data: step 2
data: step 3
```

- Длина неизвестна заранее, поэтому используется chunked-кодирование.
- `Flush` отправляет накопленное клиенту.
- `r.Context().Done()` останавливает работу, когда клиент отключился.
- `WriteTimeout` сервера обрывает длинный поток; дедлайн для конкретного запроса продлевает `ResponseController.SetWriteDeadline`.

## Большие файлы

`r.ParseMultipartForm(maxMemory)` держит в памяти до указанного объёма, остальное пишет во временные файлы: это не лимит размера. Для потоковой обработки читают части через `r.MultipartReader()`.

## Исходящие запросы

- Свой `http.Client` с `Timeout`: у `DefaultClient` таймаута нет.
- `http.NewRequestWithContext` связывает вызов с входящим запросом.
- Тело ответа читают и закрывают, иначе соединение не переиспользуется.

## Связанные материалы

- [net/http изнутри](../01-net-http/overview.ru.md)
- [Ввод-вывод и кодирование](../../../golang/modules/11-io-and-encoding/overview.ru.md)
- [Ошибки](../../../golang/modules/05-errors/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)

## Источники

- [MaxBytesReader](https://pkg.go.dev/net/http#MaxBytesReader)
- [RFC 9457: Problem Details](https://www.rfc-editor.org/rfc/rfc9457)
- [Server-sent events](https://developer.mozilla.org/en-US/docs/Web/API/Server-sent_events)
