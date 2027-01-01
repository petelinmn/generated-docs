---
title: "08 · Observability: basics"
lang: en
track: go-microservices
kind: module
doc: basics
slug: 08-observability
part: 2
tags: [go, microservices, observability, opentelemetry, tracing, metrics, slog]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 08 · Observability: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [logs and settings in Go](../../../golang/modules/14-logging-and-configuration/overview.en.md), [the service skeleton](../01-service-skeleton/overview.en.md) · **Time:** ~50 min

## What this module is about

A customer writes: "my order took 9 seconds". The log of orders has thousands of lines, the warehouse has its own, the bank its own, and nothing ties them. By the end of the module the reader can:

- pass a trace number between services;
- add it to the log;
- read a trace and find the slow place.

## Model: a parcel with a waybill

A number is stuck on a parcel. Every warehouse on the way notes: came at 10:00, left at 10:20. The number shows the whole road and the place where the parcel lay. A **trace** is the whole road, a **span** is one note: a name, a start, an end, who called.

```mermaid
flowchart LR
  A["orders: create"] --> B["call stock"] --> C["stock: reserve"] --> D["UPDATE stock"]
```

The number travels in the header `traceparent` (the W3C Trace Context standard):

```text
traceparent: 00-4bf92f3577b34da6a3ce929d0e0e4736-00f067aa0ba902b7-01
                └ trace number                   └ parent         └ record it
```

## Preparation

```text
go mod init shop
go get go.opentelemetry.io/otel go.opentelemetry.io/otel/sdk
go get go.opentelemetry.io/contrib/instrumentation/net/http/otelhttp
```

**OpenTelemetry** is a common standard: the code is written once, and where to send (Jaeger, Tempo, a cloud) is decided by configuration. Here the traces are put into memory to show them without a server.

## One trace through two services

```go
package main

import (
	"context"
	"fmt"
	"io"
	"log/slog"
	"net/http"
	"net/http/httptest"
	"os"

	"go.opentelemetry.io/contrib/instrumentation/net/http/otelhttp"
	"go.opentelemetry.io/otel"
	"go.opentelemetry.io/otel/propagation"
	sdktrace "go.opentelemetry.io/otel/sdk/trace"
	"go.opentelemetry.io/otel/sdk/trace/tracetest"
	"go.opentelemetry.io/otel/trace"
)

// traceHandler adds the number of the current trace to every log line.
type traceHandler struct{ slog.Handler }

func (h traceHandler) Handle(ctx context.Context, r slog.Record) error {
	if span := trace.SpanContextFromContext(ctx); span.IsValid() {
		r.AddAttrs(slog.String("trace", span.TraceID().String()[:6])) // shortened for the lesson
	}
	return h.Handler.Handle(ctx, r)
}

func main() {
	spans := tracetest.NewInMemoryExporter() // in production: otlptracegrpc
	provider := sdktrace.NewTracerProvider(sdktrace.WithSyncer(spans))
	otel.SetTracerProvider(provider)
	otel.SetTextMapPropagator(propagation.TraceContext{})

	log := slog.New(traceHandler{slog.NewTextHandler(os.Stdout, &slog.HandlerOptions{
		ReplaceAttr: func(_ []string, a slog.Attr) slog.Attr {
			if a.Key == slog.TimeKey {
				return slog.Attr{}
			}
			return a
		}})})
	tracer := otel.Tracer("shop")
	byOperation := otelhttp.WithSpanNameFormatter(func(operation string, _ *http.Request) string { return operation })

	stock := httptest.NewServer(otelhttp.NewHandler(http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		_, span := tracer.Start(r.Context(), "UPDATE stock")
		span.End()
		log.InfoContext(r.Context(), "reserved", "service", "stock")
	}), "stock: reserve", byOperation))
	defer stock.Close()

	client := http.Client{Transport: otelhttp.NewTransport(http.DefaultTransport, // puts the trace into the headers
		otelhttp.WithSpanNameFormatter(func(_ string, r *http.Request) string { return "call stock" }))}
	orders := httptest.NewServer(otelhttp.NewHandler(http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		log.InfoContext(r.Context(), "order accepted", "service", "orders")
		req, _ := http.NewRequestWithContext(r.Context(), http.MethodPost, stock.URL, nil)
		resp, err := client.Do(req)
		if err != nil {
			http.Error(w, err.Error(), http.StatusBadGateway)
			return
		}
		defer resp.Body.Close()
		io.Copy(io.Discard, resp.Body)
	}), "orders: create", byOperation))
	defer orders.Close()

	resp, err := http.Post(orders.URL, "", nil)
	if err != nil {
		fmt.Println(err)
		return
	}
	resp.Body.Close()
	provider.ForceFlush(context.Background())

	names := map[trace.SpanID]string{}
	traces := map[trace.TraceID]bool{}
	for _, s := range spans.GetSpans() {
		names[s.SpanContext.SpanID()] = s.Name
		traces[s.SpanContext.TraceID()] = true
	}
	for _, s := range spans.GetSpans() {
		fmt.Printf("%-16s ← %s\n", s.Name, names[s.Parent.SpanID()])
	}
	fmt.Println("traces:", len(traces))
}
```

