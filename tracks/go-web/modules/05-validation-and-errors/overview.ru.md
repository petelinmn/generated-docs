---
title: "05 · Валидация и ошибки"
lang: ru
track: go-web
kind: module
doc: overview
slug: 05-validation-and-errors
part: 2
levels: [1, 2, 3, 4]
tags: [golang, validation, error-handling, problem-details, json]
versions: "Go 1.27; validator 10.30"
status: draft
updated: 2026-12-31
---

# 05 · Валидация и ошибки

🌐 **Русский** · [English](overview.en.md)

> Вход проверяют на границе, а ошибки превращают в ответы в одном месте и в одном формате.

## Коротко

Модуль разбирает строгий разбор JSON, проверку значений, библиотеку `validator` и единый формат ошибок.

## Ключевые идеи

- Тело ограничивают по размеру и разбирают строго.
- Разбор и проверка смысла — разные шаги.
- Клиент получает все ошибки полей сразу.
- Обработчик возвращает `error`, ответ строится в одном месте.
- Внутренние подробности идут в журнал, а не в ответ.

## Минимальный пример

```go
package main

import (
	"encoding/json"
	"errors"
	"fmt"
	"log/slog"
	"net/http"
	"net/http/httptest"
	"os"
	"strings"
)

var ErrNotFound = errors.New("product not found")

type ValidationError map[string]string

func (v ValidationError) Error() string { return "validation failed" }

type handler func(http.ResponseWriter, *http.Request) error

func (h handler) ServeHTTP(w http.ResponseWriter, r *http.Request) {
	err := h(w, r)
	if err == nil {
		return
	}
	body := map[string]any{"status": 500, "title": "Internal error"}
	var invalid ValidationError
	switch {
	case errors.As(err, &invalid):
		body = map[string]any{"status": 422, "title": "Invalid request", "errors": invalid}
	case errors.Is(err, ErrNotFound):
		body = map[string]any{"status": 404, "title": "Product not found"}
	default:
		slog.New(slog.NewTextHandler(os.Stdout, &slog.HandlerOptions{ReplaceAttr: noTime})).
			Error("request failed", "path", r.URL.Path, "err", err)
	}
	w.Header().Set("Content-Type", "application/problem+json")
	w.WriteHeader(body["status"].(int))
	json.NewEncoder(w).Encode(body)
}

func noTime(_ []string, a slog.Attr) slog.Attr {
	if a.Key == slog.TimeKey {
		return slog.Attr{}
	}
	return a
}

func product(w http.ResponseWriter, r *http.Request) error {
	switch r.PathValue("id") {
	case "0":
		return ValidationError{"id": "must be positive"}
	case "8":
		return fmt.Errorf("lookup 8: %w", ErrNotFound)
	case "13":
		return errors.New("db password=secret rejected")
	}
	_, err := fmt.Fprint(w, "ok")
	return err
}

func main() {
	mux := http.NewServeMux()
	mux.Handle("GET /products/{id}", handler(product))
	for _, id := range []string{"7", "0", "8", "13"} {
		rec := httptest.NewRecorder()
		mux.ServeHTTP(rec, httptest.NewRequest("GET", "/products/"+id, nil))
		fmt.Println(rec.Code, strings.TrimSpace(rec.Body.String()))
	}
}
```

```text
200 ok
422 {"errors":{"id":"must be positive"},"status":422,"title":"Invalid request"}
404 {"status":404,"title":"Product not found"}
level=ERROR msg="request failed" path=/products/13 err="db password=secret rejected"
500 {"status":500,"title":"Internal error"}
```

## Когда использовать и когда нет

| Объём проверок | Средство |
|---|---|
| несколько полей | метод `Validate` |
| много структур, вложенность | `validator` |
| правило зависит от базы | проверка в бизнес-слое и ограничения базы |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | строгий разбор тела, проверки, единый формат ошибок |
| [2. Продвинутая теория](advanced.ru.md) | `validator`, свои правила, имена полей JSON, коды ошибок |
| [3. Экспертная теория](expert.ru.md) | нулевое значение и отсутствие, слои проверок, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-web 05-validation-and-errors level 5` |
| 6. Тесты | пока не создан — `/learn go-web 05-validation-and-errors level 6` |

## Связанные материалы

- [Запросы и ответы](../02-requests-and-responses/overview.ru.md)
- [Аутентификация и безопасность](../06-authentication/overview.ru.md)
- [Ошибки в Go](../../../golang/modules/05-errors/overview.ru.md)
- [05 · Ошибки и проверка входа (Rust web)](../../../rust-web/modules/05-errors-and-validation/overview.ru.md)
- [07 · Контракт и OpenAPI (Go web)](../07-openapi/overview.ru.md)
- [09 · Тестирование (Go web)](../09-testing/overview.ru.md)
