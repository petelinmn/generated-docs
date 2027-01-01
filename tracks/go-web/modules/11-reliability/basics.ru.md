---
title: "11 · Надёжность: базовая теория"
lang: ru
track: go-web
kind: module
doc: basics
slug: 11-reliability
part: 3
tags: [go, reliability, rate-limiting, graceful-shutdown, circuit-breaker, timeouts]
versions: "Go 1.27, golang.org/x/time"
status: draft
updated: 2026-12-31
---

# 11 · Надёжность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 01](../01-net-http/basics.ru.md), [модуль 03](../03-middleware/basics.ru.md), [модуль 08](../08-http-client/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

В день распродажи к лавке пришло в пять раз больше людей. Сервер старался обслужить всех, память кончилась, и не обслужен был никто. А при каждой выкладке пара заказов терялась на полпути. К концу модуля читатель умеет:

- ограничить частоту и число одновременных запросов;
- задать запросу срок;
- остановить сервер, не бросив начатое.

## Модель: кафе в час пик

У кафе десять столов. Если впустить пятьдесят гостей, официанты запутаются и еды не дождётся никто. Поэтому на входе есть человек, который говорит: «мест нет, зайдите позже», — это **сброс нагрузки** (load shedding). Гостю, который заказывает чай каждую секунду, отвечают: «не так часто» — это **ограничение частоты** (rate limiting). А перед закрытием не выгоняют сидящих: вешают табличку «закрыто», ждут, пока доедят, и гасят свет — это **корректная остановка** (graceful shutdown).

```mermaid
flowchart LR
  R[request] --> L{too often?}
  L -->|yes| E1[429]
  L -->|no| S{a free place?}
  S -->|no| E2[503]
  S -->|yes| T[handler with a deadline]
```

## Подготовка

```bash
go get golang.org/x/time/rate
```

## Не чаще

```go
package main

import (
	"fmt"
	"math"
	"net"
	"net/http"
	"net/http/httptest"
	"strconv"
	"sync"
	"time"

	"golang.org/x/time/rate"
)

type visitor struct {
	limiter *rate.Limiter
	seen    time.Time
}

type Limits struct {
	mu       sync.Mutex
	visitors map[string]*visitor
	every    rate.Limit
	burst    int
}

func (l *Limits) get(key string) *rate.Limiter {
	l.mu.Lock()
	defer l.mu.Unlock()
	now := time.Now()
	for k, v := range l.visitors { // forget those who left
		if now.Sub(v.seen) > 10*time.Minute {
			delete(l.visitors, k)
		}
	}
	v, found := l.visitors[key]
	if !found {
		v = &visitor{limiter: rate.NewLimiter(l.every, l.burst)}
		l.visitors[key] = v
	}
	v.seen = now
	return v.limiter
}

func (l *Limits) Middleware(next http.Handler) http.Handler {
	return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		host, _, _ := net.SplitHostPort(r.RemoteAddr)
		reservation := l.get(host).Reserve()
		if delay := reservation.Delay(); delay > 0 {
			reservation.Cancel() // the token goes back
			w.Header().Set("Retry-After", strconv.Itoa(int(math.Ceil(delay.Seconds()))))
			http.Error(w, "too many requests", http.StatusTooManyRequests)
			return
		}
		next.ServeHTTP(w, r)
	})
}

func main() {
	limits := &Limits{visitors: map[string]*visitor{}, every: rate.Every(2 * time.Second), burst: 3}
	handler := limits.Middleware(http.HandlerFunc(func(w http.ResponseWriter, _ *http.Request) { fmt.Fprint(w, "ok") }))

	for _, address := range []string{"203.0.113.5:1000", "203.0.113.5:1001", "203.0.113.5:1002", "203.0.113.5:1003", "198.51.100.7:5000"} {
		r := httptest.NewRequest("GET", "/teas", nil)
		r.RemoteAddr = address
		w := httptest.NewRecorder()
		handler.ServeHTTP(w, r)
		fmt.Println(address, w.Code, w.Header().Get("Retry-After"))
	}
}
```

```text
203.0.113.5:1000 200 
203.0.113.5:1001 200 
203.0.113.5:1002 200 
203.0.113.5:1003 429 2
198.51.100.7:5000 200
```

Разбор:

- `rate.Limiter` — ведро с жетонами: вмещает 3, новый появляется раз в 2 секунды. Запрос забирает один.
- Четвёртый запрос пришёл к пустому ведру: 429 и `Retry-After: 2`.
- Ведро у каждого адреса своё, другой покупатель не пострадал.
- Старые записи удаляются, иначе карта растёт вечно.

