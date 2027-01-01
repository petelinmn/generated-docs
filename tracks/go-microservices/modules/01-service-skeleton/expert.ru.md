---
title: "01 · Каркас сервиса: экспертная теория"
lang: ru
track: go-microservices
kind: module
doc: expert
slug: 01-service-skeleton
part: 1
tags: [go, microservices, configuration, graceful-shutdown]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 01 · Каркас сервиса: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Долгие запросы и остановка

`Shutdown` ждёт, но контекст запроса не отменяет: отчёт на пять минут о закрытии не узнает.

```go
package main

import (
	"context"
	"fmt"
	"net"
	"net/http"
	"time"
)

func main() {
	mux := http.NewServeMux()
	mux.HandleFunc("GET /report", func(w http.ResponseWriter, r *http.Request) {
		select {
		case <-time.After(5 * time.Second):
			fmt.Println("handler: done")
		case <-r.Context().Done():
			fmt.Println("handler:", context.Cause(r.Context()))
		}
	})
	base, cancelBase := context.WithCancelCause(context.Background())
	server := &http.Server{Handler: mux, BaseContext: func(net.Listener) context.Context { return base }}
	listener, _ := net.Listen("tcp", "127.0.0.1:0")
	go server.Serve(listener)
	go http.Get("http://" + listener.Addr().String() + "/report")
	time.Sleep(100 * time.Millisecond)

	ctx, cancel := context.WithTimeout(context.Background(), 200*time.Millisecond)
	defer cancel()
	fmt.Println("shutdown:", server.Shutdown(ctx))
	cancelBase(fmt.Errorf("the service is stopping")) // long requests learn about it
	time.Sleep(50 * time.Millisecond)
	fmt.Println("close:", server.Close())
}
```

```text
shutdown: context deadline exceeded
handler: the service is stopping
close: <nil>
```

Своя отмена через `BaseContext` решает это: сначала мягкое ожидание, затем сигнал долгим запросам, затем `Close`. `context.Cause` даёт обработчику настоящую причину.

Чего `Shutdown` **не** ждёт: соединений WebSocket и прочих, забранных через `Hijack`. Их закрывают сами — `RegisterOnShutdown`.

## Порядок завершения

Закрывают в обратном порядке: сначала то, откуда приходит работа, потом то, чем она пользуется.

| Шаг | Что | Почему |
|---|---|---|
| 1 | `ready = false`, пауза | балансировщик перестаёт слать |
| 2 | HTTP и gRPC: мягкая остановка | новых запросов нет |
| 3 | потребители сообщений: дочитать и подтвердить | иначе повтор у соседа |
| 4 | фоновые задачи | outbox отправит остаток |
| 5 | трассы и метрики: `Shutdown` с отправкой | последние данные самые важные |
| 6 | база, брокер | больше никому не нужны |

Обычный `defer` даёт тот же порядок: открыто последним — закрыто первым.

Пауза в первом шаге нужна, потому что платформа рассылает новость об остановке одновременно с сигналом: несколько секунд запросы ещё идут. Подробности — в модуле о поставке.

## Справочник таймаутов сервера

| Поле | Что ограничивает | По умолчанию |
|---|---|---|
| `ReadHeaderTimeout` | чтение заголовков | берётся `ReadTimeout` |
| `ReadTimeout` | весь запрос с телом | нет |
| `WriteTimeout` | до конца ответа | нет |
| `IdleTimeout` | соединение без запросов | берётся `ReadTimeout` |
| `MaxHeaderBytes` | размер заголовков | 1 МБ |
| `http.MaxBytesReader` | размер тела | нет |

«Нет» по умолчанию означает: медленный клиент держит соединение вечно.

## Подвохи

- **Второй Ctrl+C не работает:** `NotifyContext` продолжает ловить сигнал. Вызовите `stop()` сразу после отмены — и второй сигнал завершит процесс.
- **Оболочка вместо программы:** `CMD ./orders` в Dockerfile запускает `sh`, и сигнал получает она. Пишите `["/orders"]`.
- **`ErrServerClosed`** — не ошибка, а обычное завершение.
- **`log.Fatal`** после `defer db.Close()` базу не закроет.
- **Ошибка `Serve` после `Shutdown`** приходит сразу, не дожидаясь запросов: выходить из `main` по ней рано.

## Вопросы с собеседований

<details>
<summary>Чем `/livez` отличается от `/readyz`?</summary>


Первый решает, перезапускать ли процесс; второй — слать ли ему запросы.


</details>

<details>
<summary>Почему нельзя проверять базу в `/livez`?</summary>


Отказ базы перезапустит все копии сервиса сразу и добавит аварии.


</details>

<details>
<summary>Что делает `Server.Shutdown`?</summary>


Закрывает порт и простаивающие соединения, ждёт начатые запросы до срока контекста.


</details>

<details>
<summary>Почему для `Shutdown` нужен новый контекст?</summary>


Исходный уже отменён сигналом: ждать было бы нечего.


</details>

<details>
<summary>Чем `Shutdown` отличается от `Close`?</summary>


Второй рвёт соединения немедленно.


</details>

<details>
<summary>Зачем `run` отдельно от `main`?</summary>


Возвращает ошибку, выполняет `defer`, проверяется тестом.


</details>

<details>
<summary>Один из компонентов упал. Что делать остальным?</summary>


Остановиться: сервис либо работает целиком, либо перезапускается.


</details>

<details>
<summary>Где объявлять интерфейс клиента склада?</summary>


В пакете, который им пользуется.


</details>

<details>
<summary>Что показать в журнале при запуске?</summary>


Версию, порт, настройки без секретов.


</details>

<details>
<summary>Почему не стоит ждать соседей при запуске?</summary>


Они могут ждать вас; надо уметь работать без них и восстанавливаться.


</details>

## Чек-лист code review

- Настройки читаются один раз и проверяются.
- Секреты не печатаются.
- У сервера и клиентов есть таймауты.
- Каждая горутина кем-то ожидается.
- Ресурсы закрываются в обратном порядке.
- Остановка покрыта тестом.

## Связанные материалы

- [gRPC](../02-grpc/overview.ru.md)
- [HTTP-сервисы на Go](../../../golang/modules/12-http-services/overview.ru.md)
- [Надёжность веб-сервиса на Go](../../../go-web/modules/11-reliability/overview.ru.md)
- [Развёртывание микросервисов](../../../microservices/modules/12-deployment/overview.ru.md)

## Источники

- [net/http: Server](https://pkg.go.dev/net/http#Server)
- [Pod lifecycle: termination](https://kubernetes.io/docs/concepts/workloads/pods/pod-lifecycle/#pod-termination)
- [context: Cause](https://pkg.go.dev/context#Cause)
