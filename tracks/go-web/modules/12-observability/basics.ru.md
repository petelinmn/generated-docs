---
title: "12 · Наблюдаемость: базовая теория"
lang: ru
track: go-web
kind: module
doc: basics
slug: 12-observability
part: 3
tags: [go, observability, logging, metrics, tracing, opentelemetry, profiling]
versions: "Go 1.27, client_golang 1.25, OpenTelemetry Go 1.48"
status: draft
updated: 2026-12-31
---

# 12 · Наблюдаемость: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 03](../03-middleware/basics.ru.md), [модуль 11](../11-reliability/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Покупатель пишет: «вчера вечером не смог оформить заказ». В журнале — десять тысяч строк «error» без номера и времени. К концу модуля читатель умеет:

- писать журнал, в котором запрос можно найти;
- считать запросы, ошибки и задержку;
- читать показания Prometheus.

## Модель: касса и камеры

**Журнал** — чековая лента: каждое событие отдельно, видно подробности. **Метрики** — счётчик у двери: сколько вошло и сколько ушло без покупки; подробностей нет, зато он дёшев и сразу показывает беду. Начинают с двери, подробности ищут в ленте. Чтобы найти нужный чек, на нём должен быть номер — **номер запроса**.

```mermaid
flowchart LR
  R[request] --> M[middleware]
  M --> L[log: one record with fields]
  M --> C[metrics: counters and histogram]
  L --> S[search by request_id]
  C --> G[graphs and alerts]
```

## Журнал с полями

```go
package main

import (
	"context"
	"crypto/rand"
	"fmt"
	"log/slog"
	"net/http"
	"net/http/httptest"
	"os"
	"time"
)

type requestKey struct{}

// WithRequest adds the request number to every record made with a context.
type WithRequest struct{ slog.Handler }

func (h WithRequest) Handle(ctx context.Context, record slog.Record) error {
	if id, found := ctx.Value(requestKey{}).(string); found {
		record.AddAttrs(slog.String("request_id", id))
	}
	return h.Handler.Handle(ctx, record)
}

func (h WithRequest) WithAttrs(attrs []slog.Attr) slog.Handler {
	return WithRequest{h.Handler.WithAttrs(attrs)}
}

func (h WithRequest) WithGroup(name string) slog.Handler {
	return WithRequest{h.Handler.WithGroup(name)}
}

type statusWriter struct {
	http.ResponseWriter
	status int
}

func (w *statusWriter) WriteHeader(status int) {
	w.status = status
	w.ResponseWriter.WriteHeader(status)
}

func (w *statusWriter) Unwrap() http.ResponseWriter { return w.ResponseWriter }

func access(next http.Handler) http.Handler {
	return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		id := r.Header.Get("X-Request-ID")
		if id == "" {
			id = rand.Text()
		}
		r = r.WithContext(context.WithValue(r.Context(), requestKey{}, id))
		w.Header().Set("X-Request-ID", id)
		wrapped := &statusWriter{ResponseWriter: w, status: 200}
		started := time.Now()
		next.ServeHTTP(wrapped, r)
		slog.InfoContext(r.Context(), "request",
			"method", r.Method, "route", r.Pattern, "status", wrapped.status,
			"ms", time.Since(started).Milliseconds())
	})
}

func main() {
	slog.SetDefault(slog.New(WithRequest{slog.NewJSONHandler(os.Stdout, &slog.HandlerOptions{
		ReplaceAttr: func(_ []string, a slog.Attr) slog.Attr {
			if a.Key == slog.TimeKey { // only to keep the output of the example stable
				return slog.Attr{}
			}
			return a
		},
	})}))

	mux := http.NewServeMux()
	mux.HandleFunc("GET /teas/{id}", func(w http.ResponseWriter, r *http.Request) {
		if r.PathValue("id") == "8" {
			slog.WarnContext(r.Context(), "tea not found", "tea_id", 8)
			http.NotFound(w, r)
			return
		}
		fmt.Fprint(w, "Sencha")
	})
	handler := access(mux)
	for number, path := range []string{"/teas/7", "/teas/8"} {
		r := httptest.NewRequest("GET", path, nil)
		r.Header.Set("X-Request-ID", fmt.Sprintf("req-%d", number+1))
		handler.ServeHTTP(httptest.NewRecorder(), r)
	}
}
```