```text
level=INFO msg="order accepted" service=orders trace=2eb7bd
level=INFO msg=reserved service=stock trace=2eb7bd
UPDATE stock     ← stock: reserve
stock: reserve   ← call stock
call stock       ← orders: create
orders: create   ←
traces: 1
```

The output from the bottom up is the road of the order: `orders: create` → `call stock` → `stock: reserve` → `UPDATE stock`. There is one trace, and the same number stands in the log lines of both services.

Who did what:

- `otelhttp.NewHandler` at the entrance: read the header, opened a span, put it into the context of the request.
- `otelhttp.NewTransport` at the exit: opened a span of the call and wrote the header.
- `SetTextMapPropagator` turns passing on. **Without this line** every service starts its own trace, the most frequent reason of "the traces are not connected".
- `traceHandler` adds the number to lines written through `InfoContext`: an ordinary `Info` does not see the context.
- The program's own span `UPDATE stock` is opened around what may be slow and is always closed.

For gRPC `otelgrpc` does the same: `grpc.StatsHandler(otelgrpc.NewServerHandler())`.

## Sending to a server

Instead of `tracetest` one puts `otlptracegrpc.New(ctx)` and `sdktrace.WithBatcher`: spans go in batches. The address is in the variable `OTEL_EXPORTER_OTLP_ENDPOINT`, the service name in `OTEL_SERVICE_NAME`. At a [stop](../01-service-skeleton/overview.en.md) call `provider.Shutdown(ctx)`, otherwise the last batch is lost.

To see it on the screen: `docker run -p 16686:16686 -p 4317:4317 jaegertracing/jaeger:latest`, then `localhost:16686`.

## When to use

| | A log | Metrics | Traces |
|---|---|---|---|
| answers | what happened | how many, how fast | where in the chain |
| the price grows | with the load | with the number of series | with the load, sampling helps |
| stored for | weeks | months | days |

**Does not fit:** one program without neighbours: a log and metrics are enough.

## Try it yourself

<details>
<summary>Remove `otel.SetTextMapPropagator`.</summary>


There are two traces, and the warehouse has its own number in the log.


</details>

<details>
<summary>Replace `r.Context()` with `context.Background()` in the outgoing request.</summary>


The same: the tie is lost because a span lives in the context.


</details>

## Beginner mistakes

- ❌ `log.Info` without a context → ✅ `InfoContext`.
- ❌ Forgetting `span.End()` → ✅ `defer` right after opening.
- ❌ A span for every function → ✅ for the network, the database and long work.
- ❌ An e-mail and a card in attributes → ✅ numbers.

## Summary

- The context carries a trace inside a program, a header between programs.
- The trace number in the log ties everything.
- One begins with ready wrappers and adds own spans when needed.

**Next:** how the warehouse learns that it was called by orders is in [module 09](../09-security/overview.en.md).

## Related materials

- [Resilience](../07-resilience/overview.en.md)
- [Observability](../../../observability/overview.en.md)
- [Observability of a Go web service](../../../go-web/modules/12-observability/overview.en.md)
- [Observability of microservices](../../../microservices/modules/09-observability/overview.en.md)

## Sources

- [OpenTelemetry: Go](https://opentelemetry.io/docs/languages/go/getting-started/)
- [W3C Trace Context](https://www.w3.org/TR/trace-context/)
- [otelhttp](https://pkg.go.dev/go.opentelemetry.io/contrib/instrumentation/net/http/otelhttp)
