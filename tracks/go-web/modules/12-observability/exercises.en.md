---
title: "Exercises: 12 · Observability"
lang: en
track: go-web
kind: module
doc: exercises
slug: 12-observability
part: 3
tags: [go, observability, logging, metrics, tracing, opentelemetry, profiling]
versions: "Go 1.27, client_golang 1.25, OpenTelemetry Go 1.48"
status: draft
updated: 2026-12-31
---

# Exercises: 12 · Observability

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. A log without secrets

**Task:** make sure that a customer's email and token do not get into the log even if the whole structure is passed there.

<details>
<summary>Hint</summary>


`slog.LogValuer` and `ReplaceAttr`.


</details>

<details>
<summary>Solution</summary>


```go
package main

import (
	"log/slog"
	"os"
)

type Customer struct {
	ID    int
	Email string
	Token string
}

// LogValue decides what of a customer gets into the log.
func (c Customer) LogValue() slog.Value {
	return slog.GroupValue(slog.Int("id", c.ID))
}

func main() {
	logger := slog.New(slog.NewTextHandler(os.Stdout, &slog.HandlerOptions{
		ReplaceAttr: func(_ []string, a slog.Attr) slog.Attr {
			switch a.Key {
			case slog.TimeKey:
				return slog.Attr{}
			case "password", "authorization", "token":
				return slog.String(a.Key, "***")
			}
			return a
		},
	}))
	logger.Info("login", "customer", Customer{7, "anna@example.com", "s3cret"}, "password", "qwerty")
}
```

```text
level=INFO msg=login customer.id=7 password=***
```


</details>

## 2. A metric of the stall

**Task:** count placed orders and revenue by the way of payment. Which kind of metrics and which labels?

<details>
<summary>Solution</summary>


```go
orders := promauto.NewCounterVec(prometheus.CounterOpts{
	Name: "teastall_orders_total", Help: "Orders placed.",
}, []string{"payment"}) // card, cash: a short closed list
revenue := promauto.NewCounterVec(prometheus.CounterOpts{
	Name: "teastall_revenue_cents_total", Help: "Revenue in cents.",
}, []string{"payment"})
```

Counters: they only grow, and `rate` computes the speed. The exact revenue for accounting is taken from the database: a counter is reset on a restart.


</details>

## 3. Find a slow request

**Task:** the 99th percentile grew from 200 ms to 2 s, the average hardly changed. Describe the search.

<details>
<summary>Solution</summary>


Metrics by route: which one grew. Traces of this route longer than a second: which span is long. A database: the query plan and waiting for a connection from the pool. An external service: its latency and retries. If there are no spans but the time passes, a profile and locks. The log by trace number: common features of the slow requests (a large order, one customer).


</details>
