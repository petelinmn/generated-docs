---
title: "12 · Observability"
lang: en
track: go-web
kind: module
doc: overview
slug: 12-observability
part: 3
levels: [1, 2, 3, 4]
tags: [go, observability, logging, metrics, tracing, opentelemetry, profiling]
versions: "Go 1.27, client_golang 1.25, OpenTelemetry Go 1.48"
status: draft
updated: 2026-12-31
---

# 12 · Observability

🌐 [Русский](overview.ru.md) · **English**

> A log tells what happened to one request. Metrics tell what happens to all of them. A trace tells where a request spent its time.

## In short

The module makes the stall's server visible: the structured log `slog`, Prometheus metrics, OpenTelemetry traces and `pprof` profiles.

## Key ideas

- A log record is fields and not a phrase; every request has a number.
- A metric label is a route template and not an address.
- A trace connects services through the header `traceparent`.
- `pprof` is open only inside the network.
- First a metric says "bad", then a trace says "where", a log says "why".

## Minimal example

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

## When to use it and when not

| Question | Tool |
|---|---|
| how many errors and what latency | metrics |
| why did order 7 fail | the log |
| which of five services is slow | traces |
| what loads the processor, where the memory is | `pprof` |
| who changed the price and when | an audit log in the database |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | the `slog` log, a request number, metrics |
| [2. Advanced](advanced.en.md) | traces, `pprof` profiles |
| [3. Expert](expert.en.md) | the price of labels and logs, kinds of metrics, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-web 12-observability level 5` |
| 6. Tests | not created yet — `/learn go-web 12-observability level 6` |

## Related materials

- [Middleware](../03-middleware/overview.en.md)
- [Instrumenting applications](../../../observability/modules/09-instrumenting-applications/overview.en.md)
- [Observability in Rust](../../../rust-web/modules/11-observability/overview.en.md)
- [08 · Observability (Go microservices)](../../../go-microservices/modules/08-observability/overview.en.md)
