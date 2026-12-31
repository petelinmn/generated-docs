---
title: "12 · Наблюдаемость: продвинутая теория"
lang: ru
track: go-web
kind: module
doc: advanced
slug: 12-observability
part: 3
tags: [go, observability, logging, metrics, tracing, opentelemetry, profiling]
versions: "Go 1.27, client_golang 1.25, OpenTelemetry Go 1.48"
status: draft
updated: 2026-12-31
---

# 12 · Наблюдаемость: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Трассы

Заказ проходит через лавку и склад. **Трасса** — дерево отрезков (**span**), у каждого имя, начало, конец и родитель:

```go
package main

import (
	"context"
	"fmt"
	"net/http"
	"net/http/httptest"
	"time"

	"go.opentelemetry.io/contrib/instrumentation/net/http/otelhttp"
	"go.opentelemetry.io/otel"
	"go.opentelemetry.io/otel/attribute"
	"go.opentelemetry.io/otel/propagation"
	"go.opentelemetry.io/otel/sdk/trace"
	"go.opentelemetry.io/otel/sdk/trace/tracetest"
)

var tracer = otel.Tracer("teastall")

func price(ctx context.Context, tea string) {
	_, span := tracer.Start(ctx, "SELECT price")
	defer span.End()
	span.SetAttributes(attribute.String("tea", tea))
	time.Sleep(10 * time.Millisecond)
}

func main() {
	finished := tracetest.NewInMemoryExporter() // in production: otlptracehttp and WithBatcher
	provider := trace.NewTracerProvider(trace.WithSyncer(finished))
	defer provider.Shutdown(context.Background())
	otel.SetTracerProvider(provider)
	otel.SetTextMapPropagator(propagation.TraceContext{})

	warehouse := httptest.NewServer(otelhttp.NewHandler(http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		price(r.Context(), "Sencha")
		fmt.Fprint(w, "ok")
	}), "warehouse"))
	defer warehouse.Close()

	client := &http.Client{Transport: otelhttp.NewTransport(http.DefaultTransport)}
	shop := otelhttp.NewHandler(http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		request, _ := http.NewRequestWithContext(r.Context(), "GET", warehouse.URL, nil)
		response, err := client.Do(request)
		if err != nil {
			http.Error(w, "warehouse is down", http.StatusBadGateway)
			return
		}
		response.Body.Close()
	}), "shop")
	shop.ServeHTTP(httptest.NewRecorder(), httptest.NewRequest("GET", "/order", nil))
	time.Sleep(50 * time.Millisecond)

	spans := finished.GetSpans()
	traces := map[string]bool{}
	var show func(parent string, depth int)
	show = func(parent string, depth int) {
		for _, span := range spans {
			if span.Parent.SpanID().String() == parent {
				fmt.Printf("%*s%s (%s)\n", depth*2, "", span.Name, span.SpanKind)
				traces[span.SpanContext.TraceID().String()] = true
				show(span.SpanContext.SpanID().String(), depth+1)
			}
		}
	}
	show("0000000000000000", 0)
	fmt.Println("traces:", len(traces))
}
```

```text
GET (server)
  GET (client)
    GET (server)
      SELECT price (internal)
traces: 1
```

- `otelhttp.NewHandler` открывает отрезок на входящий запрос, `otelhttp.NewTransport` — на исходящий и добавляет заголовок `traceparent`. Поэтому склад продолжил ту же трассу: она одна.
- Свой отрезок открывает `tracer.Start(ctx, …)`. Потерянный `ctx` рвёт дерево: отрезок станет отдельной трассой.
- В рабочей программе отрезки отправляют пачками (`trace.WithBatcher`) в коллектор по OTLP, а при остановке вызывают `Shutdown`, иначе последние пропадут.
- Хранят не все: `trace.ParentBased(trace.TraceIDRatioBased(0.1))` оставит десятую часть и не разорвёт трассу между сервисами.

Номер трассы добавляют в журнал той же обёрткой, что и `request_id`: `trace.SpanContextFromContext(ctx).TraceID()`.

## Профили

Процессор занят, а чем — неизвестно. `pprof` собирает срезы работающей программы:

```go
package main

import (
	"fmt"
	"io"
	"net/http"
	"net/http/httptest"
	"net/http/pprof"
	"regexp"
	"strings"
	"time"
)

func report(w http.ResponseWriter, _ *http.Request) {
	result := make(chan string)
	go func() { result <- "ready" }() // nobody reads after the timeout: the goroutine stays forever
	select {
	case text := <-result:
		fmt.Fprint(w, text)
	case <-time.After(0):
	}
}

func main() {
	private := http.NewServeMux() // a separate address, closed from outside
	private.HandleFunc("GET /debug/pprof/", pprof.Index)
	private.HandleFunc("GET /debug/pprof/profile", pprof.Profile)
	private.HandleFunc("GET /debug/pprof/trace", pprof.Trace)
	debug := httptest.NewServer(private)
	defer debug.Close()

	for range 500 {
		report(httptest.NewRecorder(), nil)
	}
	response, err := http.Get(debug.URL + "/debug/pprof/goroutine?debug=1")
	if err != nil {
		panic(err)
	}
	defer response.Body.Close()
	text, _ := io.ReadAll(response.Body)
	leak := regexp.MustCompile(`(?m)^(\d+) @.*\n#\s+\S+\s+(main\.report\S*)`).FindStringSubmatch(string(text))
	fmt.Println("more than 100 goroutines stand in one place:", len(leak) > 0 && len(leak[1]) >= 3)
	fmt.Println(strings.Split(leak[2], "+")[0])
}
```

```text
more than 100 goroutines stand in one place: true
main.report.func1
```

Пятьсот горутин стоят на одной строке: это утечка. Исправление — канал с буфером `make(chan string, 1)`: отправитель закончит, даже если его не слушают.

| Адрес | Что показывает |
|---|---|
| `/debug/pprof/profile?seconds=30` | куда уходит процессор |
| `/debug/pprof/heap` | кто держит память |
| `/debug/pprof/allocs` | кто выделял с начала работы |
| `/debug/pprof/goroutine` | где стоят горутины |
| `/debug/pprof/trace?seconds=5` | работа планировщика по времени |

```bash
go tool pprof -http=:0 "http://127.0.0.1:6060/debug/pprof/profile?seconds=30"
```

`import _ "net/http/pprof"` добавляет эти адреса в `http.DefaultServeMux`. Если им пользуется открытый сервер, профили увидит весь интернет: заведите отдельный порт, как в примере.

## Связанные материалы

- [Middleware](../03-middleware/overview.ru.md)
- [Инструментирование приложений](../../../observability/modules/09-instrumenting-applications/overview.ru.md)
- [Наблюдаемость в Rust](../../../rust-web/modules/11-observability/overview.ru.md)

## Источники

- [OpenTelemetry Go](https://opentelemetry.io/docs/languages/go/instrumentation/)
- [net/http/pprof](https://pkg.go.dev/net/http/pprof)
