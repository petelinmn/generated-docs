---
title: "05 · Валидация и ошибки: базовая теория"
lang: ru
track: go-web
kind: module
doc: basics
slug: 05-validation-and-errors
part: 2
tags: [golang, validation, error-handling, problem-details, json]
versions: "Go 1.27; validator 10.30"
status: draft
updated: 2026-12-31
---

# 05 · Валидация и ошибки: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 02](../02-requests-and-responses/basics.ru.md), [модуль 04](../04-routers-and-frameworks/basics.ru.md), [ошибки в Go](../../../golang/modules/05-errors/overview.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

API «Лавки чая» принимает заказы от чужих программ. Приходит цена строкой, опечатка в имени поля, пустое тело, мегабайты мусора. Без проверок в базу попадает ерунда, а клиент получает то текст, то JSON, то внутреннее сообщение драйвера. К концу модуля читатель умеет:

- разбирать тело строго и с ограничением;
- собирать все ошибки полей;
- отдавать ошибки в одном формате.

## Модель: проходная

Вход проверяют ступенями, как на проходной: размер посылки, читаемость, затем содержимое.

```mermaid
flowchart LR
  B[body] --> S{"size"} -- ok --> J{"JSON"} -- ok --> V{"rules"} -- ok --> L[business logic]
  S -- 413 --> E[problem response]
  J -- 400 --> E
  V -- 422 --> E
  L -- "404 / 409 / 500" --> E
```

## Строгий разбор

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

type Product struct {
	Name  string `json:"name"`
	Price int    `json:"price"`
}

func decode(w http.ResponseWriter, r *http.Request, target any) (int, string) {
	r.Body = http.MaxBytesReader(w, r.Body, 100)
	decoder := json.NewDecoder(r.Body)
	decoder.DisallowUnknownFields()

	err := decoder.Decode(target)
	var syntax *json.SyntaxError
	var wrongType *json.UnmarshalTypeError
	var tooLarge *http.MaxBytesError
	switch {
	case errors.As(err, &tooLarge):
		return 413, "body is too large"
	case errors.As(err, &syntax), errors.Is(err, io.ErrUnexpectedEOF):
		return 400, "malformed JSON"
	case errors.Is(err, io.EOF):
		return 400, "empty body"
	case errors.As(err, &wrongType):
		return 400, "wrong type of field " + wrongType.Field
	case err != nil:
		return 400, strings.TrimPrefix(err.Error(), "json: ")
	}
	if decoder.Decode(&struct{}{}) != io.EOF {
		return 400, "more than one JSON value"
	}
	return 200, "ok"
}

func main() {
	for _, body := range []string{
		`{"name":"Sencha","price":450}`,
		``,
		`{"name":`,
		`{"name":"Sencha","price":"450"}`,
		`{"name":"Sencha","cost":450}`,
		`{"name":"Sencha"}{"name":"Assam"}`,
		`{"name":"` + strings.Repeat("x", 200) + `"}`,
	} {
		var p Product
		r := httptest.NewRequest("POST", "/products", strings.NewReader(body))
		status, message := decode(httptest.NewRecorder(), r, &p)
		fmt.Printf("%-36.36q %d %s\n", body, status, message)
	}
}
```

```text
"{\"name\":\"Sencha\",\"price\":450}" 200 ok
""                                   400 empty body
"{\"name\":"                         400 malformed JSON
"{\"name\":\"Sencha\",\"price\":\"450\"}" 400 wrong type of field price
"{\"name\":\"Sencha\",\"cost\":450}" 400 unknown field "cost"
"{\"name\":\"Sencha\"}{\"name\":\"Assam\"}" 400 more than one JSON value
"{\"name\":\"xxxxxxxxxxxxxxxxxxxxxxxxxxx" 413 body is too large
```

- `MaxBytesReader` не даёт прочитать больше лимита.
- `DisallowUnknownFields` ловит опечатку `cost` вместо `price`: без него поле молча пропало бы.
- `Decode` читает **одно** значение; второй вызов проверяет, что дальше ничего нет.
- Типы ошибок различают через `errors.As` и превращают в понятные сообщения.

## Проверка смысла

Правильный JSON может быть бессмысленным: отрицательная цена, пустое имя.

```go
package main

