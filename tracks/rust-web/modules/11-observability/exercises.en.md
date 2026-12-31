---
title: "Exercises: 11 · Observability"
lang: en
track: rust-web
kind: module
doc: exercises
slug: 11-observability
part: 3
tags: [rust, axum, tracing, prometheus, opentelemetry, observability]
versions: "Rust 1.101, axum 0.8, tracing 0.1, metrics 0.25, OpenTelemetry 0.33"
status: draft
updated: 2026-12-31
---

# Exercises: 11 · Observability

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. A domain event

**Task:** count placed orders and their sum.

<details>
<summary>Solution</summary>


```rust
counter!("orders_created_total").increment(1);
counter!("orders_revenue_kopecks_total").increment(u64::from(total));
info!(order = id, total, "order created");
```

The order number goes to the log and not to a label.


</details>

## 2. A panic in the log

**Task:** make a panic get into the log with its place.

<details>
<summary>Hint</summary>


`std::panic::set_hook`.


</details>

<details>
<summary>Solution</summary>


```rust
std::panic::set_hook(Box::new(|info| {
    let place = info.location().map(|l| format!("{}:{}", l.file(), l.line()));
    tracing::error!(place, message = info.payload_as_str(), "panic");
}));
```

The record gets into the current span and receives the request number.


</details>

## 3. Read the metrics

**Task:** in a minute `http_requests_total{status="500"}` grew from 100 to 160, and all requests from 9000 to 12000. What is the share of errors, and is it time to wake the on-call person with a target of 99.9%?

<details>
<summary>Solution</summary>


60 / 3000 = 2%. 0.1% is allowed, the budget is spent 20 times faster than normal: yes, if it lasts longer than a few minutes.


</details>
