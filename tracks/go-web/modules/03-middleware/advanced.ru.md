---
title: "03 · Middleware: продвинутая теория"
lang: ru
track: go-web
kind: module
doc: advanced
slug: 03-middleware
part: 1
tags: [golang, net-http, middleware, logging, recovery]
versions: "Go 1.27"
status: draft
updated: 2026-12-30
---

# 03 · Middleware: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1,5 ч

## Значения в контексте

```go
package main

import (
	"context"
	"fmt"
	"net/http"
	"net/http/httptest"
	"sync/atomic"
)

type requestIDKey struct{} // a private type cannot collide with other packages

func RequestID(ctx context.Context) string {
	id, _ := ctx.Value(requestIDKey{}).(string)
	return id
}

var counter atomic.Int64

func requestID(next http.Handler) http.Handler {
	return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		id := r.Header.Get("X-Request-ID")
		if id == "" {
			id = fmt.Sprintf("req-%d", counter.Add(1))
		}
		w.Header().Set("X-Request-ID", id)
		next.ServeHTTP(w, r.WithContext(context.WithValue(r.Context(), requestIDKey{}, id)))
	})
}

func main() {
	handler := requestID(http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		fmt.Fprint(w, "handled ", RequestID(r.Context()))
	}))
	for _, incoming := range []string{"", "abc"} {
		req := httptest.NewRequest("GET", "/", nil)
		req.Header.Set("X-Request-ID", incoming)
		rec := httptest.NewRecorder()
		handler.ServeHTTP(rec, req)
		fmt.Println(rec.Header().Get("X-Request-ID"), "|", rec.Body.String())
	}
}
```

```text
req-1 | handled req-1
abc | handled abc
```

- Ключ — неэкспортируемый тип, доступ — через функцию.
- В контекст кладут данные запроса (идентификатор, пользователь), а не зависимости вроде базы или журнала.
- `r.WithContext` возвращает копию запроса.
- Принимая чужой идентификатор, ограничивают длину и набор символов: он попадёт в журналы.

## Группы маршрутов

Группы собираются из стандартных средств: вложенный `ServeMux`, `StripPrefix` и своя цепочка.

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
)

func tag(name string) func(http.Handler) http.Handler {
	return func(next http.Handler) http.Handler {
		return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
			w.Header().Add("X-Chain", name)
			next.ServeHTTP(w, r)
		})
	}
}

func main() {
	ok := func(w http.ResponseWriter, r *http.Request) { fmt.Fprint(w, r.URL.Path) }

	admin := http.NewServeMux()
	admin.HandleFunc("GET /stats", ok)

	root := http.NewServeMux()
	root.HandleFunc("GET /products", ok)
	root.Handle("/admin/", tag("admin")(http.StripPrefix("/admin", admin)))
	handler := tag("common")(root)

	for _, path := range []string{"/products", "/admin/stats"} {
		rec := httptest.NewRecorder()
		handler.ServeHTTP(rec, httptest.NewRequest("GET", path, nil))
		fmt.Println(path, rec.Header().Values("X-Chain"), rec.Body.String())
	}
}
```

```text
/products [common] /products
/admin/stats [common admin] /stats
```

`StripPrefix` меняет `r.URL.Path`: вложенный обработчик видит путь без префикса.

## CSRF и CORS

**CSRF** — чужой сайт заставляет браузер пользователя отправить запрос с его cookie. В стандартной библиотеке есть `http.CrossOriginProtection`.

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
)

func main() {
	transfer := http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) { fmt.Fprint(w, "done") })
	protection := http.NewCrossOriginProtection()
	handler := protection.Handler(transfer)

	for _, site := range []string{"same-origin", "cross-site", ""} {
		req := httptest.NewRequest("POST", "/orders", nil)
		if site != "" {
			req.Header.Set("Sec-Fetch-Site", site)
		}
		rec := httptest.NewRecorder()
		handler.ServeHTTP(rec, req)
		fmt.Printf("%q %d\n", site, rec.Code)
	}
}
```

```text
"same-origin" 200
"cross-site" 403
"" 200
```

- Браузер сообщает происхождение в `Sec-Fetch-Site` или `Origin`.
- Запрос без этих заголовков пропускается: он не из браузера.
- `GET`, `HEAD`, `OPTIONS` разрешены всегда, поэтому они не должны менять данные.

**CORS** решает обратную задачу: разрешает чужому сайту читать ответы. Это заголовки `Access-Control-Allow-*` и ответ на предварительный `OPTIONS`; в стандартной библиотеке готового middleware нет. `*` вместе с cookie не работает.

## Обёртка ResponseWriter и потоки

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
)

type wrapper struct{ http.ResponseWriter }

type unwrapping struct{ http.ResponseWriter }

func (u unwrapping) Unwrap() http.ResponseWriter { return u.ResponseWriter }

func main() {
	var w http.ResponseWriter = httptest.NewRecorder()
	_, direct := w.(http.Flusher)
	_, wrapped := http.ResponseWriter(wrapper{w}).(http.Flusher)
	fmt.Println("type assertion:", direct, wrapped)
	fmt.Println("controller, no Unwrap:", http.NewResponseController(wrapper{w}).Flush())
	fmt.Println("controller, Unwrap:", http.NewResponseController(unwrapping{w}).Flush())
}
```

```text
type assertion: true false
controller, no Unwrap: feature not supported
controller, Unwrap: <nil>
```

Обёртка скрывает необязательные интерфейсы. Метод `Unwrap` возвращает их через `ResponseController`.

## Ограничение нагрузки

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
	"time"
)

func inFlight(max int, next http.Handler) http.Handler {
	slots := make(chan struct{}, max)
	return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		select {
		case slots <- struct{}{}:
			defer func() { <-slots }()
			next.ServeHTTP(w, r)
		default:
			w.Header().Set("Retry-After", "1")
			http.Error(w, "busy", http.StatusServiceUnavailable)
		}
	})
}

func main() {
	release := make(chan struct{})
	entered := make(chan struct{})
	slow := http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		entered <- struct{}{}
		<-release
	})
	handler := inFlight(1, slow)

	done := make(chan int)
	go func() {
		rec := httptest.NewRecorder()
		handler.ServeHTTP(rec, httptest.NewRequest("GET", "/", nil))
		done <- rec.Code
	}()
	<-entered

	rec := httptest.NewRecorder()
	handler.ServeHTTP(rec, httptest.NewRequest("GET", "/", nil))
	fmt.Println("second:", rec.Code, rec.Header().Get("Retry-After"))
	close(release)
	select {
	case code := <-done:
		fmt.Println("first:", code)
	case <-time.After(time.Second):
		fmt.Println("timeout")
	}
}
```

```text
second: 503 1
first: 200
```

Отказ быстрее, чем очередь, защищает сервис. Ограничение по клиенту требует счётчиков с истечением (пакет `golang.org/x/time/rate`), а на несколько экземпляров — общего хранилища.

## Связанные материалы

- [net/http изнутри](../01-net-http/overview.ru.md)
- [Запросы и ответы](../02-requests-and-responses/overview.ru.md)
- [Синхронизация и context](../../../golang/modules/10-synchronization-and-context/overview.ru.md)
- [Журналирование и конфигурация](../../../golang/modules/14-logging-and-configuration/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)

## Источники

- [CrossOriginProtection](https://pkg.go.dev/net/http#CrossOriginProtection)
- [context.WithValue](https://pkg.go.dev/context#WithValue)
- [CORS](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/CORS)
