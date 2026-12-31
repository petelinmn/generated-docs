---
title: "03 · Middleware: базовая теория"
lang: ru
track: go-web
kind: module
doc: basics
slug: 03-middleware
part: 1
tags: [golang, net-http, middleware, logging, recovery]
versions: "Go 1.27"
status: draft
updated: 2026-12-30
---

# 03 · Middleware: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 02](../02-requests-and-responses/basics.ru.md), [журналирование в Go](../../../golang/modules/14-logging-and-configuration/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В сервисе «Лавки чая» уже несколько маршрутов, и каждому нужны одни и те же вещи: запись в журнал, проверка доступа, защита от паники. Копировать это в каждый обработчик нельзя. К концу модуля читатель умеет:

- писать middleware и собирать цепочку;
- проверять токен и прерывать обработку;
- записывать метод, маршрут и статус;
- превращать панику в ответ 500.

## Модель: луковица

```mermaid
flowchart LR
  R["request"] --> L["logging"] --> P["recovery"] --> A["auth"] --> H["handler"]
  H -->|"response"| A --> P --> L
```

Запрос проходит слои снаружи внутрь, управление возвращается изнутри наружу. **Middleware** — это один такой слой.

## Цепочка

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
)

type Middleware func(http.Handler) http.Handler

func trace(name string) Middleware {
	return func(next http.Handler) http.Handler {
		return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
			fmt.Println("->", name)
			next.ServeHTTP(w, r)
			fmt.Println("<-", name)
		})
	}
}

// Chain makes the first middleware the outermost one.
func Chain(handler http.Handler, middleware ...Middleware) http.Handler {
	for i := len(middleware) - 1; i >= 0; i-- {
		handler = middleware[i](handler)
	}
	return handler
}

func main() {
	hello := http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) { fmt.Println("handler") })
	handler := Chain(hello, trace("log"), trace("auth"))
	handler.ServeHTTP(httptest.NewRecorder(), httptest.NewRequest("GET", "/", nil))
}
```

```text
-> log
-> auth
handler
<- auth
<- log
```

- `next.ServeHTTP` передаёт запрос дальше.
- Код после него выполняется на обратном пути.
- `Chain` оборачивает с конца, чтобы первый в списке оказался внешним.

## Прервать обработку

```go
package main

import (
	"crypto/subtle"
	"fmt"
	"net/http"
	"net/http/httptest"
	"strings"
)

func requireToken(token string) func(http.Handler) http.Handler {
	return func(next http.Handler) http.Handler {
		return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
			got := strings.TrimPrefix(r.Header.Get("Authorization"), "Bearer ")
			if subtle.ConstantTimeCompare([]byte(got), []byte(token)) != 1 {
				w.Header().Set("WWW-Authenticate", "Bearer")
				http.Error(w, "unauthorized", http.StatusUnauthorized)
				return // next is not called
			}
			next.ServeHTTP(w, r)
		})
	}
}

func main() {
	orders := http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) { fmt.Fprint(w, "orders") })
	handler := requireToken("secret")(orders)
	for _, header := range []string{"", "Bearer wrong", "Bearer secret"} {
		req := httptest.NewRequest("GET", "/orders", nil)
		req.Header.Set("Authorization", header)
		rec := httptest.NewRecorder()
		handler.ServeHTTP(rec, req)
		fmt.Printf("%-16q %d %q\n", header, rec.Code, rec.Body.String())
	}
}
```

```text
""               401 "unauthorized\n"
"Bearer wrong"   401 "unauthorized\n"
"Bearer secret"  200 "orders"
```

- Без `return` защищённый обработчик выполнился бы.
- `ConstantTimeCompare` не даёт угадывать токен по времени ответа.
- 401 — «кто вы?», 403 — «вам нельзя».

Один общий токен годится для примера; настоящая аутентификация использует токены пользователей.

## Журнал и восстановление

`ResponseWriter` не сообщает записанный статус, поэтому его оборачивают.

```go
package main

import (
	"fmt"
	"log/slog"
	"net/http"
	"net/http/httptest"
	"os"
)

// recorder remembers the status and size of the response.
type recorder struct {
	http.ResponseWriter
	status int
	bytes  int
}

func (r *recorder) WriteHeader(status int) {
	if r.status == 0 {
		r.status = status
	}
	r.ResponseWriter.WriteHeader(status)
}

func (r *recorder) Write(data []byte) (int, error) {
	if r.status == 0 {
		r.status = http.StatusOK
	}
	n, err := r.ResponseWriter.Write(data)
	r.bytes += n
	return n, err
}

