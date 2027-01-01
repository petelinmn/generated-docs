---
title: "08 · Observability: expert"
lang: en
track: go-microservices
kind: module
doc: expert
slug: 08-observability
part: 2
tags: [go, microservices, observability, opentelemetry, tracing, metrics, slog]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 08 · Observability: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~45 min

## Sampling

Storing all traces is expensive. But if every service tosses a coin itself, the traces come out torn.

```go
package main

import (
	"context"
	"fmt"

	sdktrace "go.opentelemetry.io/otel/sdk/trace"
)

func main() {
	provider := sdktrace.NewTracerProvider(sdktrace.WithSampler(
		sdktrace.ParentBased(sdktrace.TraceIDRatioBased(0.1)))) // one trace in ten
	tracer := provider.Tracer("shop")
	sampled, torn := 0, 0
	for range 10_000 {
		ctx, root := tracer.Start(context.Background(), "order")
		_, child := tracer.Start(ctx, "stock")
		if root.SpanContext().IsSampled() {
			sampled++
		}
		if root.SpanContext().IsSampled() != child.SpanContext().IsSampled() {
			torn++
		}
	}
	fmt.Println("about a tenth:", sampled > 800 && sampled < 1200, "torn traces:", torn)
}
```

```text
about a tenth: true torn traces: 0
```

`ParentBased`: the first one decides, the others read its decision from the header. There are no torn ones.

| Where to decide | Plus | Minus |
|---|---|---|
| at the beginning (head) | simple, cheap | a rare error does not get into the 10% |
| at the end (tail), in the Collector | all errors and slow ones can be kept | needs memory and the trace gathered in one place |

The usual combination: a service writes everything or much, the Collector keeps errors, long ones and 5% of the rest.

## The number of series

A series is every combination of labels. 30 routes, 8 codes, 20 copies, 12 buckets:

30 × 8 × 20 × 12 = 57,600 series from one histogram. Add a label "city" with 100 values, and it is 5.7 million. So every new label is multiplied first.

It is reduced like this: drop extra codes (`2xx`), fewer buckets, native histograms of Prometheus, one series instead of twelve.

## An error budget

The promise: 99.9% of requests succeed over 30 days. So 0.1% is a **budget** that may be spent. The alert is on the speed of spending:

```go
package main

import (
	"fmt"
	"math"
)

// BurnRate shows how many times faster than allowed the error budget is being spent.
func BurnRate(failed, total int, objective float64) float64 {
	if total == 0 {
		return 0
	}
	return float64(failed) / float64(total) / (1 - objective)
}

func main() {
	const objective = 0.999 // one failure in a thousand is allowed
	for _, window := range []struct {
		name          string
		failed, total int
	}{{"quiet hour", 5, 10_000}, {"on the edge", 10, 10_000}, {"accident", 200, 10_000}} {
		rate := BurnRate(window.failed, window.total, objective)
		days := math.Inf(1)
		if rate > 0 {
			days = 30 / rate
		}
		fmt.Printf("%-12s burn rate %.1f, a month's budget lasts %.1f days, wake someone up: %t\n", window.name, rate, days, rate > 14)
	}
}
```

```text
quiet hour   burn rate 0.5, a month's budget lasts 60.0 days, wake someone up: false
on the edge  burn rate 1.0, a month's budget lasts 30.0 days, wake someone up: false
accident     burn rate 20.0, a month's budget lasts 1.5 days, wake someone up: true
```

| Speed | Windows | Action |
|---|---|---|
| 14.4 | 1 hour and 5 minutes | wake someone up: 2% of the budget in an hour |
| 6 | 6 hours and 30 minutes | wake someone up |
| 1 | 3 days | a task for working hours |

The second, short window is needed for the alarm to go out soon after the repair. When the budget is over, releases stop and reliability is repaired.

## Exemplars and profiles

An exemplar is a trace number attached to a histogram bucket: from a peak on a chart it is one click to an example of a slow request. In Go: `ObserveWithExemplar`. Continuous profiling (Pyroscope) adds the answer "which line".

## How much it costs

- A span is microseconds and several hundred bytes. It is not noticeable in a request of 20 ms, and it is in a loop of a million.
- The trace server fell: `WithBatcher` throws the extra away and does not stop orders. Check this on purpose.
- A `debug` log for everyone is often the most expensive item.

## Gotchas

- **Server clocks diverge:** a child "began earlier" than its parent. Synchronisation, NTP.
- **`r.Pattern` is empty before the router:** read it after `next.ServeHTTP`, as in the example.
- **A wrapper of `ResponseWriter`** hides `http.Flusher`: streaming answers break. Add a method `Unwrap`.
- **A goroutine after the answer** with `r.Context()`: the context is cancelled. `context.WithoutCancel` is needed, it keeps the trace.
- **Trace headers from strangers:** start a new trace at the outer border, otherwise an outsider turns on the recording of all their requests.

## Interview questions

<details>
<summary>How does a trace differ from a log?</summary>


It ties operations of different services by time and nesting.


</details>

<details>
<summary>How does the trace number get to a neighbour?</summary>


In the header `traceparent` written by the wrapper of the client.


</details>

<details>
<summary>Traces are not connected. What to check?</summary>


The propagator, passing the context, the wrapper of the client, a proxy that cuts headers.


</details>

<details>
<summary>Why must a customer number not be in a label?</summary>


Every value is a new series.


</details>

<details>
<summary>What is bad about the average time?</summary>


It hides the worst cases; percentiles are watched.


</details>

<details>
<summary>May the p99 of ten copies be averaged?</summary>


No; histogram buckets are added up and computed anew.


</details>

<details>
<summary>Head or tail sampling?</summary>


The first is cheaper, the second keeps errors and slow ones.


</details>

<details>
<summary>What is an error budget?</summary>


The share of failures allowed by the promise.


</details>

<details>
<summary>What to put an alarm on?</summary>


On the speed of spending the budget: it is the customer's trouble.


</details>

<details>
<summary>How to tie a batch of messages with the original traces?</summary>


With links.


</details>

## Code review checklist

- Outgoing calls are wrapped, the context is passed.
- The log is written with the context, without personal data.
- Labels are counted: the product of values is sensible.
- Spans are closed, errors are marked.
- A failure of the trace server does not hinder work.
- The data are sent at a stop.

## Related materials

- [Resilience](../07-resilience/overview.en.md)
- [Observability](../../../observability/overview.en.md)
- [Observability of a Go web service](../../../go-web/modules/12-observability/overview.en.md)
- [Observability of microservices](../../../microservices/modules/09-observability/overview.en.md)

## Sources

- [OpenTelemetry: sampling](https://opentelemetry.io/docs/concepts/sampling/)
- [Google SRE Workbook: Alerting on SLOs](https://sre.google/workbook/alerting-on-slos/)
- [Prometheus: histograms and summaries](https://prometheus.io/docs/practices/histograms/)
