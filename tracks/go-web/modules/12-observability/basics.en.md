---
title: "12 · Observability: basics"
lang: en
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

# 12 · Observability: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 03](../03-middleware/basics.en.md), [module 11](../11-reliability/basics.en.md) · **Time:** ~1 h

## What this module is about

A customer writes: "I could not place an order last night." The log contains ten thousand lines "error" without a number and a time. By the end of the module the reader can:

- write a log in which a request can be found;
- count requests, errors and latency;
- read what Prometheus receives.

## Model: a till and cameras

A **log** is a till roll: every event separately, with details. **Metrics** are a counter at the door: how many came in and how many left without buying; there are no details, but it is cheap and shows trouble at once. You start from the door and look for details in the roll. To find the right receipt it must have a number, the **request number**.

```mermaid
flowchart LR
  R[request] --> M[middleware]
  M --> L[log: one record with fields]
  M --> C[metrics: counters and histogram]
  L --> S[search by request_id]
  C --> G[graphs and alerts]
```

## A log with fields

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

Walkthrough:

- `slog` from the standard library writes JSON: a search by `request_id` and `status` does not need parsing phrases.
- `WithRequest` is a wrapper over a log handler: it takes the number from the `context` and adds it to every record. So "tea not found" has the number too, although the handler does not know about it.
- The number comes back in the header `X-Request-ID`: a customer can name it to the support.
- `route` is the template `GET /teas/{id}` from `r.Pattern` and not the address: records are grouped.
- The methods `WithAttrs` and `WithGroup` are mandatory: without them `logger.With(...)` loses the wrapper.

Levels: `Info` is an ordinary event, `Warn` is strange but handled, `Error` means somebody has to step in. "No such tea" is not an `Error`.

## Metrics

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

Walkthrough:

- A **histogram** counts how many answers fitted every bound `le`: both within 0.1 s. Prometheus computes percentiles from it. `_count` is the number of requests, so a separate counter is not needed.
- A **gauge** is a value that grows and falls: how many requests are in progress now.
- `/wp-admin` got into `unmatched`: foreign addresses do not create new series.
- Prometheus takes the page `/metrics` itself every few seconds.

Three questions to any service: how many requests, what share of errors, what latency. They are called **RED** (rate, errors, duration). The share of errors in PromQL:

```text
sum(rate(http_request_duration_seconds_count{status=~"5.."}[5m]))
  / sum(rate(http_request_duration_seconds_count[5m]))
```

## When to use

| Criterion | `slog` | zap, zerolog | OpenTelemetry Logs |
|---|---|---|---|
| a dependency | no | yes | yes |
| speed | good | higher | lower |
| understood by libraries | yes | through a bridge | through a bridge |

## Try it yourself

<details>
<summary>Replace `slog.WarnContext(r.Context(), …)` with `slog.Warn(…)`.</summary>


`request_id` disappears from the record: the wrapper gets an empty context.


</details>

<details>
<summary>Put `r.URL.Path` into the label instead of `r.Pattern`.</summary>


A separate series appears for every tea and for `/wp-admin`. What comes of it is shown in [expert](expert.en.md).


</details>

## Beginner mistakes

- ❌ `log.Printf("error: %v")` → ✅ the message is constant, the data is in fields.
- ❌ Recording an error at every level → ✅ once, where it was handled.
- ❌ A password, a token, an email in the log → ✅ the user number.
- ❌ Average latency → ✅ percentiles: an average hides the slow ones.

## Summary

- A request number connects all records about it.
- Metrics answer "how many", a log answers "why".
- The number of label values must be bounded.

**Next:** traces and profiles are in [advanced](advanced.en.md). The track [Go: databases](../../../go-databases/overview.en.md) is about the database, and [observability](../../../observability/overview.en.md) is about collecting and graphs.

## Related materials

- [Middleware](../03-middleware/overview.en.md)
- [Instrumenting applications](../../../observability/modules/09-instrumenting-applications/overview.en.md)
- [Observability in Rust](../../../rust-web/modules/11-observability/overview.en.md)

## Sources

- [log/slog](https://pkg.go.dev/log/slog)
- [Prometheus: instrumenting a Go application](https://prometheus.io/docs/guides/go-application/)
