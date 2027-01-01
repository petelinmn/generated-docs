---
title: "01 · net/http изнутри"
lang: ru
track: go-web
kind: module
doc: overview
slug: 01-net-http
part: 1
levels: [1, 2, 3, 4]
tags: [golang, net-http, servemux, handler, http-server]
versions: "Go 1.27"
status: draft
updated: 2026-12-30
---

# 01 · net/http изнутри

🌐 **Русский** · [English](overview.en.md)

> Всё HTTP в Go держится на одном интерфейсе `http.Handler`. `ServeMux` выбирает обработчик по шаблону, `Server` принимает соединения и запускает горутину на каждое.

## Коротко

Модуль разбирает стандартную библиотеку: обработчики, шаблоны маршрутов с методами и параметрами, настройку сервера, таймауты и остановку.

## Ключевые идеи

- `Handler` — интерфейс с одним методом `ServeHTTP`.
- Шаблон `ServeMux` включает метод, хост и подстановки.
- Выигрывает более конкретный шаблон, а не объявленный раньше.
- Запросы обрабатываются параллельно: общее состояние защищают.
- Сервер без таймаутов уязвим к медленным клиентам.

## Минимальный пример

```go
package main

import (
	"fmt"
	"io"
	"net"
	"net/http"
)

func main() {
	mux := http.NewServeMux()
	mux.HandleFunc("GET /products/{id}", func(w http.ResponseWriter, r *http.Request) {
		fmt.Fprintf(w, "product %s", r.PathValue("id"))
	})

	listener, err := net.Listen("tcp", "127.0.0.1:0") // a free port
	if err != nil {
		panic(err)
	}
	server := &http.Server{Handler: mux}
	go server.Serve(listener)
	defer server.Close()

	response, err := http.Get("http://" + listener.Addr().String() + "/products/7")
	if err != nil {
		panic(err)
	}
	defer response.Body.Close()
	body, _ := io.ReadAll(response.Body)
	fmt.Println(response.StatusCode, response.Header.Get("Content-Type"), string(body))
}
```

```text
200 text/plain; charset=utf-8 product 7
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| Большинство сервисов | стандартная библиотека |
| Группы маршрутов и готовые middleware | chi, Gin, Echo ([модуль 04](../04-routers-and-frameworks/overview.ru.md)) |
| Связь сервисов по контракту | [gRPC](../../../grpc-and-protobuf/overview.ru.md) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `Handler`, `ServeMux`, шаблоны маршрутов, `Server` |
| [2. Продвинутая теория](advanced.ru.md) | зависимости обработчиков, конфликты маршрутов, таймауты, остановка |
| [3. Экспертная теория](expert.ru.md) | модель сервера, `ResponseWriter`, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-web 01-net-http level 5` |
| 6. Тесты | пока не создан — `/learn go-web 01-net-http level 6` |

## Связанные материалы

- [HTTP-сервисы на Go](../../../golang/modules/12-http-services/overview.ru.md)
- [Интерфейсы Go](../../../golang/modules/04-interfaces/overview.ru.md)
- [Синхронизация и context](../../../golang/modules/10-synchronization-and-context/overview.ru.md)
- [ASP.NET Core](../../../aspnet-core/overview.ru.md)
- [FastAPI](../../../fastapi/overview.ru.md)
- [01 · axum, hyper и Tower (Rust web)](../../../rust-web/modules/01-axum-hyper-tower/overview.ru.md)
