---
title: "12 · Observability: advanced"
lang: en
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

# 12 · Observability: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## Traces

An order goes through the stall and the warehouse. A **trace** is a tree of segments (**spans**), each has a name, a start, an end and a parent:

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

- `otelhttp.NewHandler` opens a span for an incoming request, `otelhttp.NewTransport` for an outgoing one and adds the header `traceparent`. So the warehouse continued the same trace: there is one.
- Your own span is opened by `tracer.Start(ctx, …)`. A lost `ctx` tears the tree: the span becomes a separate trace.
- In a production program spans are sent in batches (`trace.WithBatcher`) to a collector over OTLP, and `Shutdown` is called on a stop, otherwise the last ones are lost.
- Not all are kept: `trace.ParentBased(trace.TraceIDRatioBased(0.1))` leaves a tenth and does not tear a trace between services.

The trace number is added to the log with the same wrapper as `request_id`: `trace.SpanContextFromContext(ctx).TraceID()`.

## Profiles

The processor is busy, and it is unknown with what. `pprof` collects snapshots of a running program:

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

Five hundred goroutines stand at one line: this is a leak. The fix is a channel with a buffer `make(chan string, 1)`: the sender finishes even if nobody listens.

| Address | What it shows |
|---|---|
| `/debug/pprof/profile?seconds=30` | where the processor goes |
| `/debug/pprof/heap` | who holds memory |
| `/debug/pprof/allocs` | who has allocated since the start |
| `/debug/pprof/goroutine` | where goroutines stand |
| `/debug/pprof/trace?seconds=5` | the work of the scheduler over time |

```bash
go tool pprof -http=:0 "http://127.0.0.1:6060/debug/pprof/profile?seconds=30"
```

`import _ "net/http/pprof"` adds these addresses to `http.DefaultServeMux`. If an open server uses it, the whole internet sees the profiles: set up a separate port as in the example.

## Related materials

- [Middleware](../03-middleware/overview.en.md)
- [Instrumenting applications](../../../observability/modules/09-instrumenting-applications/overview.en.md)
- [Observability in Rust](../../../rust-web/modules/11-observability/overview.en.md)

## Sources

- [OpenTelemetry Go](https://opentelemetry.io/docs/languages/go/instrumentation/)
- [net/http/pprof](https://pkg.go.dev/net/http/pprof)
