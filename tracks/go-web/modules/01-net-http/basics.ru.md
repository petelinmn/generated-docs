---
title: "01 · net/http изнутри: базовая теория"
lang: ru
track: go-web
kind: module
doc: basics
slug: 01-net-http
part: 1
tags: [golang, net-http, servemux, handler, http-server]
versions: "Go 1.27"
status: draft
updated: 2026-12-30
---

# 01 · net/http изнутри: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** Go: [интерфейсы](../../../golang/modules/04-interfaces/basics.ru.md), [горутины](../../../golang/modules/09-goroutines-and-channels/basics.ru.md); HTTP: метод, путь, код ответа · **Время:** ~2 ч

## О чём этот модуль

Интернет-магазину «Лавка чая» нужен сервис, отдающий товары по HTTP. В Go для этого не нужен фреймворк: пакет `net/http` содержит и сервер, и маршрутизатор, и клиент. Первое знакомство было в [модуле 12 трека Go](../../../golang/modules/12-http-services/basics.ru.md), здесь устройство разбирается подробнее. К концу модуля читатель умеет:

- писать обработчики функцией и типом;
- задавать маршруты с методом и параметрами;
- запускать сервер и обращаться к нему;
- проверять обработчики без сети.

## Модель: приёмная и специалисты

**Сервер** (`http.Server`) слушает порт и разбирает запросы. **Маршрутизатор** (`ServeMux`) смотрит на метод и путь и передаёт запрос нужному **обработчику** (handler). Обработчик получает описание запроса `r` и пишет ответ в `w`.

```mermaid
flowchart LR
  C["client"] --> S["http.Server"] --> M["ServeMux"]
  M -->|"GET /products/{id}"| H1["handler: product"]
  M -->|"/health"| H2["handler: health"]
  M -->|"no match"| E["404 / 405"]
```

Интерфейс, на котором всё построено:

```go
type Handler interface {
	ServeHTTP(w http.ResponseWriter, r *http.Request)
}
```

Маршрутизатор сам является `Handler`, и middleware тоже: поэтому части свободно вкладываются друг в друга.

## Первый сервер

Нужен Go 1.27. Пример самодостаточен: поднимает сервер на свободном порту, делает запрос и завершается.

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

Разбор:

- `"GET /products/{id}"` — метод, путь и **подстановка** `{id}`; значение читает `r.PathValue`.
- `127.0.0.1:0` просит операционную систему выбрать свободный порт.
- `server.Serve` блокирует, поэтому запущен в горутине.
- `Content-Type` определён по содержимому: мы его не задавали.
- Тело ответа клиент обязан закрыть.

В обычном сервисе вместо этого пишут `server := &http.Server{Addr: ":8080", Handler: mux}` и `server.ListenAndServe()`.

## Обработчик как тип

Функции хватает для простого случая. Тип с методом `ServeHTTP` удобен, когда обработчику нужны данные.

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
)

// Catalog is a handler with its own data: any type with ServeHTTP is a handler.
type Catalog struct{ names map[string]string }

func (c *Catalog) ServeHTTP(w http.ResponseWriter, r *http.Request) {
	name, ok := c.names[r.PathValue("id")]
	if !ok {
		http.Error(w, "no such product", http.StatusNotFound)
		return
	}
	fmt.Fprint(w, name)
}

func main() {
	mux := http.NewServeMux()
	mux.Handle("GET /products/{id}", &Catalog{names: map[string]string{"1": "Sencha"}})
	mux.HandleFunc("GET /products/new", func(w http.ResponseWriter, r *http.Request) {
		fmt.Fprint(w, "form")
	})
	mux.HandleFunc("/health", func(w http.ResponseWriter, r *http.Request) { fmt.Fprint(w, "ok") })

	for _, target := range []string{"GET /products/1", "GET /products/2", "GET /products/new",
		"POST /products/1", "HEAD /products/1", "DELETE /health", "GET /products/1/"} {
		var method, path string
		fmt.Sscan(target, &method, &path)
		rec := httptest.NewRecorder()
		mux.ServeHTTP(rec, httptest.NewRequest(method, path, nil))
		fmt.Printf("%-18s %d %q allow=%q\n", target, rec.Code, rec.Body.String(), rec.Header().Get("Allow"))
	}
}
```

```text
GET /products/1    200 "Sencha" allow=""
GET /products/2    404 "no such product\n" allow=""
GET /products/new  200 "form" allow=""
POST /products/1   405 "Method Not Allowed\n" allow="GET, HEAD"
HEAD /products/1   200 "Sencha" allow=""
DELETE /health     200 "ok" allow=""
GET /products/1/   404 "404 page not found\n" allow=""
```

`httptest.NewRecorder` записывает ответ в память: сеть не нужна.

Разбор:

- `/products/new` выиграл у `/products/{id}`: он конкретнее, порядок регистрации не важен.
- `POST /products/1` — путь есть, метод не тот: 405 и список `Allow`.
- `HEAD` обслуживается шаблоном `GET`.
- `/health` без метода принимает любой метод.
- Лишний слеш в конце — другой путь: 404.
- `http.Error` пишет код и текст; `return` после него обязателен.

## Когда использовать

**`net/http` подходит:** API и веб-сервисы любого размера, когда достаточно маршрутов и собственных middleware.

**Не хватает:** готовой привязки и проверки тела, групп маршрутов с общими middleware — это добавляют фреймворки.

| Вариант | Что даёт | Цена |
|---|---|---|
| `net/http` | всё нужное, без зависимостей | общие части пишут сами |
| chi | группы и middleware поверх `http.Handler` | зависимость |
| Gin, Echo | привязка, проверка, свой контекст | свой API вместо стандартного |

## Попробуйте сами

<details>
<summary>Что ответит сервер на `GET /products/` в первом примере?</summary>


404: шаблон `/products/{id}` требует непустой сегмент.


</details>

<details>
<summary>Что изменится, если убрать `return` после `http.Error`?</summary>


Обработчик продолжит и допишет пустое имя в тот же ответ: код останется 404, в теле будет текст ошибки. С непустым значением по умолчанию в ответ попали бы лишние данные.


</details>

## Ошибки новичка

- ❌ Забытый `return` после ошибки → ✅ всегда возвращаться.
- ❌ Не закрывать `response.Body` → ✅ `defer response.Body.Close()`.
- ❌ `http.ListenAndServe` без таймаутов в production → ✅ свой `http.Server`.
- ❌ Регистрировать на `http.DefaultServeMux` → ✅ свой `mux`: в глобальный могут добавить маршруты чужие пакеты.

## Итоги

- Всё — `http.Handler`.
- Шаблон включает метод и подстановки; выигрывает более конкретный.
- Сервер обслуживает каждое соединение в своей горутине.
- `httptest` проверяет обработчики без сети.

**Дальше:** как читать JSON, формы и файлы и ограничивать их размер. [Модуль 02](../02-requests-and-responses/overview.ru.md).

## Связанные материалы

- [HTTP-сервисы на Go](../../../golang/modules/12-http-services/overview.ru.md)
- [Интерфейсы Go](../../../golang/modules/04-interfaces/overview.ru.md)
- [Синхронизация и context](../../../golang/modules/10-synchronization-and-context/overview.ru.md)
- [ASP.NET Core](../../../aspnet-core/overview.ru.md)
- [FastAPI](../../../fastapi/overview.ru.md)

## Источники

- [net/http](https://pkg.go.dev/net/http)
- [ServeMux patterns](https://pkg.go.dev/net/http#hdr-Patterns-ServeMux)
- [Routing Enhancements for Go 1.22](https://go.dev/blog/routing-enhancements)