import (
	"fmt"
	"slices"
	"strings"
	"unicode/utf8"
)

type NewProduct struct {
	Name  string
	Price int
	Tags  []string
}

// Problems maps a field to what is wrong with it.
type Problems map[string]string

func (p NewProduct) Validate() Problems {
	problems := Problems{}
	if n := utf8.RuneCountInString(strings.TrimSpace(p.Name)); n < 2 || n > 50 {
		problems["name"] = "must be 2 to 50 characters"
	}
	if p.Price <= 0 {
		problems["price"] = "must be positive"
	}
	if len(slices.Compact(slices.Sorted(slices.Values(p.Tags)))) != len(p.Tags) {
		problems["tags"] = "must be unique"
	}
	return problems
}

func main() {
	fmt.Println(NewProduct{Name: "Sencha", Price: 450}.Validate())
	fmt.Println(NewProduct{Name: " x ", Tags: []string{"new", "new"}}.Validate())
}
```

```text
map[]
map[name:must be 2 to 50 characters price:must be positive tags:must be unique]
```

- Метод возвращает **все** проблемы: клиент не исправляет их по одной.
- `utf8.RuneCountInString` считает символы; `len` дал бы число байт, и русское имя «не влезло» бы вдвое раньше.

## Один формат ошибок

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

Разбор:

- Обработчик возвращает ошибку, а тип `handler` переводит её в ответ. Добавить новый статус — изменить одно место.
- `errors.Is` находит `ErrNotFound` сквозь обёртку `%w`.
- Всё неузнанное — 500 с общим заголовком; текст с паролем ушёл только в журнал.
- Формат с `status` и `title` следует **Problem Details** (RFC 9457).

## Когда использовать

| Код | Когда |
|---|---|
| 400 | тело не разобрать |
| 413 | тело больше лимита |
| 422 | разобрано, но нарушает правила |
| 404 | объекта нет |
| 409 | противоречит состоянию |
| 500 | ошибка сервера |

Правила, зависящие от данных (имя уже занято), проверяют уникальным ограничением базы: проверка «сначала прочитать» пропускает одновременные запросы.

## Попробуйте сами

<details>
<summary>Уберите `DisallowUnknownFields`. Что вернёт тело с `cost`?</summary>


200: `Price` останется 0, поле `cost` проигнорировано.


</details>

<details>
<summary>Замените `%w` на `%v` в случае `"8"`. Какой будет статус?</summary>


500: цепочка ошибок разорвана, `errors.Is` не найдёт `ErrNotFound`.


</details>

## Ошибки новичка

- ❌ Читать тело без лимита → ✅ `MaxBytesReader`.
- ❌ `http.Error(w, err.Error(), 500)` → ✅ общий текст и запись в журнал.
- ❌ Возвращать только первую ошибку поля → ✅ все сразу.
- ❌ `WriteHeader` после записи тела → ✅ сначала заголовки и статус.

## Итоги

- Сначала размер, затем разбор, затем правила.
- Ошибки имеют типы, по ним выбирают статус.
- Формат один для всего API.
- Подробности — в журнал.

**Дальше:** запрос проверен, но кто его прислал? [Модуль 06](../06-authentication/overview.ru.md).

## Связанные материалы

- [Запросы и ответы](../02-requests-and-responses/overview.ru.md)
- [Аутентификация и безопасность](../06-authentication/overview.ru.md)
- [Ошибки в Go](../../../golang/modules/05-errors/overview.ru.md)

## Источники

- [encoding/json](https://pkg.go.dev/encoding/json)
- [http.MaxBytesReader](https://pkg.go.dev/net/http#MaxBytesReader)
- [RFC 9457: Problem Details](https://www.rfc-editor.org/rfc/rfc9457.html)
