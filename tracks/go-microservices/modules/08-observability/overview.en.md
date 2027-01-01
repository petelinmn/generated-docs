---
title: "08 · Observability"
lang: en
track: go-microservices
kind: module
doc: overview
slug: 08-observability
part: 2
levels: [1, 2, 3, 4]
tags: [go, microservices, observability, opentelemetry, tracing, metrics, slog]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 08 · Observability

🌐 [Русский](overview.ru.md) · **English**

> One click of a customer goes through three services. A trace ties them into one story, metrics say "how many and how fast", a log says "what exactly".

## In brief

The module connects the order service and the warehouse to OpenTelemetry and Prometheus so that one can find by an order where it was delayed.

## Key ideas

- The trace number is passed in a header from service to service.
- The same number stands in every log line.
- Metric labels have few values: a route, a code, but not an order number.
- Alerts are about the customer's trouble and not about processor load.

## Minimal example

A log line one can search by: a record about a customer without their e-mail:

```go
package main

import (
	"fmt"
	"log/slog"
	"os"
)

type Customer struct {
	ID    int
	Email string
}

// LogValue decides what gets into the log wherever the customer is written.
func (c Customer) LogValue() slog.Value { return slog.GroupValue(slog.Int("id", c.ID)) }

func main() {
	var level slog.LevelVar // can be changed while the service works
	log := slog.New(slog.NewJSONHandler(os.Stdout, &slog.HandlerOptions{Level: &level, ReplaceAttr: func(_ []string, a slog.Attr) slog.Attr {
		if a.Key == slog.TimeKey {
			return slog.Attr{}
		}
		return a
	}}))
	anna := Customer{7, "anna@example.com"}
	log.Debug("not visible yet")
	log.Info("order created", "customer", anna)
	level.Set(slog.LevelDebug)
	log.Debug("details are on", "customer", anna)
	fmt.Println(level.Level())
}
```

```text
{"level":"INFO","msg":"order created","customer":{"id":7}}
{"level":"DEBUG","msg":"details are on","customer":{"id":7}}
DEBUG
```

A trace through two services is in the [basic theory](basics.en.md).

## When to use it and when not

| Question | Means |
|---|---|
| is everything fine now | metrics |
| where was this order delayed | a trace |
| why exactly | a log |
| which line of code heats the processor | a [profile](../../../golang/modules/17-performance-and-profiling/overview.en.md) |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | one trace through two services, a log with the trace number |
| [2. Advanced](advanced.en.md) | Prometheus metrics, errors in spans, a trace through a broker |
| [3. Expert](expert.en.md) | sampling, the number of series, an error budget, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-microservices 08-observability level 5` |
| 6. Tests | not created yet — `/learn go-microservices 08-observability level 6` |

## Related materials

- [Resilience](../07-resilience/overview.en.md)
- [Observability](../../../observability/overview.en.md)
- [Observability of a Go web service](../../../go-web/modules/12-observability/overview.en.md)
- [Observability of microservices](../../../microservices/modules/09-observability/overview.en.md)