// Unwrap lets http.ResponseController reach the original writer.
func (r *recorder) Unwrap() http.ResponseWriter { return r.ResponseWriter }

func logging(logger *slog.Logger, next http.Handler) http.Handler {
	return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		rec := &recorder{ResponseWriter: w}
		next.ServeHTTP(rec, r)
		logger.Info("request", "method", r.Method, "route", r.Pattern,
			"status", rec.status, "bytes", rec.bytes)
	})
}

func recovery(logger *slog.Logger, next http.Handler) http.Handler {
	return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		defer func() {
			if value := recover(); value != nil {
				if value == http.ErrAbortHandler {
					panic(value)
				}
				logger.Error("panic", "value", value, "path", r.URL.Path)
				http.Error(w, "internal error", http.StatusInternalServerError)
			}
		}()
		next.ServeHTTP(w, r)
	})
}

func main() {
	options := &slog.HandlerOptions{ReplaceAttr: func(_ []string, a slog.Attr) slog.Attr {
		if a.Key == slog.TimeKey {
			return slog.Attr{} // drop the time to keep the output stable
		}
		return a
	}}
	logger := slog.New(slog.NewTextHandler(os.Stdout, options))

	mux := http.NewServeMux()
	mux.HandleFunc("GET /products/{id}", func(w http.ResponseWriter, r *http.Request) {
		fmt.Fprint(w, "sencha")
	})
	mux.HandleFunc("GET /boom", func(http.ResponseWriter, *http.Request) { panic("nil pointer") })

	handler := logging(logger, recovery(logger, mux))
	for _, path := range []string{"/products/1", "/boom", "/none"} {
		handler.ServeHTTP(httptest.NewRecorder(), httptest.NewRequest("GET", path, nil))
	}
}
```

```text
level=INFO msg=request method=GET route="GET /products/{id}" status=200 bytes=6
level=ERROR msg=panic value="nil pointer" path=/boom
level=INFO msg=request method=GET route="GET /boom" status=500 bytes=15
level=INFO msg=request method=GET route="" status=404 bytes=19
```

Разбор:

- Встроенный `ResponseWriter` даёт методы по умолчанию, переопределены два.
- `r.Pattern` заполняется маршрутизатором: в журнале шаблон, а не конкретный путь.
- У `/none` шаблон пуст.
- Паника превратилась в 500, и журнал это увидел: `recovery` стоит внутри `logging`.
- `http.ErrAbortHandler` пробрасывают дальше: это намеренное прерывание ответа.

## Когда использовать

**Middleware подходит** для поведения, общего для многих маршрутов и не зависящего от их смысла.

**Не подходит** для бизнес-правил конкретной операции: они теряются в цепочке.

## Попробуйте сами

<details>
<summary>Поменяйте местами `logging` и `recovery`. Что изменится?</summary>


При панике строка `request` не запишется: паника пролетит сквозь `logging` мимо вызова `logger.Info` и будет поймана снаружи.


</details>

<details>
<summary>Что напечатает `Chain(hello, trace("auth"), trace("log"))`?</summary>


`-> auth`, `-> log`, `handler`, `<- log`, `<- auth`.


</details>

## Ошибки новичка

- ❌ Забыть `return` после отказа → ✅ не вызывать `next`.
- ❌ Изменять заголовки после `next.ServeHTTP` → ✅ до него.
- ❌ Строковый ключ контекста → ✅ приватный тип.
- ❌ Паника без middleware восстановления → ✅ одно на весь сервис.

## Итоги

- Middleware — функция над `Handler`.
- Первый внешний слой видит всё.
- Статус ловят обёрткой.
- Паника превращается в 500.

**Дальше:** сторонние маршрутизаторы дают группы и готовые middleware поверх той же модели — [модуль 04](../04-routers-and-frameworks/overview.ru.md).

## Связанные материалы

- [net/http изнутри](../01-net-http/overview.ru.md)
- [Запросы и ответы](../02-requests-and-responses/overview.ru.md)
- [Синхронизация и context](../../../golang/modules/10-synchronization-and-context/overview.ru.md)
- [Журналирование и конфигурация](../../../golang/modules/14-logging-and-configuration/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)

## Источники

- [log/slog](https://pkg.go.dev/log/slog)
- [crypto/subtle](https://pkg.go.dev/crypto/subtle)
- [http.ErrAbortHandler](https://pkg.go.dev/net/http#pkg-variables)
