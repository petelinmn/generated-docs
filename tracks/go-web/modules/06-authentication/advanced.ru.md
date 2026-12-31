---
title: "06 · Аутентификация и безопасность: продвинутая теория"
lang: ru
track: go-web
kind: module
doc: advanced
slug: 06-authentication
part: 2
tags: [golang, authentication, sessions, jwt, cors, csrf, tls]
versions: "Go 1.27; golang-jwt 5.4; x/crypto 0.62"
status: draft
updated: 2026-12-31
---

# 06 · Аутентификация и безопасность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## CSRF

**CSRF** — чужая страница заставляет браузер пользователя отправить запрос, и cookie уходит вместе с ним. Начиная с Go 1.25 в стандартной библиотеке есть `http.CrossOriginProtection`.

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
)

func main() {
	protection := http.NewCrossOriginProtection()
	if err := protection.AddTrustedOrigin("https://admin.shop.example"); err != nil {
		panic(err)
	}
	handler := protection.Handler(http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		fmt.Fprint(w, "done")
	}))

	for _, c := range []struct{ method, site, origin string }{
		{"POST", "same-origin", ""},
		{"POST", "cross-site", "https://evil.example"},
		{"POST", "cross-site", "https://admin.shop.example"},
		{"GET", "cross-site", "https://evil.example"},
		{"POST", "", ""}, // not a browser
	} {
		r := httptest.NewRequest(c.method, "https://shop.example/orders", nil)
		if c.site != "" {
			r.Header.Set("Sec-Fetch-Site", c.site)
		}
		if c.origin != "" {
			r.Header.Set("Origin", c.origin)
		}
		rec := httptest.NewRecorder()
		handler.ServeHTTP(rec, r)
		fmt.Printf("%-4s %-11q %-28q %d\n", c.method, c.site, c.origin, rec.Code)
	}
}
```

```text
POST "same-origin" ""                           200
POST "cross-site" "https://evil.example"       403
POST "cross-site" "https://admin.shop.example" 200
GET  "cross-site" "https://evil.example"       200
POST ""          ""                           200
```

- Проверяются заголовки `Sec-Fetch-Site` и `Origin`, токены в формах не нужны.
- `GET`, `HEAD`, `OPTIONS` пропускаются: они не должны менять состояние.
- Запрос без этих заголовков (не из браузера) проходит: CSRF — атака через браузер.

## CORS

CORS **разрешает** другому origin читать ответы; это не защита от CSRF.

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
	"slices"
)

func cors(allowed []string, next http.Handler) http.Handler {
	return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		origin := r.Header.Get("Origin")
		w.Header().Add("Vary", "Origin")
		if slices.Contains(allowed, origin) {
			w.Header().Set("Access-Control-Allow-Origin", origin)
			w.Header().Set("Access-Control-Allow-Credentials", "true")
			if r.Method == http.MethodOptions && r.Header.Get("Access-Control-Request-Method") != "" {
				w.Header().Set("Access-Control-Allow-Methods", "GET, POST")
				w.Header().Set("Access-Control-Allow-Headers", "Content-Type")
				w.WriteHeader(http.StatusNoContent)
				return
			}
		}
		next.ServeHTTP(w, r)
	})
}

func main() {
	api := http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {})
	handler := cors([]string{"https://shop.example"}, api)
	for _, c := range [][2]string{
		{"GET", "https://shop.example"},
		{"GET", "https://evil.example"},
		{"OPTIONS", "https://shop.example"},
	} {
		r := httptest.NewRequest(c[0], "/products", nil)
		r.Header.Set("Origin", c[1])
		if c[0] == "OPTIONS" {
			r.Header.Set("Access-Control-Request-Method", "POST")
		}
		rec := httptest.NewRecorder()
		handler.ServeHTTP(rec, r)
		fmt.Printf("%-7s %-22s %d %q\n", c[0], c[1], rec.Code, rec.Header().Get("Access-Control-Allow-Origin"))
	}
}
```

```text
GET     https://shop.example   200 "https://shop.example"
GET     https://evil.example   200 ""
OPTIONS https://shop.example   204 "https://shop.example"
```

`Vary: Origin` не даёт кэшу отдать ответ для одного origin другому. Отражать любой `Origin` при `Allow-Credentials` нельзя.

## Роли

Аутентификация кладёт пользователя в `context`, авторизация проверяет права — два отдельных слоя ([упражнение 1](exercises.ru.md)). Владение объектом («это мой заказ?») проверяют в запросе к базе.

## TLS

`server.ListenAndServeTLS(cert, key)` включает HTTPS. Часто TLS завершает прокси или балансировщик, тогда приложение доверяет его заголовкам только от него. Автоматические сертификаты даёт `golang.org/x/crypto/acme/autocert`.

## Связанные материалы

- [Валидация и ошибки](../05-validation-and-errors/overview.ru.md)
- [Middleware](../03-middleware/overview.ru.md)
- [Идентификация и доступ](../../../identity/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)

## Источники

- [http.CrossOriginProtection](https://pkg.go.dev/net/http#CrossOriginProtection)
- [MDN: CORS](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/CORS)
- [autocert](https://pkg.go.dev/golang.org/x/crypto/acme/autocert)
