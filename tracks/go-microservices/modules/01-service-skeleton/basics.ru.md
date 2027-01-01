---
title: "01 · Каркас сервиса: базовая теория"
lang: ru
track: go-microservices
kind: module
doc: basics
slug: 01-service-skeleton
part: 1
tags: [go, microservices, configuration, graceful-shutdown]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 01 · Каркас сервиса: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [HTTP-сервисы на Go](../../../golang/modules/12-http-services/overview.ru.md), [context](../../../golang/modules/10-synchronization-and-context/overview.ru.md), [что такое микросервисы](../../../microservices/modules/01-what-are-microservices/overview.ru.md) · **Время:** ~50 мин

## О чём этот модуль

Интернет-магазин чая делят на три сервиса: заказы, склад, оплата. Каждый живёт в контейнере, и платформа вправе остановить его в любую минуту: выпуск новой версии, переезд на другой сервер. Если сервис просто оборвётся, покупатель увидит ошибку посреди заказа. К концу модуля читатель умеет:

- читать настройки и отказываться работать с неверными;
- отвечать платформе, жив ли сервис и готов ли;
- останавливаться, не бросая запросы.

## Модель: лавка в торговом центре

Утром продавец сверяет список: ключ, касса, адрес склада. Чего-то нет — лавка не открывается, и лучше узнать об этом до первого покупателя. Администратор центра заглядывает с двумя вопросами: «вы живы?» и «принимаете покупателей?». Вечером объявляют закрытие: дверь запирают, но тех, кто уже внутри, обслуживают.

```mermaid
flowchart LR
  A["настройки"] -->|неверны| X["выход с ошибкой"]
  A --> B["слушать порт"] --> C["готов"]
  C -->|SIGTERM| D["не готов"] --> E["доделать запросы"] --> F["выход"]
```

## Подготовка

```text
mkdir orders && cd orders
go mod init shop
```

Нужна только стандартная библиотека. Файл `config.go` показан в [обзоре](overview.ru.md). Выводы с сигналами получены в Linux; в Windows запустите пример в WSL или контейнере.

## Настройки

Функция `LoadConfig` получает `getenv` параметром: в программе это `os.Getenv`, в тесте — обычная карта. Она не останавливается на первой ошибке, а собирает все через `errors.Join`.

```bash
go build -o orders .
PORT=tea ./orders || echo "exit code $?"
```

```text
configuration:
PORT: "tea" is not a port
STOCK_URL: is required
exit code 1
```

Обе беды видны сразу. Без проверки сервис запустился бы и упал на первом заказе.

## Обработчики

`handlers.go`:

```go
package main

import (
	"encoding/json"
	"log/slog"
	"net/http"
	"sync/atomic"
	"time"
)

type Server struct {
	log   *slog.Logger
	ready atomic.Bool
}

func (s *Server) Routes() http.Handler {
	mux := http.NewServeMux()
	mux.HandleFunc("GET /livez", func(w http.ResponseWriter, r *http.Request) { w.Write([]byte("ok\n")) })
	mux.HandleFunc("GET /readyz", s.readyz)
	mux.HandleFunc("POST /orders", s.createOrder)
	return mux
}

func (s *Server) readyz(w http.ResponseWriter, r *http.Request) {
	if !s.ready.Load() {
		http.Error(w, "stopping", http.StatusServiceUnavailable)
		return
	}
	w.Write([]byte("ready\n"))
}

func (s *Server) createOrder(w http.ResponseWriter, r *http.Request) {
	select {
	case <-time.After(time.Second): // stands for the work with the warehouse
	case <-r.Context().Done():
		return
	}
	s.log.Info("order created", "number", 1001)
	w.WriteHeader(http.StatusCreated)
	json.NewEncoder(w).Encode(map[string]int{"number": 1001})
}
```

- `/livez` — «процесс жив». Не отвечает — платформа перезапустит контейнер. Здесь **не** проверяют базу: перезапуск сервиса её не вылечит.
- `/readyz` — «можно слать запросы». Не готов — платформа уберёт сервис из списка, но не тронет.

## Запуск и остановка

`main.go`:

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"io"
	"log/slog"
	"net"
	"net/http"
	"os"
	"os/signal"
	"strconv"
	"syscall"
	"time"
)

func main() {
	ctx, stop := signal.NotifyContext(context.Background(), os.Interrupt, syscall.SIGTERM)
	defer stop()
	if err := run(ctx, os.Getenv, os.Stdout); err != nil {
		fmt.Fprintln(os.Stderr, err)
		os.Exit(1)
	}
}