```text
{"level":"INFO","msg":"request","method":"GET","route":"GET /teas/{id}","status":200,"ms":0,"request_id":"req-1"}
{"level":"WARN","msg":"tea not found","tea_id":8,"request_id":"req-2"}
{"level":"INFO","msg":"request","method":"GET","route":"GET /teas/{id}","status":404,"ms":0,"request_id":"req-2"}
```

Разбор:

- `slog` из стандартной библиотеки пишет JSON: поиск по `request_id` и `status` не требует разбора фраз.
- `WithRequest` — обёртка над обработчиком журнала: она достаёт номер из `context` и добавляет в каждую запись. Поэтому номер есть и у «tea not found», хотя обработчик о нём не знает.
- Номер возвращается заголовком `X-Request-ID`: покупатель может назвать его поддержке.
- `route` — шаблон `GET /teas/{id}` из `r.Pattern`, а не адрес: записи группируются.
- Методы `WithAttrs` и `WithGroup` обязательны: без них `logger.With(...)` потеряет обёртку.

Уровни: `Info` — обычное событие, `Warn` — странное, но обработано, `Error` — нужно вмешаться. «Чая нет» — не `Error`.

## Метрики

```bash
go get github.com/prometheus/client_golang
```

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
	"strconv"
	"strings"
	"time"

	"github.com/prometheus/client_golang/prometheus"
	"github.com/prometheus/client_golang/prometheus/promauto"
	"github.com/prometheus/client_golang/prometheus/promhttp"
)

type statusWriter struct {
	http.ResponseWriter
	status int
}

func (w *statusWriter) WriteHeader(status int) {
	w.status = status
	w.ResponseWriter.WriteHeader(status)
}

func (w *statusWriter) Unwrap() http.ResponseWriter { return w.ResponseWriter }

func measure(registry prometheus.Registerer, next http.Handler) http.Handler {
	duration := promauto.With(registry).NewHistogramVec(prometheus.HistogramOpts{
		Name:    "http_request_duration_seconds",
		Help:    "Time to answer a request.",
		Buckets: []float64{0.01, 0.1, 1},
	}, []string{"route", "status"})
	inFlight := promauto.With(registry).NewGauge(prometheus.GaugeOpts{
		Name: "http_requests_in_flight", Help: "Requests being processed now.",
	})
	return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		inFlight.Inc()
		defer inFlight.Dec()
		wrapped := &statusWriter{ResponseWriter: w, status: 200}
		started := time.Now()
		next.ServeHTTP(wrapped, r)
		route := r.Pattern // the template, not the address: the number of label values stays small
		if route == "" {
			route = "unmatched"
		}
		duration.WithLabelValues(route, strconv.Itoa(wrapped.status)).Observe(time.Since(started).Seconds())
	})
}

