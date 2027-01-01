---
title: "08 · Observability: advanced"
lang: en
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

# 08 · Observability: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## Metrics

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

- A **counter** only grows: created orders. Prometheus computes the rate.
- A **histogram** puts time into buckets: three requests longer than 10 ms and shorter than 100. Percentiles are got from the buckets.
- The label `route` is a **template** `/orders/{id}` and not an address. The router fills `r.Pattern` itself.
- Unknown addresses go to one value `unknown`: a robot trying addresses does not create a million series.

Bucket borders are put around what was promised: if 300 ms is promised, a border 0.3 is needed.

The minimum for every service is **RED**: how many requests (Rate), how many errors (Errors), how long they last (Duration). Plus one or two business indicators: orders a minute. Zero orders with green charts is an accident too.

## An error in a span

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

`RecordError` adds an event with the text, `SetStatus` paints the span red. The span's name is constant ("pay"), and what varies is in attributes: otherwise it cannot be grouped. "No money" is an ordinary answer of the bank and is not marked red.

## Through a broker

There is no HTTP header, but a message has its own:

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

For one message handling is made a child of sending. A batch of a hundred has a trace of its own with **links** to the original ones: one parent does not fit here.

In the [outbox](../05-data-and-outbox/overview.en.md) `traceparent` is saved in the table row: time passes between writing and sending, and the context is gone by then.

## The log

- JSON, one line is one event, a constant text and variable fields.
- The level changes on the fly through `slog.LevelVar`, without a restart.
- `LogValue` of a type decides what is shown: an e-mail does not get to the log even if one forgets.
- An error is written once: where it was handled.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| an order number in a label | millions of series, memory | in a span attribute |
| the average time | the worst cases are invisible | p95, p99 |
| `/metrics` on an external port | a leak | a separate port |
| a log at every level | one trouble, five lines | once |
| traces without a service name | everything is "unknown_service" | `OTEL_SERVICE_NAME` |

## Related materials

- [Resilience](../07-resilience/overview.en.md)
- [Observability](../../../observability/overview.en.md)
- [Observability of a Go web service](../../../go-web/modules/12-observability/overview.en.md)
- [Observability of microservices](../../../microservices/modules/09-observability/overview.en.md)

## Sources

- [Prometheus: instrumentation](https://prometheus.io/docs/practices/instrumentation/)
- [client_golang: promhttp](https://pkg.go.dev/github.com/prometheus/client_golang/prometheus/promhttp)
- [OpenTelemetry: messaging spans](https://opentelemetry.io/docs/specs/semconv/messaging/messaging-spans/)
