---
title: "08 · Наблюдаемость: продвинутая теория"
lang: ru
track: go-microservices
kind: module
doc: advanced
slug: 08-observability
part: 2
tags: [go, microservices, observability, opentelemetry, tracing, metrics, slog]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 08 · Наблюдаемость: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Метрики

```go
package main

import (
	"fmt"
	"io"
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
	code int
}

func (w *statusWriter) WriteHeader(code int) { w.code = code; w.ResponseWriter.WriteHeader(code) }

func Measure(registry prometheus.Registerer, next http.Handler) http.Handler {
	duration := promauto.With(registry).NewHistogramVec(prometheus.HistogramOpts{
		Name: "http_request_duration_seconds", Help: "Time to answer.",
		Buckets: []float64{0.01, 0.1, 1},
	}, []string{"route", "code"})
	return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		start := time.Now()
		sw := &statusWriter{w, http.StatusOK}
		next.ServeHTTP(sw, r)
		route := r.Pattern // the template and not the address: /orders/{id}
		if route == "" {
			route = "unknown"
		}
		duration.WithLabelValues(route, strconv.Itoa(sw.code)).Observe(time.Since(start).Seconds())
	})
}

func main() {
	registry := prometheus.NewRegistry()
	created := promauto.With(registry).NewCounter(prometheus.CounterOpts{Name: "orders_created_total", Help: "Created orders."})

	mux := http.NewServeMux()
	mux.HandleFunc("POST /orders", func(w http.ResponseWriter, r *http.Request) { created.Inc() })
	mux.HandleFunc("GET /orders/{id}", func(w http.ResponseWriter, r *http.Request) { time.Sleep(20 * time.Millisecond) })
	app := httptest.NewServer(Measure(registry, mux))
	defer app.Close()
	metrics := httptest.NewServer(promhttp.HandlerFor(registry, promhttp.HandlerOpts{}))
	defer metrics.Close()

	http.Post(app.URL+"/orders", "", nil)
	for id := range 3 {
		http.Get(fmt.Sprintf("%s/orders/%d", app.URL, id))
	}
	http.Get(app.URL + "/favicon.ico")

	resp, err := http.Get(metrics.URL)
	if err != nil {
		fmt.Println(err)
		return
	}
	defer resp.Body.Close()
	text, _ := io.ReadAll(resp.Body)
	for line := range strings.Lines(string(text)) {
		if strings.HasPrefix(line, "orders_") || strings.Contains(line, "_count") || strings.Contains(line, `{id}",le=`) {
			fmt.Print(line)
		}
	}
}
```

```text
http_request_duration_seconds_bucket{code="200",route="GET /orders/{id}",le="0.01"} 0
http_request_duration_seconds_bucket{code="200",route="GET /orders/{id}",le="0.1"} 3
http_request_duration_seconds_bucket{code="200",route="GET /orders/{id}",le="1"} 3
http_request_duration_seconds_bucket{code="200",route="GET /orders/{id}",le="+Inf"} 3
http_request_duration_seconds_count{code="200",route="GET /orders/{id}"} 3
http_request_duration_seconds_count{code="200",route="POST /orders"} 1
http_request_duration_seconds_count{code="404",route="unknown"} 1
orders_created_total 1
```

- **Счётчик** (`Counter`) только растёт: созданные заказы. Скорость считает Prometheus.
- **Гистограмма** раскладывает время по корзинам: три запроса длиннее 10 мс и короче 100. Из корзин получают процентили.
- Метка `route` — **шаблон** `/orders/{id}`, а не адрес. `r.Pattern` заполняет сам маршрутизатор.
- Незнакомые адреса — в одно значение `unknown`: робот, перебирающий адреса, не создаст миллион рядов.

Границы корзин ставят вокруг того, что обещали: обещано 300 мс — нужна граница 0.3.

Минимум для каждого сервиса — **RED**: сколько запросов (Rate), сколько ошибок (Errors), сколько длятся (Duration). Плюс один-два показателя дела: заказы в минуту. Нулевые заказы при зелёных графиках — тоже авария.

## Ошибка в спане

```go
package main

import (
	"context"
	"errors"
	"fmt"

	"go.opentelemetry.io/otel/attribute"
	"go.opentelemetry.io/otel/codes"
	sdktrace "go.opentelemetry.io/otel/sdk/trace"
	"go.opentelemetry.io/otel/sdk/trace/tracetest"
)

