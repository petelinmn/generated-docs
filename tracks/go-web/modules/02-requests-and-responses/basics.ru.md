---
title: "02 · Запросы и ответы: базовая теория"
lang: ru
track: go-web
kind: module
doc: basics
slug: 02-requests-and-responses
part: 1
tags: [golang, net-http, json, multipart, validation]
versions: "Go 1.27"
status: draft
updated: 2026-12-30
---

# 02 · Запросы и ответы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 01](../01-net-http/basics.ru.md), [кодирование в Go](../../../golang/modules/11-io-and-encoding/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

«Лавка чая» начинает принимать заказы. Клиент присылает данные, и сервис должен их прочитать, проверить и ответить понятно — в том числе на ошибку. К концу модуля читатель умеет:

- читать путь, строку запроса, заголовки и cookie;
- разбирать JSON и отвечать JSON;
- принимать формы и файлы;
- выбирать код ответа.

## Модель: конверт и письмо

Запрос состоит из адреса (метод и URL), пометок (заголовки) и вложения (тело). Заголовки и URL уже разобраны к вызову обработчика. **Тело** — поток: его читают один раз и по мере поступления.

| Откуда | Как читать |
|---|---|
| путь | `r.PathValue("id")` |
| строка запроса | `r.URL.Query().Get("limit")` |
| заголовок | `r.Header.Get("Authorization")` |
| cookie | `r.Cookie("session")` |
| тело JSON | `json.NewDecoder(r.Body)` |
| форма | `r.PostFormValue("user")` |
| файл | `r.FormFile("photo")` |

## JSON на входе и выходе

```go
package main

import (
	"encoding/json"
	"fmt"
	"net/http"
	"net/http/httptest"
	"strings"
)

type Order struct {
	Product  string `json:"product"`
	Quantity int    `json:"quantity"`
	Note     string `json:"note,omitempty"`
}

func createOrder(w http.ResponseWriter, r *http.Request) {
	var order Order
	if err := json.NewDecoder(r.Body).Decode(&order); err != nil {
		http.Error(w, "bad json: "+err.Error(), http.StatusBadRequest)
		return
	}
	w.Header().Set("Content-Type", "application/json")
	w.WriteHeader(http.StatusCreated)
	json.NewEncoder(w).Encode(order)
}

func main() {
	for _, body := range []string{
		`{"product":"sencha","quantity":2}`,
		`{"product":"sencha","quantity":"2"}`,
		`{"product":`,
	} {
		rec := httptest.NewRecorder()
		createOrder(rec, httptest.NewRequest("POST", "/orders", strings.NewReader(body)))
		fmt.Printf("%d %s", rec.Code, rec.Body.String())
	}
}
```

```text
201 {"product":"sencha","quantity":2}
400 bad json: json: cannot unmarshal string into Go struct field Order.quantity of type int
400 bad json: unexpected EOF
```

Разбор:

- Теги `json:"…"` связывают поля с ключами; поля должны быть экспортируемыми.
- `omitempty` убрал пустую `note` из ответа.
- Строка вместо числа и оборванный JSON дают 400.
- Порядок ответа: заголовок, `WriteHeader`, тело.
- Текст ошибки декодера здесь отдан клиенту для наглядности; в production его заменяют своим.

## Параметры, заголовки, cookie

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
	"strconv"
	"strings"
)

func handler(w http.ResponseWriter, r *http.Request) {
	query := r.URL.Query()
	limit := 10
	if raw := query.Get("limit"); raw != "" {
		n, err := strconv.Atoi(raw)
		if err != nil || n < 1 || n > 100 {
			http.Error(w, "limit must be 1..100", http.StatusBadRequest)
			return
		}
		limit = n
	}
	agent := r.Header.Get("x-client")
	session := "-"
	if c, err := r.Cookie("session"); err == nil {
		session = c.Value
	}
	fmt.Fprintf(w, "limit=%d tags=%q client=%q session=%s", limit, query["tag"], agent, session)
}

func main() {
	for _, url := range []string{"/?tag=green&tag=black", "/?limit=5", "/?limit=abc"} {
		req := httptest.NewRequest("GET", url, nil)
		req.Header.Set("X-Client", "cli")
		req.AddCookie(&http.Cookie{Name: "session", Value: "s1"})
		rec := httptest.NewRecorder()
		handler(rec, req)
		fmt.Println(rec.Code, strings.TrimSpace(rec.Body.String()))
	}
}
```

```text
200 limit=10 tags=["green" "black"] client="cli" session=s1
200 limit=5 tags=[] client="cli" session=s1
400 limit must be 1..100
```

- `Get` возвращает первое значение; все — `query["tag"]`.
- Значения строковые: числа разбирают и проверяют диапазон.
- Имена заголовков нечувствительны к регистру.

## Формы и файлы

```go
package main

