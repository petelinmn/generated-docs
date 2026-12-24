---
title: "12 · HTTP-сервисы: базовая теория"
lang: ru
track: golang
kind: module
doc: basics
slug: 12-http-services
part: 2
tags: [golang, http, rest-api, middleware, graceful-shutdown]
versions: "Go 1.27; net/http"
status: draft
updated: 2026-12-24
---

# 12 · HTTP-сервисы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Данные из [модуля 11](../11-io-and-encoding/basics.ru.md) читались из файлов и строк, а чаще их присылают по сети. Модуль показывает, как на стандартной библиотеке написать HTTP-сервис: маршруты, JSON-API, клиент с тайм-аутом, middleware и остановку. Контексты из [модуля 10](../10-synchronization-and-context/basics.ru.md) нужны для отмены запросов. К концу модуля читатель умеет:

- регистрировать маршруты с методом и параметрами пути (`GET /users/{id}`);
- писать обработчик JSON-API с правильными кодами ответов;
- создавать клиента с тайм-аутом и закрывать тело ответа;
- оборачивать обработчики в middleware и останавливать сервер плавно.

## Модель: стойка регистрации с обработчиками

**HTTP-сервер** принимает запросы и для каждого вызывает **обработчик (handler)** — объект с методом `ServeHTTP(w, r)`: `r` описывает запрос, в `w` пишется ответ. **Маршрутизатор (`ServeMux`)** выбирает обработчик по методу и пути. Аналогия: стойка регистрации в здании: по запросу «куда» администратор направляет посетителя в нужный кабинет. **Middleware** — обёртка вокруг обработчика, которая делает общее для всех дело (журнал, проверка прав): `func(http.Handler) http.Handler`. Для каждого запроса сервер запускает отдельную горутину из [модуля 09](../09-goroutines-and-channels/basics.ru.md).

```mermaid
flowchart LR
  C["client"] -->|"GET /users/42"| S["http.Server"]
  S --> M1["logging middleware"] --> M2["ServeMux"]
  M2 -->|"GET /users/{id}"| H1["handler: user"]
  M2 -->|"no match"| E["404 / 405"]
  H1 -->|"JSON + status"| C
```

## Маршруты

Шаблон `ServeMux` включает метод и параметры пути. В примерах `call` — помощник, вызывающий обработчик без сети через `httptest`.

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
	"strings"
)

func main() {
	mux := http.NewServeMux()
	mux.HandleFunc("GET /users/{id}", func(w http.ResponseWriter, r *http.Request) {
		fmt.Fprintf(w, "user %s", r.PathValue("id"))
	})
	mux.HandleFunc("GET /users/me", func(w http.ResponseWriter, r *http.Request) {
		fmt.Fprint(w, "that is you") // the more specific pattern wins
	})
	mux.HandleFunc("GET /files/{path...}", func(w http.ResponseWriter, r *http.Request) {
		fmt.Fprint(w, r.PathValue("path"))
	})

	call(mux, "GET", "/users/42", "")
	call(mux, "GET", "/users/me", "")
	call(mux, "GET", "/files/a/b.txt", "")
	call(mux, "DELETE", "/users/42", "")
	call(mux, "GET", "/nothing", "")
}

// call sends a request to the handler without a network.
func call(h http.Handler, method, path, body string) {
	rec := httptest.NewRecorder()
	h.ServeHTTP(rec, httptest.NewRequest(method, path, strings.NewReader(body)))
	fmt.Printf("%s %s -> %d %s\n", method, path, rec.Code, strings.TrimSpace(rec.Body.String()))
}
```

```text
GET /users/42 -> 200 user 42
GET /users/me -> 200 that is you
GET /files/a/b.txt -> 200 a/b.txt
DELETE /users/42 -> 405 Method Not Allowed
GET /nothing -> 404 404 page not found
```

Неподходящий метод даёт 405, неизвестный путь — 404.

## JSON API

```go
package main

import (
	"encoding/json"
	"errors"
	"fmt"
	"net/http"
	"net/http/httptest"
	"strings"
)

type CreateUser struct {
	Name string `json:"name"`
}

func writeJSON(w http.ResponseWriter, status int, v any) {
	w.Header().Set("Content-Type", "application/json") // before WriteHeader
	w.WriteHeader(status)
	json.NewEncoder(w).Encode(v)
}

