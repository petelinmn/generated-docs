---
title: "12 · Observability: expert"
lang: en
track: go-web
kind: module
doc: expert
slug: 12-observability
part: 3
tags: [go, observability, logging, metrics, tracing, opentelemetry, profiling]
versions: "Go 1.27, client_golang 1.25, OpenTelemetry Go 1.48"
status: draft
updated: 2026-12-31
---

# 12 · Observability: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## The price of a label

Every combination of labels is a separate **series** in the memory of the program and of Prometheus:

```go
package main

import (
	"fmt"

	"github.com/prometheus/client_golang/prometheus"
	"github.com/prometheus/client_golang/prometheus/testutil"
)

func main() {
	byPath := prometheus.NewCounterVec(prometheus.CounterOpts{Name: "by_path_total"}, []string{"path"})
	byRoute := prometheus.NewCounterVec(prometheus.CounterOpts{Name: "by_route_total"}, []string{"route"})
	for id := range 10_000 {
		byPath.WithLabelValues(fmt.Sprintf("/teas/%d", id)).Inc()
		byRoute.WithLabelValues("GET /teas/{id}").Inc()
	}
	fmt.Println("series by path: ", testutil.CollectAndCount(byPath))
	fmt.Println("series by route:", testutil.CollectAndCount(byRoute))
	fmt.Println("value:", testutil.ToFloat64(byRoute.WithLabelValues("GET /teas/{id}")))
}
```

```text
series by path:  10000
series by route: 1
value: 10000
```

A user number, an address, an error text, an order identifier cannot be a label. A histogram multiplies the series by the number of bounds too.

## Histogram bounds

A percentile is computed approximately inside a bound: if the goal is 300 ms, a bound 0.3 must exist. `prometheus.DefBuckets` goes from 5 ms to 10 s. Native histograms of Prometheus choose the bounds themselves: `NativeHistogramBucketFactor: 1.1`; their support is turned on at the server.

## Kinds of metrics

| Kind | What for | PromQL function |
|---|---|---|
| counter | events, only grows | `rate`, `increase` |
| gauge | the current value | as is, `max_over_time` |
| histogram | a distribution | `histogram_quantile` |
| summary | percentiles of one copy | copies cannot be added |

Ready sets: `collectors.NewGoCollector` (goroutines, memory, the garbage collector), `NewProcessCollector`, `NewDBStatsCollector` for a `database/sql` pool.

## The price of a log

- `slog.Debug("x", "data", expensive())` computes `expensive()` even if the level is off. Check `logger.Enabled` or postpone the work in a `slog.LogValuer`.
- `LogAttrs` with ready `slog.Attr`s allocates less memory.
- A frequent event is recorded selectively or turned into a metric.
- The level is changed on the fly through `slog.LevelVar`.

## A goal and an alert

An **SLO** is a promise: 99.9% of requests succeed over 30 days. The rest, 0.1%, is the error budget. An alert fires when the budget is spent too fast and not on every error. More in [observability](../../../observability/overview.en.md).

## Gotchas

- Middleware sees `r.Pattern` only after `next.ServeHTTP` and only if it passed on the same `*http.Request`: `WithContext` creates a copy, read from it.
- `promauto` with a common registry panics on a repeated registration: use a new `NewRegistry` in tests.
- A processor profile shows work and not waiting: waiting requests are looked for in `goroutine`, `block` and traces.
- A profile under load is useful; a `default.pgo` collected from it speeds up the built program (PGO).
- Equal time in the log and metrics needs UTC and synchronized clocks.

## Interview questions

<details>
<summary>How do a log, metrics and traces differ?</summary>


Details of one event, numbers about all, the path of one request.


</details>

<details>
<summary>What is cardinality?</summary>


The number of label combinations; if it grows, the memory runs out.


</details>

<details>
<summary>Why a percentile and not an average?</summary>


An average hides the slow share of requests.


</details>

<details>
<summary>How does a trace pass between services?</summary>


With the header `traceparent` through `context`.


</details>

<details>
<summary>How do you look for a goroutine leak?</summary>


The growth of `go_goroutines` and the `goroutine` profile.


</details>

<details>
<summary>How do you open `pprof` safely?</summary>


A separate port inside the network, access by rights.


</details>

<details>
<summary>What is RED?</summary>


Rate, errors, duration.


</details>

<details>
<summary>How do you lower the price of traces?</summary>


A share at the start or a decision in the collector after the end.


</details>

<details>
<summary>How do you change the log level without a restart?</summary>


`slog.LevelVar` and a closed address.


</details>

<details>
<summary>What do you raise an alert about?</summary>


Harm to users: the error budget is spent fast.


</details>

## Code review checklist

- Messages are constant, data is in fields.
- There are no secrets and personal data.
- Labels have a bounded number of values.
- `ctx` reaches the log, the database and clients.
- `pprof` and `/metrics` are closed from outside.
- Traces are sent on a stop.

## Related materials

- [Middleware](../03-middleware/overview.en.md)
- [Instrumenting applications](../../../observability/modules/09-instrumenting-applications/overview.en.md)
- [Observability in Rust](../../../rust-web/modules/11-observability/overview.en.md)

## Sources

- [Prometheus: metric and label naming](https://prometheus.io/docs/practices/naming/)
- [Go diagnostics](https://go.dev/doc/diagnostics)
- [Profile-guided optimization](https://go.dev/doc/pgo)