За прокси `RemoteAddr` — адрес прокси, один на всех. Настоящий адрес берут из заголовка, который ставит **ваш** прокси; присланному клиентом `X-Forwarded-For` верить нельзя. Для вошедших пользователей ключ — номер пользователя.

## Не больше сразу

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
	"sync"
	"time"
)

// atMost lets a limited number of requests in; the rest wait briefly and are refused.
func atMost(places int, patience time.Duration, next http.Handler) http.Handler {
	seats := make(chan struct{}, places)
	return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		timer := time.NewTimer(patience)
		defer timer.Stop()
		select {
		case seats <- struct{}{}:
			defer func() { <-seats }()
			next.ServeHTTP(w, r)
		case <-timer.C:
			w.Header().Set("Retry-After", "1")
			http.Error(w, "overloaded", http.StatusServiceUnavailable)
		case <-r.Context().Done():
		}
	})
}

func main() {
	heavy := http.HandlerFunc(func(w http.ResponseWriter, _ *http.Request) { time.Sleep(100 * time.Millisecond) })
	handler := atMost(10, 20*time.Millisecond, heavy)

	var mu sync.Mutex
	counts := map[int]int{}
	var group sync.WaitGroup
	for range 50 {
		group.Go(func() {
			w := httptest.NewRecorder()
			handler.ServeHTTP(w, httptest.NewRequest("GET", "/report", nil))
			mu.Lock()
			counts[w.Code]++
			mu.Unlock()
		})
	}
	group.Wait()
	fmt.Println(counts)
}
```

```text
map[200:10 503:40]
```

Из пятидесяти одновременных запросов обслужены десять, остальные подождали 20 мс и получили 503. Сервер остался быстрым для тех, кого принял. Число мест берут из замера: сколько тяжёлых запросов база выдерживает без роста задержки.

## Срок

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"net/http"
	"net/http/httptest"
	"strings"
	"time"
)

func budget(limit time.Duration, next http.Handler) http.Handler {
	return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		ctx, cancel := context.WithTimeout(r.Context(), limit)
		defer cancel()
		next.ServeHTTP(w, r.WithContext(ctx))
	})
}

func query(ctx context.Context) error { // a database driver behaves like this
	select {
	case <-time.After(200 * time.Millisecond):
		return nil
	case <-ctx.Done():
		return ctx.Err()
	}
}

func main() {
	polite := http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		if err := query(r.Context()); errors.Is(err, context.DeadlineExceeded) {
			http.Error(w, "the database did not answer in time", http.StatusGatewayTimeout)
		}
	})
	deaf := http.HandlerFunc(func(w http.ResponseWriter, _ *http.Request) {
		time.Sleep(200 * time.Millisecond)
		_, err := fmt.Fprint(w, "late")
		fmt.Println("the handler is still running:", err)
	})
	show("context", budget(50*time.Millisecond, polite))
	show("TimeoutHandler", http.TimeoutHandler(deaf, 50*time.Millisecond, "took too long"))
	time.Sleep(200 * time.Millisecond)
}

func show(name string, handler http.Handler) {
	w := httptest.NewRecorder()
	started := time.Now()
	handler.ServeHTTP(w, httptest.NewRequest("GET", "/", nil))
	fmt.Println(name, w.Code, strings.TrimSpace(w.Body.String()), time.Since(started) < 150*time.Millisecond)
}
```

```text
context 504 the database did not answer in time true
TimeoutHandler 503 took too long true
the handler is still running: http: Handler timeout
```

- Первый способ передаёт срок через `context`. Драйвер базы видит его, отменяет запрос и освобождает соединение.
- `http.TimeoutHandler` отвечает клиенту вовремя, но обработчик продолжает работать: последняя строка вывода — его запоздалая запись. Без контекста работа не прекращается, её просто не видно.

## Остановка без потерь

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"io"
	"log"
	"net"
	"net/http"
	"sync/atomic"
	"time"
)

