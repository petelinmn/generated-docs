---
title: "08 · HTTP-клиент"
lang: ru
track: go-web
kind: module
doc: overview
slug: 08-http-client
part: 2
levels: [1, 2, 3, 4]
tags: [go, http-client, timeouts, retries, connection-pool, ssrf]
versions: "Go 1.27"
status: draft
updated: 2026-12-31
---

# 08 · HTTP-клиент

🌐 **Русский** · [English](overview.en.md)

> `http.Get` работает, пока поставщик отвечает быстро. Настоящий клиент знает, сколько ждать, что повторять и когда сдаться.

## Коротко

Модуль пишет клиента к API поставщика: таймауты, разбор ошибок, пул соединений, повторы с паузой и защита от чужих адресов.

## Ключевые идеи

- У `http.DefaultClient` нет таймаута.
- Код 500 — не `err`: статус проверяют отдельно.
- Тело читают и закрывают, иначе соединение не вернётся в пул.
- Повторяют только безопасные запросы, с растущей случайной паузой.
- Один клиент на программу, а не на запрос.

## Минимальный пример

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

## Когда использовать и когда нет

| Задача | Выбор |
|---|---|
| несколько вызовов чужого API | `http.Client` и своя тонкая обёртка |
| есть файл OpenAPI | [созданный клиент](../07-openapi/overview.ru.md) поверх того же `http.Client` |
| большой облачный сервис | официальный SDK |
| повторы и паузы без своего кода | `hashicorp/go-retryablehttp` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | таймаут, ошибки, тело ответа, один клиент |
| [2. Продвинутая теория](advanced.ru.md) | повторы, размер пула |
| [3. Экспертная теория](expert.ru.md) | SSRF, перенаправления, слои транспорта, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-web 08-http-client level 5` |
| 6. Тесты | пока не создан — `/learn go-web 08-http-client level 6` |

## Связанные материалы

- [Middleware](../03-middleware/overview.ru.md)
- [Контракт и OpenAPI](../07-openapi/overview.ru.md)
- [HTTP-клиент в Rust](../../../rust-web/modules/08-http-client/overview.ru.md)
