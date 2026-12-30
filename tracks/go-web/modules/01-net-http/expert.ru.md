---
title: "01 · net/http изнутри: экспертная теория"
lang: ru
track: go-web
kind: module
doc: expert
slug: 01-net-http
part: 1
tags: [golang, net-http, servemux, handler, http-server]
versions: "Go 1.27"
status: draft
updated: 2026-12-30
---

# 01 · net/http изнутри: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Модель сервера

```mermaid
flowchart TB
  L["Accept loop"] --> G1["goroutine per connection"]
  G1 --> P["read and parse request"] --> H["handler"] --> F["flush response"]
  F -->|"keep-alive"| P
```

Горутина создаётся на соединение; в HTTP/1.1 запросы одного соединения идут по очереди, в HTTP/2 — параллельно. Обработчики выполняются конкурентно всегда.

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
	"sync"
	"sync/atomic"
)

type Counter struct{ hits atomic.Int64 }

func (c *Counter) ServeHTTP(w http.ResponseWriter, r *http.Request) {
	fmt.Fprint(w, c.hits.Add(1))
}

func main() {
	counter := &Counter{}
	server := httptest.NewServer(counter)
	defer server.Close()

	var wg sync.WaitGroup
	for range 50 {
		wg.Go(func() {
			response, err := http.Get(server.URL)
			if err == nil {
				response.Body.Close()
			}
		})
	}
	wg.Wait()
	fmt.Println(counter.hits.Load())
}
```

```text
50
```

## Подвох: порядок записи

Статус и заголовки уходят при первой записи тела.

```go
package main

import (
	"fmt"
	"log"
	"net/http"
	"net/http/httptest"
	"os"
)

func main() {
	log.SetFlags(0)
	log.SetOutput(os.Stdout)
	handler := http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		fmt.Fprint(w, "body")
		w.Header().Set("X-Late", "1")        // ignored: headers are already sent
		w.WriteHeader(http.StatusTeapot)     // ignored and logged
	})
	server := httptest.NewServer(handler)
	defer server.Close()

	response, _ := http.Get(server.URL)
	defer response.Body.Close()
	fmt.Println(response.StatusCode, response.Header.Get("X-Late") == "")
}
```

```text
http: superfluous response.WriteHeader call from main.main.func1 (main.go:17)
200 true
```

Правило: заголовки, затем `WriteHeader`, затем тело. Сервер пишет предупреждение `superfluous response.WriteHeader call` в свой журнал.

## Подвох: паника в обработчике

```go
package main

import (
	"fmt"
	"io"
	"log"
	"net/http"
	"net/http/httptest"
)

func main() {
	server := httptest.NewUnstartedServer(http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		if r.URL.Path == "/boom" {
			panic("bug")
		}
		fmt.Fprint(w, "alive")
	}))
	server.Config.ErrorLog = log.New(io.Discard, "", 0) // hide the stack trace
	server.Start()
	defer server.Close()

	_, err := http.Get(server.URL + "/boom")
	fmt.Println("request failed:", err != nil)
	response, _ := http.Get(server.URL + "/")
	body, _ := io.ReadAll(response.Body)
	fmt.Println(response.StatusCode, string(body))
}
```

```text
request failed: true
200 alive
```

Паника не роняет процесс: сервер восстанавливается и разрывает соединение, клиент получает ошибку вместо ответа 500. Паника в горутине, запущенной обработчиком, уронит весь процесс.

## ResponseWriter: дополнительные возможности

Через `http.NewResponseController(w)` доступны `Flush`, `Hijack`, установка дедлайнов чтения и записи для конкретного запроса. Это заменяет приведение типов к `http.Flusher` и `http.Hijacker`, которое ломается на обёртках.

## Контекст запроса

`r.Context()` отменяется, когда клиент закрыл соединение, истёк HTTP/2-поток или обработчик вернулся. Работа, которая должна пережить запрос, использует `context.WithoutCancel` и свой таймаут.

## Справочник

| Функция | Назначение |
|---|---|
| `http.Error`, `http.NotFound`, `http.Redirect` | готовые ответы |
| `http.MaxBytesReader`, `MaxBytesHandler` | лимит тела |
| `http.TimeoutHandler` | лимит времени обработчика |
| `http.StripPrefix` | убрать префикс пути |
| `http.FileServerFS`, `ServeFileFS` | статические файлы |
| `http.CrossOriginProtection` | защита от CSRF |
| `httptest.NewRequest`, `NewRecorder`, `NewServer` | тесты |

## Вопросы с собеседований

<details>
<summary>Что такое `http.Handler`?</summary>


Интерфейс с методом `ServeHTTP(ResponseWriter, *Request)`.


</details>

<details>
<summary>Что такое `HandlerFunc`?</summary>


Тип функции с методом `ServeHTTP`: адаптер, превращающий функцию в `Handler`.


</details>

<details>
<summary>Какой шаблон выигрывает при пересечении?</summary>


Более конкретный; если конкретности нет — паника при регистрации.


</details>

<details>
<summary>Как обрабатываются параллельные запросы?</summary>


Горутина на соединение; общее состояние синхронизируют.


</details>

<details>
<summary>Что будет при панике в обработчике?</summary>


Соединение разрывается, процесс живёт.


</details>

<details>
<summary>Почему опасен `http.ListenAndServe`?</summary>


Нет таймаутов: медленные клиенты удерживают соединения.


</details>

<details>
<summary>Что делает `Shutdown`?</summary>


Закрывает слушатели и простаивающие соединения, ждёт активные.


</details>

<details>
<summary>Почему заголовок «не установился»?</summary>


Его задали после начала записи тела.


</details>

<details>
<summary>Зачем `r.Context()`?</summary>


Отменять работу, когда результат уже не нужен.


</details>

<details>
<summary>Почему не `DefaultServeMux`?</summary>


Он глобален: импорт пакета (например, `net/http/pprof`) добавляет маршруты.


</details>

## Чек-лист code review

- Свой `http.Server` с таймаутами.
- `return` после ответа с ошибкой.
- Общее состояние синхронизировано.
- Горутины из обработчика восстанавливаются после паники и имеют свой контекст.
- `Shutdown` дожидаются.

## Связанные материалы

- [HTTP-сервисы на Go](../../../golang/modules/12-http-services/overview.ru.md)
- [Интерфейсы Go](../../../golang/modules/04-interfaces/overview.ru.md)
- [Синхронизация и context](../../../golang/modules/10-synchronization-and-context/overview.ru.md)
- [ASP.NET Core](../../../aspnet-core/overview.ru.md)
- [FastAPI](../../../fastapi/overview.ru.md)

## Источники

- [ResponseController](https://pkg.go.dev/net/http#ResponseController)
- [ResponseWriter](https://pkg.go.dev/net/http#ResponseWriter)
- [Request.Context](https://pkg.go.dev/net/http#Request.Context)
