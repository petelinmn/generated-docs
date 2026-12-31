---
title: "11 · Observability: expert"
lang: en
track: rust-web
kind: module
doc: expert
slug: 11-observability
part: 3
tags: [rust, axum, tracing, prometheus, opentelemetry, observability]
versions: "Rust 1.101, axum 0.8, tracing 0.1, metrics 0.25, OpenTelemetry 0.33"
status: draft
updated: 2026-12-31
---

# 11 · Observability: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~40 min

## How tracing works

The macro creates a static description of the call place (a callsite). On the first hit the subscriber decides whether it is interesting, and the answer is remembered: a disabled `debug!` costs one check. The feature `release_max_level_info` removes detailed levels at build time altogether.

A subscriber is composed of layers: `registry().with(fmt).with(otel).with(filter)`. A filter can be hung on one layer: `info` to the log, `debug` to the traces.

## The price of labels

The number of series is the product of the numbers of label values. 5 methods × 40 routes × 10 statuses = 2000, and a histogram multiplies that by the number of buckets. So the status is often not added to a histogram. User numbers never get into labels.

## Sampling

| Way | Where it is decided | Pro and con |
|---|---|---|
| at the head | the first service | cheap; rare errors are lost |
| at the tail | the collector | keeps errors and slow ones; needs memory |

`Sampler::ParentBased(TraceIdRatioBased(0.1))` takes a tenth and respects the caller's decision.

## Gotchas

- The log is written to stdout synchronously: a slow reader stops the runtime's threads. `tracing_appender::non_blocking` moves writing to a separate thread; its `WorkerGuard` must live until the end of `main`.
- `on_response` fires when the headers are ready: an error in the middle of the body does not get there, `on_failure` or `on_eos` catches it.
- A panic does not get into the log by itself: set `panic::set_hook` with `tracing::error!`.
- An error logged at every level of the stack turns into five alerts. It is written once, where it is handled.
- `error = %e` prints only the top message; the chain of causes is `error = ?e` with `anyhow` or a walk over `source()`.
- `#[instrument]` writes all arguments by default, secrets included.
- User text in a log may contain a line break: the JSON format escapes it, the text one does not.

## Interview questions

<details>
<summary>How does a log differ from metrics?</summary>


A log stores events, metrics are summary numbers of a constant size.


</details>

<details>
<summary>What is a request identifier for?</summary>


To link records and let a client refer to their request.


</details>

<details>
<summary>Why must an address not be put into a label?</summary>


Every new value creates a new series.


</details>

<details>
<summary>How does a trace pass to another service?</summary>


Through the `traceparent` header.


</details>

<details>
<summary>Why does the average response time deceive?</summary>


It hides the slow tail; percentiles are looked at.


</details>

<details>
<summary>A counter or a gauge for the number of errors?</summary>


A counter: the rate is computed from its growth.


</details>

<details>
<summary>What is tail sampling?</summary>


The collector waits for the whole trace and keeps the interesting ones.


</details>

<details>
<summary>What does a disabled `debug!` cost?</summary>


One check; it can be removed at build time altogether.


</details>

<details>
<summary>Why are the last spans lost?</summary>


They are sent in batches: a `shutdown` before exit is needed.


</details>

<details>
<summary>At which level to log a 404?</summary>


`info` or lower: it is the client's error.


</details>

## Code review checklist

- Records contain fields and not glued strings.
- Secrets and personal data are excluded.
- Labels have a limited set of values.
- An error is logged once and with its cause.
- Data is sent before exit.

## Related materials

- [Middleware](../03-middleware/overview.en.md)
- [Diagnostics and performance](../../../rust-async/modules/11-diagnostics/overview.en.md)
- [Instrumenting applications](../../../observability/modules/09-instrumenting-applications/overview.en.md)
- [OpenTelemetry](../../../observability/modules/08-opentelemetry/overview.en.md)

## Sources

- [tracing_appender::non_blocking](https://docs.rs/tracing-appender/0.2/tracing_appender/non_blocking/index.html)
- [OpenTelemetry: sampling](https://opentelemetry.io/docs/concepts/sampling/)
- [Prometheus: naming and labels](https://prometheus.io/docs/practices/naming/)
