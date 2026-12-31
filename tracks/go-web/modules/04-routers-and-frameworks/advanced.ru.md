---
title: "04 · chi, Gin и Echo: продвинутая теория"
lang: ru
track: go-web
kind: module
doc: advanced
slug: 04-routers-and-frameworks
part: 1
tags: [golang, chi, gin, echo, routing]
versions: "Go 1.27; chi 5.5; Gin 1.13; Echo 5.5"
status: draft
updated: 2026-12-31
---

# 04 · chi, Gin и Echo: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Совместимость в обе стороны

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"

	"github.com/gin-gonic/gin"
)

func main() {
	gin.SetMode(gin.ReleaseMode)
	legacy := http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		fmt.Fprint(w, "from net/http: ", r.URL.Path)
	})

	r := gin.New()
	r.HandleMethodNotAllowed = true
	r.GET("/legacy/*path", gin.WrapH(legacy))

	mux := http.NewServeMux()
	mux.Handle("/", r) // the whole Gin engine is just an http.Handler

	for _, method := range []string{"GET", "PUT"} {
		rec := httptest.NewRecorder()
		mux.ServeHTTP(rec, httptest.NewRequest(method, "/legacy/a/b", nil))
		fmt.Println(method, rec.Code, rec.Body.String())
	}
}
```

```text
GET 200 from net/http: /legacy/a/b
PUT 405 405 method not allowed
```

- `gin.WrapH` подключает готовый `http.Handler` (например, метрики или `pprof`).
- Сам `gin.Engine` можно смонтировать в стандартный `ServeMux`, поэтому переход делают по частям.
- `HandleMethodNotAllowed = true` включает 405.

## Что проверить при переходе

| Поведение | Где различается |
|---|---|
| завершающий слэш | 404, перенаправление или совпадение |
| неизвестный метод | 405 или 404 |
| приоритет статического и параметрического пути | правила у каждого свои |
| восстановление после паники | нужно подключить явно у `gin.New`, chi, Echo |
| формат ошибок | свой у каждого |

Напишите табличный тест «метод, путь, статус» до переезда и прогоните его после.

## Таймауты и остановка

Фреймворк не отменяет настройку сервера: `http.Server` с таймаутами и `Shutdown` используют так же, как в [модуле 01](../01-net-http/basics.ru.md). Методы вроде `r.Run()` удобны для пробы, но не дают этих настроек.

## Связанные материалы

- [net/http изнутри](../01-net-http/overview.ru.md)
- [Middleware](../03-middleware/overview.ru.md)
- [HTTP-сервисы на Go](../../../golang/modules/12-http-services/overview.ru.md)

## Источники

- [gin.WrapH](https://pkg.go.dev/github.com/gin-gonic/gin#WrapH)
- [Engine fields](https://pkg.go.dev/github.com/gin-gonic/gin#Engine)
- [chi: Mount](https://pkg.go.dev/github.com/go-chi/chi/v5#Mux.Mount)