func run(ctx context.Context, getenv func(string) string, out io.Writer) error {
	cfg, err := LoadConfig(getenv)
	if err != nil {
		return fmt.Errorf("configuration:\n%w", err)
	}
	log := slog.New(slog.NewTextHandler(out, &slog.HandlerOptions{ReplaceAttr: withoutTime}))

	app := &Server{log: log}
	server := &http.Server{Handler: app.Routes(), ReadHeaderTimeout: 5 * time.Second}
	listener, err := net.Listen("tcp", ":"+strconv.Itoa(cfg.Port))
	if err != nil {
		return err
	}

	failed := make(chan error, 1)
	go func() { failed <- server.Serve(listener) }()
	app.ready.Store(true)
	log.Info("started", "port", cfg.Port)

	select {
	case err := <-failed: // the server fell by itself
		return err
	case <-ctx.Done(): // the system asks to stop
	}

	log.Info("stopping")
	app.ready.Store(false)
	stopCtx, cancel := context.WithTimeout(context.Background(), cfg.StopTimeout)
	defer cancel()
	if err := server.Shutdown(stopCtx); err != nil {
		return fmt.Errorf("shutdown: %w", err)
	}
	if err := <-failed; !errors.Is(err, http.ErrServerClosed) {
		return err
	}
	log.Info("stopped")
	return nil
}

func withoutTime(groups []string, a slog.Attr) slog.Attr { // short lines for the lesson
	if a.Key == slog.TimeKey {
		return slog.Attr{}
	}
	return a
}
```

```bash
STOCK_URL=http://stock ./orders > orders.log & 
pid=$!; sleep 0.5
curl -s localhost:8080/readyz
curl -s -X POST localhost:8080/orders &        # a request that lasts a second
sleep 0.3; kill -TERM $pid                     # as Kubernetes does
wait
cat orders.log
```

```text
ready
{"number":1001}
level=INFO msg=started port=8080
level=INFO msg=stopping
level=INFO msg="order created" number=1001
level=INFO msg=stopped
```

Запрос начат до сигнала и завершён после: покупатель получил номер заказа. Разбор строк `run`:

1. `signal.NotifyContext` превращает SIGTERM в отмену контекста.
2. `net.Listen` отделён от `Serve`: занятый порт — ошибка запуска, а не строка где-то в горутине.
3. `select` ждёт одного из двух: сервер упал сам или попросили остановиться.
4. `Shutdown` закрывает порт и ждёт начатые запросы, но не дольше `StopTimeout`. Для этого нужен **новый** контекст: прежний уже отменён.

## Проверить тестом

`main_test.go`:

```go
package main

import (
	"bytes"
	"context"
	"strings"
	"testing"
	"time"
)

func TestStopsWithoutErrors(t *testing.T) {
	env := map[string]string{"PORT": "8081", "STOCK_URL": "http://stock"}
	ctx, cancel := context.WithTimeout(t.Context(), 200*time.Millisecond) // instead of a signal
	defer cancel()

	var out bytes.Buffer
	if err := run(ctx, func(key string) string { return env[key] }, &out); err != nil {
		t.Fatal(err)
	}
	if !strings.Contains(out.String(), "msg=stopped") {
		t.Fatalf("log: %s", out.String())
	}
}
```

```bash
go test -v . | grep -- ---
```

```text
--- PASS: TestStopsWithoutErrors (0.20s)
```

Сигнал заменён отменой контекста, поэтому тест работает на любой системе.

## Когда использовать

**Подходит:** любой сервис, который запускает платформа.

**Не подходит:** библиотека (настройки — параметры функций), разовая утилита.

| Откуда настройки | Плюс | Минус |
|---|---|---|
| переменные окружения | понимает любая платформа | только строки |
| файл | сложная структура | надо доставить |
| флаги | видны в команде | неудобны в контейнере |
| сервер настроек | меняются на ходу | ещё одна зависимость |

Библиотеки `caarlos0/env` и `koanf` пишут разбор за вас; каркас от этого не меняется.

## Попробуйте сами

<details>
<summary>Поставьте `STOP_TIMEOUT=100ms` и повторите остановку.</summary>


`Shutdown` вернёт `context deadline exceeded`, программа выйдет с кодом 1, запрос оборвётся.


</details>

<details>
<summary>Уберите `app.ready.Store(false)`.</summary>


Один сервер остановится так же. Но балансировщик узнает об остановке позже и успеет прислать запросы на закрытый порт.


</details>

## Ошибки новичка

- ❌ `log.Fatal` в глубине программы → ✅ вернуть ошибку в `run`: иначе `defer` не выполнится.
- ❌ Проверять базу в `/livez` → ✅ только в `/readyz`, и осторожно.
- ❌ `http.ListenAndServe` без таймаутов → ✅ `ReadHeaderTimeout` и `Shutdown`.
- ❌ Глобальная переменная `Config` → ✅ передать нужное в конструктор.

## Итоги

- Неверная настройка — отказ при запуске.
- «Жив» и «готов» отвечают на разные вопросы.
- Остановка — часть обычной работы, её проверяют тестом.

**Дальше:** сервису заказов нужно спросить склад — [модуль 02](../02-grpc/overview.ru.md).

## Связанные материалы

- [gRPC](../02-grpc/overview.ru.md)
- [HTTP-сервисы на Go](../../../golang/modules/12-http-services/overview.ru.md)
- [Надёжность веб-сервиса на Go](../../../go-web/modules/11-reliability/overview.ru.md)
- [Развёртывание микросервисов](../../../microservices/modules/12-deployment/overview.ru.md)

## Источники

- [os/signal: NotifyContext](https://pkg.go.dev/os/signal#NotifyContext)
- [net/http: Server.Shutdown](https://pkg.go.dev/net/http#Server.Shutdown)
- [The Twelve-Factor App: Config](https://12factor.net/config)