func create(w http.ResponseWriter, r *http.Request) {
	dec := json.NewDecoder(http.MaxBytesReader(w, r.Body, 64))
	dec.DisallowUnknownFields()
	var in CreateUser
	if err := dec.Decode(&in); err != nil {
		var tooBig *http.MaxBytesError
		if errors.As(err, &tooBig) {
			writeJSON(w, http.StatusRequestEntityTooLarge, map[string]string{"error": "body too large"})
			return
		}
		writeJSON(w, http.StatusBadRequest, map[string]string{"error": "invalid JSON"})
		return // forgetting this return is a classic bug
	}
	if in.Name == "" {
		writeJSON(w, http.StatusUnprocessableEntity, map[string]string{"error": "name is required"})
		return
	}
	writeJSON(w, http.StatusCreated, in)
}

func main() {
	h := http.HandlerFunc(create)
	call(h, "POST", "/users", `{"name":"Ann"}`)
	call(h, "POST", "/users", `{"name":""}`)
	call(h, "POST", "/users", `{"nme":"x"}`)
	call(h, "POST", "/users", `{"name":"`+strings.Repeat("a", 100)+`"}`)
}

// call sends a request to the handler without a network.
func call(h http.Handler, method, path, body string) {
	rec := httptest.NewRecorder()
	h.ServeHTTP(rec, httptest.NewRequest(method, path, strings.NewReader(body)))
	fmt.Printf("%s %s -> %d %s\n", method, path, rec.Code, strings.TrimSpace(rec.Body.String()))
}
```

```text
POST /users -> 201 {"name":"Ann"}
POST /users -> 422 {"error":"name is required"}
POST /users -> 400 {"error":"invalid JSON"}
POST /users -> 413 {"error":"body too large"}
```

## Клиент

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"io"
	"net"
	"net/http"
	"net/http/httptest"
	"time"
)

func main() {
	server := httptest.NewServer(http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		if r.URL.Path == "/slow" {
			time.Sleep(300 * time.Millisecond)
		}
		if r.URL.Path == "/missing" {
			http.NotFound(w, r)
			return
		}
		fmt.Fprint(w, "ok")
	}))
	defer server.Close()

	client := &http.Client{Timeout: 100 * time.Millisecond} // the default client has no timeout
	for _, path := range []string{"/fast", "/missing", "/slow"} {
		res, err := client.Get(server.URL + path)
		if err != nil {
			var netErr net.Error
			fmt.Println(path, "error, timeout:", errors.As(err, &netErr) && netErr.Timeout())
			continue
		}
		body, _ := io.ReadAll(res.Body)
		res.Body.Close()
		fmt.Printf("%s %d %q\n", path, res.StatusCode, body) // 404 is not an error
	}

	ctx, cancel := context.WithTimeout(context.Background(), 20*time.Millisecond)
	defer cancel()
	req, _ := http.NewRequestWithContext(ctx, "GET", server.URL+"/slow", nil)
	_, err := http.DefaultClient.Do(req)
	fmt.Println("context:", errors.Is(err, context.DeadlineExceeded))
}
```

```text
/fast 200 "ok"
/missing 404 "404 page not found\n"
/slow error, timeout: true
context: true
```

Тело ответа всегда закрывайте и дочитывайте: тогда соединение переиспользуется. Клиент и его транспорт создают один раз и разделяют между горутинами.

## Сценарий: настоящий сервер, middleware и плавная остановка

Примеры выше вызывали обработчик без сети. Эта программа поднимает настоящий сервер на свободном порту, оборачивает обработчик в middleware (функцию «обработчик → обработчик»), делает запрос и корректно останавливает сервер.

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"io"
	"net"
	"net/http"
	"time"
)

// logging is a middleware: a function from a handler to a handler.
func logging(next http.Handler) http.Handler {
	return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		start := time.Now()
		next.ServeHTTP(w, r)
		fmt.Println("log:", r.Method, r.URL.Path, time.Since(start) < time.Second)
	})
}