func main() {
	spans := tracetest.NewInMemoryExporter()
	tracer := sdktrace.NewTracerProvider(sdktrace.WithSyncer(spans)).Tracer("shop")

	pay := func(ctx context.Context) (err error) {
		_, span := tracer.Start(ctx, "pay")
		defer func() {
			if err != nil {
				span.RecordError(err)
				span.SetStatus(codes.Error, "payment failed")
			}
			span.End()
		}()
		span.SetAttributes(attribute.Int("order.number", 1001))
		return errors.New("the bank is busy")
	}
	pay(context.Background())
	s := spans.GetSpans()[0]
	fmt.Println(s.Name, s.Status.Code, s.Status.Description, "|", s.Attributes[0].Key, s.Attributes[0].Value.AsInt64(), "|", s.Events[0].Name)
}
```

```text
pay Error payment failed | order.number 1001 | exception
```

`RecordError` добавляет событие с текстом, `SetStatus` красит спан красным. Имя спана постоянно («pay»), а переменное — в атрибутах: иначе не сгруппировать. «Нет денег» — обычный ответ банка, красным его не помечают.

## Через брокер

Заголовка HTTP нет, но у сообщения есть свои:

```go
package main

import (
	"context"
	"fmt"

	"go.opentelemetry.io/otel"
	"go.opentelemetry.io/otel/propagation"
	sdktrace "go.opentelemetry.io/otel/sdk/trace"
	"go.opentelemetry.io/otel/trace"
)

type Message struct {
	Headers map[string]string
	Body    string
}

func main() {
	otel.SetTracerProvider(sdktrace.NewTracerProvider())
	otel.SetTextMapPropagator(propagation.TraceContext{})
	tracer := otel.Tracer("shop")

	ctx, sending := tracer.Start(context.Background(), "send orders.created", trace.WithSpanKind(trace.SpanKindProducer))
	msg := Message{Headers: map[string]string{}, Body: "1001"}
	otel.GetTextMapPropagator().Inject(ctx, propagation.MapCarrier(msg.Headers))
	sending.End()
	fmt.Println("header parts:", len(msg.Headers["traceparent"]) == 55)

	// another service, perhaps an hour later
	from := otel.GetTextMapPropagator().Extract(context.Background(), propagation.MapCarrier(msg.Headers))
	_, child := tracer.Start(from, "process orders.created", trace.WithSpanKind(trace.SpanKindConsumer))
	fmt.Println("the same trace:", child.SpanContext().TraceID() == sending.SpanContext().TraceID())

	_, linked := tracer.Start(context.Background(), "process a batch", trace.WithLinks(trace.LinkFromContext(from)))
	fmt.Println("its own trace with a link:", linked.SpanContext().TraceID() != sending.SpanContext().TraceID())
}
```

```text
header parts: true
the same trace: true
its own trace with a link: true
```

Для одного сообщения обработку делают ребёнком отправки. Для пачки из сотни — своя трасса со **ссылками** (links) на исходные: один родитель тут не подходит.

В [outbox](../05-data-and-outbox/overview.ru.md) `traceparent` сохраняют в строке таблицы: между записью и отправкой проходит время, и контекста уже нет.

## Журнал

- JSON, одна строка — одно событие, постоянный текст и переменные поля.
- Уровень меняется на ходу через `slog.LevelVar`, без перезапуска.
- `LogValue` у типа решает, что покажут, — почта не попадёт в журнал, даже если забыть.
- Ошибку пишут один раз: там, где её обработали.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| номер заказа в метке | миллионы рядов, память | в атрибут спана |
| среднее время | худшие случаи не видны | p95, p99 |
| `/metrics` на внешнем порту | утечка | отдельный порт |
| журнал на каждом уровне | одна беда — пять строк | один раз |
| трассы без имени сервиса | всё «unknown_service» | `OTEL_SERVICE_NAME` |

## Связанные материалы

- [Устойчивость](../07-resilience/overview.ru.md)
- [Наблюдаемость](../../../observability/overview.ru.md)
- [Наблюдаемость веб-сервиса на Go](../../../go-web/modules/12-observability/overview.ru.md)
- [Наблюдаемость микросервисов](../../../microservices/modules/09-observability/overview.ru.md)

## Источники

- [Prometheus: instrumentation](https://prometheus.io/docs/practices/instrumentation/)
- [client_golang: promhttp](https://pkg.go.dev/github.com/prometheus/client_golang/prometheus/promhttp)
- [OpenTelemetry: messaging spans](https://opentelemetry.io/docs/specs/semconv/messaging/messaging-spans/)