func main() {
	registry := prometheus.NewRegistry()
	mux := http.NewServeMux()
	mux.HandleFunc("GET /teas/{id}", func(w http.ResponseWriter, r *http.Request) {
		if r.PathValue("id") == "8" {
			http.NotFound(w, r)
			return
		}
		time.Sleep(20 * time.Millisecond)
	})
	app := measure(registry, mux)
	for _, path := range []string{"/teas/7", "/teas/9", "/teas/8", "/wp-admin"} {
		app.ServeHTTP(httptest.NewRecorder(), httptest.NewRequest("GET", path, nil))
	}

	w := httptest.NewRecorder()
	promhttp.HandlerFor(registry, promhttp.HandlerOpts{}).ServeHTTP(w, httptest.NewRequest("GET", "/metrics", nil))
	for line := range strings.Lines(w.Body.String()) {
		if !strings.Contains(line, "_sum") { // seconds differ from run to run
			fmt.Print(line)
		}
	}
}
```

```text
# HELP http_request_duration_seconds Time to answer a request.
# TYPE http_request_duration_seconds histogram
http_request_duration_seconds_bucket{route="GET /teas/{id}",status="200",le="0.01"} 0
http_request_duration_seconds_bucket{route="GET /teas/{id}",status="200",le="0.1"} 2
http_request_duration_seconds_bucket{route="GET /teas/{id}",status="200",le="1"} 2
http_request_duration_seconds_bucket{route="GET /teas/{id}",status="200",le="+Inf"} 2
http_request_duration_seconds_count{route="GET /teas/{id}",status="200"} 2
http_request_duration_seconds_bucket{route="GET /teas/{id}",status="404",le="0.01"} 1
http_request_duration_seconds_bucket{route="GET /teas/{id}",status="404",le="0.1"} 1
http_request_duration_seconds_bucket{route="GET /teas/{id}",status="404",le="1"} 1
http_request_duration_seconds_bucket{route="GET /teas/{id}",status="404",le="+Inf"} 1
http_request_duration_seconds_count{route="GET /teas/{id}",status="404"} 1
http_request_duration_seconds_bucket{route="unmatched",status="404",le="0.01"} 1
http_request_duration_seconds_bucket{route="unmatched",status="404",le="0.1"} 1
http_request_duration_seconds_bucket{route="unmatched",status="404",le="1"} 1
http_request_duration_seconds_bucket{route="unmatched",status="404",le="+Inf"} 1
http_request_duration_seconds_count{route="unmatched",status="404"} 1
# HELP http_requests_in_flight Requests being processed now.
# TYPE http_requests_in_flight gauge
http_requests_in_flight 0
```

Разбор:

- **Гистограмма** считает, сколько ответов уложилось в каждую границу `le`: за 0,1 с — оба. Из неё Prometheus вычисляет перцентили. `_count` — число запросов, поэтому отдельный счётчик не нужен.
- **Gauge** — значение, которое растёт и падает: сколько запросов сейчас в работе.
- `/wp-admin` попал в `unmatched`: чужие адреса не создают новых рядов.
- Prometheus сам раз в несколько секунд забирает страницу `/metrics`.

Три вопроса к любому сервису: сколько запросов, какая доля ошибок, какая задержка. Их называют **RED** (rate, errors, duration). Доля ошибок в запросе PromQL:

```text
sum(rate(http_request_duration_seconds_count{status=~"5.."}[5m]))
  / sum(rate(http_request_duration_seconds_count[5m]))
```

## Когда использовать

| Критерий | `slog` | zap, zerolog | OpenTelemetry Logs |
|---|---|---|---|
| зависимость | нет | есть | есть |
| скорость | хорошая | выше | ниже |
| понимают библиотеки | да | через мост | через мост |

## Попробуйте сами

<details>
<summary>Замените `slog.WarnContext(r.Context(), …)` на `slog.Warn(…)`.</summary>


В записи пропадёт `request_id`: обёртка получит пустой контекст.


</details>

<details>
<summary>Подставьте в метку `r.URL.Path` вместо `r.Pattern`.</summary>


Появится отдельный ряд на каждый чай и на `/wp-admin`. Что из этого выйдет, показывает [экспертная теория](expert.ru.md).


</details>

## Ошибки новичка

- ❌ `log.Printf("error: %v")` → ✅ сообщение постоянно, данные в полях.
- ❌ Записать ошибку на каждом уровне → ✅ один раз, там, где её обработали.
- ❌ Пароль, токен, почта в журнале → ✅ номер пользователя.
- ❌ Средняя задержка → ✅ перцентили: среднее прячет медленных.

## Итоги

- Номер запроса связывает все записи о нём.
- Метрики отвечают «сколько», журнал — «почему».
- Число значений метки должно быть ограничено.

**Дальше:** трассы и профили — [продвинутая теория](advanced.ru.md). Базе данных посвящён трек [Go: базы данных](../../../go-databases/overview.ru.md), а сбору и графикам — [наблюдаемость](../../../observability/overview.ru.md).

## Связанные материалы

- [Middleware](../03-middleware/overview.ru.md)
- [Инструментирование приложений](../../../observability/modules/09-instrumenting-applications/overview.ru.md)
- [Наблюдаемость в Rust](../../../rust-web/modules/11-observability/overview.ru.md)

## Источники

- [log/slog](https://pkg.go.dev/log/slog)
- [Prometheus: instrumenting a Go application](https://prometheus.io/docs/guides/go-application/)
