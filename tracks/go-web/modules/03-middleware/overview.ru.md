---
title: "03 · Middleware"
lang: ru
track: go-web
kind: module
doc: overview
slug: 03-middleware
part: 1
levels: [1, 2, 3, 4]
tags: [golang, net-http, middleware, logging, recovery]
versions: "Go 1.27"
status: draft
updated: 2026-12-30
---

# 03 · Middleware

🌐 **Русский** · [English](overview.en.md)

> Middleware — функция `func(http.Handler) http.Handler`. Она делает что-то до и после следующего обработчика и может не вызывать его вовсе.

## Коротко

Модуль разбирает общую для маршрутов работу: цепочки, проверку токена, журнал запросов, восстановление после паники, идентификатор запроса в контексте и защиту от CSRF.

## Ключевые идеи

- Middleware оборачивает `Handler` и возвращает `Handler`.
- Порядок цепочки определяет поведение.
- Статус ответа узнают через обёртку `ResponseWriter`.
- Данные запроса передают через `context` с приватным ключом.
- Восстановление после паники стоит внутри журнала.

## Минимальный пример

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

## Когда использовать и когда нет

| Задача | Место |
|---|---|
| Журнал, метрики, паника, авторизация | middleware |
| Бизнес-правило одного маршрута | обработчик или сервис |
| Лимиты на весь кластер | шлюз или прокси |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | цепочки, журнал, восстановление после паники |
| [2. Продвинутая теория](advanced.ru.md) | обёртка `ResponseWriter`, контекст, группы, CORS и CSRF |
| [3. Экспертная теория](expert.ru.md) | порядок цепочки, ограничение частоты, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-web 03-middleware level 5` |
| 6. Тесты | пока не создан — `/learn go-web 03-middleware level 6` |

## Связанные материалы

- [net/http изнутри](../01-net-http/overview.ru.md)
- [Запросы и ответы](../02-requests-and-responses/overview.ru.md)
- [Синхронизация и context](../../../golang/modules/10-synchronization-and-context/overview.ru.md)
- [Журналирование и конфигурация](../../../golang/modules/14-logging-and-configuration/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)
- [05 · Ошибки и middleware (FastAPI)](../../../fastapi/modules/05-errors-and-middleware/overview.ru.md)
- [03 · Middleware (Rust web)](../../../rust-web/modules/03-middleware/overview.ru.md)
- [08 · HTTP-клиент (Go web)](../08-http-client/overview.ru.md)
- [10 · WebSocket и потоковые ответы (Go web)](../10-realtime/overview.ru.md)
- [12 · Наблюдаемость (Go web)](../12-observability/overview.ru.md)
