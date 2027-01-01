---
title: "Exercises: 08 · Observability"
lang: en
track: go-microservices
kind: module
doc: exercises
slug: 08-observability
part: 2
tags: [go, microservices, observability, opentelemetry, tracing, metrics, slog]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Exercises: 08 · Observability

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. The speed of spending the budget

**Task:** 99.9% is promised. By the number of failures and requests say how many times faster than allowed the budget is spent and whether it is time to wake the person on duty.

<details>
<summary>Hint</summary>


The share of errors divided by the allowed share.


</details>

<details>
<summary>Solution</summary>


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

With zero requests the function returns 0: there is no alarm at night because of a division by zero. But "no requests at all" deserves a separate alarm.


</details>

## 2. Read a trace

**Task:** where were 9 seconds lost?

```text
orders: create            0 ────────────────────────── 9100 ms
  call stock             10 ── 60
  call bank              70 ──────── 3070   error: timeout
  call bank            3270 ──────── 6270   error: timeout
  call bank            6670 ────── 9050
    bank: charge       8900 ─ 9040
```

<details>
<summary>Hint</summary>


Compare the last call and the work of the bank inside it.


</details>

<details>
<summary>Solution</summary>

Two attempts of 3 seconds ended with a timeout, the third waited for more than two seconds, though the bank itself worked for 140 ms. The time went **before** the bank: a queue, a connection, a load balancer. The bank is not slow, it cannot be reached.

Next: metrics of the connection pool and the load balancer, the number of copies of the bank. Separately: a timeout of 3 s with three attempts promises the customer 9 seconds; the common deadline of the request has to be shorter.

</details>

## 3. Choose metrics

**Task:** assign metrics and alarms to the [outbox](../05-data-and-outbox/overview.en.md) sender.

<details>
<summary>Hint</summary>


What does a neighbour notice if the sender stops?


</details>

<details>
<summary>Solution</summary>

- `outbox_oldest_age_seconds`, the age of the oldest unsent one. The alarm: more than 60 s. This is the neighbour's trouble itself.
- `outbox_waiting`, the length of the queue: shows whether we keep up.
- `outbox_sent_total` and `outbox_failed_total{reason}` with a few reasons.
- The duration of a portion is a histogram.

An alarm on the number of errors is not needed: repeats correct them, and if not, the age grows.

</details>