func main() {
	mux := http.NewServeMux()
	mux.HandleFunc("GET /hello/{name}", func(w http.ResponseWriter, r *http.Request) {
		fmt.Fprintf(w, "hello, %s", r.PathValue("name"))
	})

	ln, err := net.Listen("tcp", "127.0.0.1:0") // a free port
	if err != nil {
		panic(err)
	}
	srv := &http.Server{Handler: logging(mux), ReadHeaderTimeout: 5 * time.Second}
	done := make(chan error, 1)
	go func() { done <- srv.Serve(ln) }()

	res, err := http.Get("http://" + ln.Addr().String() + "/hello/gopher")
	if err != nil {
		panic(err)
	}
	body, _ := io.ReadAll(res.Body)
	res.Body.Close()
	fmt.Println(res.StatusCode, string(body))

	ctx, cancel := context.WithTimeout(context.Background(), 2*time.Second)
	defer cancel()
	fmt.Println("shutdown:", srv.Shutdown(ctx)) // waits for in-flight requests
	fmt.Println("serve returned:", errors.Is(<-done, http.ErrServerClosed))
}
```

```text
log: GET /hello/gopher true
200 hello, gopher
shutdown: <nil>
serve returned: true
```

### Разбор

- `net.Listen` с портом `0` выбирает свободный порт, адрес берётся из `ln.Addr()`: так тесты и примеры не конфликтуют по портам. `srv.Serve(ln)` блокируется, поэтому запускается в горутине.
- `logging` оборачивает любой `http.Handler`: сначала вызывается `next`, затем печатается строка журнала. Цепочки middleware строятся вложением (`logging(auth(mux))`).
- Сервер задаёт `ReadHeaderTimeout`: без него медленный клиент может держать соединение бесконечно.
- `srv.Shutdown(ctx)` перестаёт принимать новые соединения и ждёт завершения текущих запросов; после него `Serve` возвращает `http.ErrServerClosed`, а это штатный результат, а не ошибка.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| небольшой JSON-API, внутренние сервисы | `net/http` и `ServeMux` | тяжёлый фреймворк |
| общая логика для всех маршрутов | middleware | копирование кода в каждый обработчик |
| вызвать чужой сервис | `http.Client` с `Timeout` или контекстом | `http.Get` без срока |
| проверить обработчик без сети | `httptest.NewRecorder` | запуск реального сервера в каждом тесте |
| сложная маршрутизация, валидация, документация (OpenAPI) | фреймворк или генерация кода | ручная проверка каждого поля |

Сравнение с аналогами: С версии Go 1.22 стандартный маршрутизатор понимает метод и параметры пути, и многие сервисы обходятся без сторонних. По сравнению с [ASP.NET Core minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.ru.md) и [FastAPI](../../../python/modules/19-web-fastapi/overview.ru.md) Go требует вручную разбирать тело и писать ответы, зато даёт один бинарник без среды выполнения. Принципы API — в [system design](../../../system-design/modules/05-api-design/overview.ru.md). Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что вернёт сервер на `DELETE /users/42`, если зарегистрирован только `GET /users/{id}`?
2. Почему `client.Get` на ответ 404 не возвращает `err`?
3. Что произойдёт без `return` после `writeJSON(... 400 ...)` в обработчике?

<details>
<summary>Ответы</summary>

1. `405 Method Not Allowed`: путь известен, метод нет; неизвестный путь даёт `404` (проверено в разделе про маршруты).
2. Ответ 404 — корректный HTTP-ответ: ошибка возвращается только при сбое транспорта или тайм-ауте. Код состояния проверяют сами.
3. Выполнение пойдёт дальше и дозапишет второй ответ: статус уже отправлен, второй `WriteHeader` игнорируется, в тело попадёт лишний JSON; это классическая ошибка.

</details>

## Итоги

- Обработчик — `ServeHTTP(w, r)`; `ServeMux` выбирает его по методу и пути, параметры читают через `r.PathValue`.
- JSON-API задаёт заголовок `Content-Type` до `WriteHeader`, ограничивает тело `MaxBytesReader` и проверяет вход (400, 413, 422).
- У клиента всегда задают тайм-аут или контекст; тело ответа закрывают и дочитывают; код 404 — не ошибка.
- Middleware — функция `func(http.Handler) http.Handler`; цепочки строятся вложением.
- У сервера задают `ReadHeaderTimeout`, остановку выполняют `Shutdown(ctx)`, а `ErrServerClosed` — штатный результат `Serve`.

**Дальше:** как работать с реляционной базой данных из Go — `database/sql`, транзакции, пул соединений — в [модуле 13](../13-databases/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [10 · Синхронизация и context](../../modules/10-synchronization-and-context/overview.ru.md)
- [11 · Ввод-вывод и кодирование](../../modules/11-io-and-encoding/overview.ru.md)
- [Проектирование API](../../../system-design/modules/05-api-design/overview.ru.md)
- [Minimal API в ASP.NET Core](../../../csharp/modules/14-aspnet-core-minimal-api/overview.ru.md)
- [FastAPI](../../../python/modules/19-web-fastapi/overview.ru.md)

## Источники

- [net/http](https://pkg.go.dev/net/http)
- [Routing enhancements](https://go.dev/blog/routing-enhancements)
- [httptest](https://pkg.go.dev/net/http/httptest)
- [Server.Shutdown](https://pkg.go.dev/net/http#Server.Shutdown)
- [CrossOriginProtection](https://pkg.go.dev/net/http#CrossOriginProtection)
- [Go 1.25 release notes](https://go.dev/doc/go1.25)