import (
	"bytes"
	"fmt"
	"io"
	"mime/multipart"
	"net/http"
	"net/http/httptest"
	"net/url"
	"strings"
)

func login(w http.ResponseWriter, r *http.Request) {
	fmt.Fprintf(w, "user=%s", r.PostFormValue("user"))
}

func upload(w http.ResponseWriter, r *http.Request) {
	file, header, err := r.FormFile("photo")
	if err != nil {
		http.Error(w, err.Error(), http.StatusBadRequest)
		return
	}
	defer file.Close()
	data, _ := io.ReadAll(file)
	fmt.Fprintf(w, "%s: %d bytes, title=%s", header.Filename, len(data), r.FormValue("title"))
}

func main() {
	form := url.Values{"user": {"anna"}}
	req := httptest.NewRequest("POST", "/login", strings.NewReader(form.Encode()))
	req.Header.Set("Content-Type", "application/x-www-form-urlencoded")
	rec := httptest.NewRecorder()
	login(rec, req)
	fmt.Println(rec.Body.String())

	var body bytes.Buffer
	writer := multipart.NewWriter(&body)
	writer.WriteField("title", "leaf")
	part, _ := writer.CreateFormFile("photo", "sencha.jpg")
	part.Write([]byte("image-bytes"))
	writer.Close()

	req = httptest.NewRequest("POST", "/photos", &body)
	req.Header.Set("Content-Type", writer.FormDataContentType())
	rec = httptest.NewRecorder()
	upload(rec, req)
	fmt.Println(rec.Body.String())
}
```

```text
user=anna
sencha.jpg: 11 bytes, title=leaf
```

- `PostFormValue` читает только тело; `FormValue` — тело и строку запроса.
- Обе функции молча игнорируют ошибки разбора; чтобы их увидеть, вызывают `r.ParseForm` или `r.ParseMultipartForm`.
- Имя файла приходит от клиента: использовать его как путь на диске нельзя.

## Коды ответа

| Код | Когда |
|---|---|
| 200 | успех с телом |
| 201 | создано |
| 204 | успех без тела |
| 400 | запрос не разобрать |
| 404 | объекта нет |
| 413 | тело слишком большое |
| 422 | разобрано, но значения неверны |
| 500 | ошибка сервера, без подробностей наружу |

## Когда использовать

**JSON** — для API. **Форма** — когда данные шлёт HTML-страница. **Multipart** — файлы. Очень большие файлы лучше загружать напрямую в объектное хранилище по временной ссылке.

## Попробуйте сами

<details>
<summary>Что вернёт `createOrder` на `{}`?</summary>


201 с `{"product":"","quantity":0}`: декодер не проверяет обязательность.


</details>

<details>
<summary>Что будет, если прочитать `r.Body` дважды?</summary>


Второе чтение вернёт `EOF`: поток исчерпан.


</details>

## Ошибки новичка

- ❌ Строчные имена полей структуры → ✅ экспортируемые и теги.
- ❌ Считать, что декодер проверяет обязательные поля → ✅ проверять самим.
- ❌ Доверять имени файла → ✅ генерировать своё.
- ❌ `WriteHeader` после тела → ✅ до него.

## Итоги

- Параметры и заголовки разобраны, тело — поток.
- Разбор и проверка — разные шаги.
- Код ответа выбирают осознанно.

**Дальше:** лимит тела, журнал и восстановление после паники нужны всем маршрутам сразу. Их выносят в middleware — [модуль 03](../03-middleware/overview.ru.md).

## Связанные материалы

- [net/http изнутри](../01-net-http/overview.ru.md)
- [Ввод-вывод и кодирование](../../../golang/modules/11-io-and-encoding/overview.ru.md)
- [Ошибки](../../../golang/modules/05-errors/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)

## Источники

- [encoding/json](https://pkg.go.dev/encoding/json)
- [Request.FormFile](https://pkg.go.dev/net/http#Request.FormFile)
- [mime/multipart](https://pkg.go.dev/mime/multipart)