func main() {
	// In a real program: signal.NotifyContext(context.Background(), os.Interrupt, syscall.SIGTERM)
	ctx, stop := context.WithCancel(context.Background())
	var ready atomic.Bool
	ready.Store(true)

	mux := http.NewServeMux()
	mux.HandleFunc("GET /ready", func(w http.ResponseWriter, _ *http.Request) {
		if !ready.Load() {
			w.WriteHeader(http.StatusServiceUnavailable)
		}
	})
	mux.HandleFunc("GET /order", func(w http.ResponseWriter, _ *http.Request) {
		time.Sleep(300 * time.Millisecond)
		fmt.Fprint(w, "order saved")
	})
	server := &http.Server{
		Handler:           mux,
		ReadHeaderTimeout: 5 * time.Second,
		ReadTimeout:       10 * time.Second,
		WriteTimeout:      15 * time.Second,
		IdleTimeout:       time.Minute,
	}
	listener, err := net.Listen("tcp", "127.0.0.1:0")
	if err != nil {
		log.Fatal(err)
	}
	address := "http://" + listener.Addr().String()

	served := make(chan error, 1)
	go func() { served <- server.Serve(listener) }()

	answer := make(chan string, 1)
	go func() { // a customer whose request is in progress during the stop
		response, err := http.Get(address + "/order")
		if err != nil {
			answer <- err.Error()
			return
		}
		defer response.Body.Close()
		body, _ := io.ReadAll(response.Body)
		answer <- string(body)
	}()
	time.Sleep(100 * time.Millisecond)
	stop() // the platform asks to stop

	<-ctx.Done()
	ready.Store(false)
	response, err := http.Get(address + "/ready")
	if err != nil {
		log.Fatal(err)
	}
	response.Body.Close()
	fmt.Println("ready:", response.StatusCode)
	time.Sleep(50 * time.Millisecond) // the balancer needs time to notice

	limited, cancel := context.WithTimeout(context.Background(), 5*time.Second)
	defer cancel()
	fmt.Println("shutdown:", server.Shutdown(limited))
	fmt.Println("customer:", <-answer)
	fmt.Println("server closed:", errors.Is(<-served, http.ErrServerClosed))
	_, err = http.Get(address + "/ready")
	fmt.Println("new requests fail:", err != nil)
}
```

```text
ready: 503
shutdown: <nil>
customer: order saved
server closed: true
new requests fail: true
```

Разбор:

- Платформа посылает `SIGTERM`; `signal.NotifyContext` превращает его в отмену контекста.
- Проверка готовности сразу начинает отвечать 503: балансировщик перестаёт присылать новых.
- Пауза нужна, чтобы он успел это заметить.
- `Shutdown` закрывает приём, ждёт начатые запросы и возвращает `nil`, если успел. Заказ, начатый до сигнала, сохранён.
- `Serve` возвращает `ErrServerClosed` — это не сбой.

Общий срок должен быть меньше того, что даёт платформа: в Kubernetes по умолчанию 30 секунд, потом `SIGKILL`.

## Когда использовать

| Критерий | В программе | Прокси (nginx, Envoy) | API-шлюз |
|---|---|---|---|
| знает пользователя | да | трудно | да |
| общий счёт для копий | через Redis | на копию прокси | да |
| защищает сам сервер | частично | да | да |
| правила рядом с кодом | да | нет | нет |

## Попробуйте сами

<details>
<summary>Уберите паузу перед `Shutdown`, если рядом работает балансировщик.</summary>


Часть запросов получит «connection refused»: балансировщик ещё не знает, что копия уходит.


</details>

<details>
<summary>Поставьте терпение в `atMost` равным секунде.</summary>


Обслужены будут все пятьдесят, но последние подождут полсекунды. Очередь не увеличивает скорость, она меняет отказ на ожидание.


</details>

## Ошибки новичка

- ❌ Один ограничитель на всех → ✅ по клиенту.
- ❌ Бесконечная очередь → ✅ предел и быстрый отказ.
- ❌ `os.Exit` по сигналу → ✅ `Shutdown` со сроком.
- ❌ Сервер без `ReadHeaderTimeout` → ✅ все четыре таймаута.

## Итоги

- Отказ части запросов сохраняет остальные.
- Срок работает, только если его слушают все.
- Остановка — часть обычной работы, а не авария.

**Дальше:** чтобы выбрать пределы, нужно видеть, что происходит, — [модуль 12](../12-observability/overview.ru.md).

## Связанные материалы

- [HTTP-клиент](../08-http-client/overview.ru.md)
- [Надёжность в Rust](../../../rust-web/modules/10-reliability/overview.ru.md)
- [Проектирование систем](../../../system-design/overview.ru.md)

## Источники

- [net/http: Server.Shutdown](https://pkg.go.dev/net/http#Server.Shutdown)
- [golang.org/x/time/rate](https://pkg.go.dev/golang.org/x/time/rate)
