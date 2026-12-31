---
title: "Quiz: 11 · Observability"
lang: en
track: rust-web
kind: module
doc: quiz
slug: 11-observability
part: 3
tags: [rust, axum, tracing, prometheus, opentelemetry, observability]
versions: "Rust 1.101, axum 0.8, tracing 0.1, metrics 0.25, OpenTelemetry 0.33"
status: draft
updated: 2026-12-31
---

# Quiz: 11 · Observability

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 How does a record in a handler get the request number?

- A) the handler passes it to `info!`
- B) from the span opened by the log layer
- C) from the database
- D) from a global variable

<details>
<summary>Answer</summary>


**B.** The fields of a span are added to all records inside it. → [Basics](basics.en.md)


</details>

## 2. 🟢 Why is the label `/orders/{id}` and not `/orders/7`?

<details>
<summary>Answer</summary>


Otherwise there would be as many series as orders. → [Basics](basics.en.md)


</details>

## 3. 🟢 Which metric type is needed for latencies?

<details>
<summary>Answer</summary>


A histogram. → [Basics](basics.en.md)


</details>

## 4. 🟢 Why return the number to the client?

<details>
<summary>Answer</summary>


So that they tell it to support. → [Basics](basics.en.md)


</details>

## 5. 🟢 What is better for an alert: a log or metrics?

<details>
<summary>Answer</summary>


Metrics: cheap and summarized. → [Basics](basics.en.md)


</details>

## 6. 🟡 What is in `traceparent`?

<details>
<summary>Answer</summary>


The version, the trace number, the number of the parent span, flags. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 The supplier answered on the third attempt. Which level?

<details>
<summary>Answer</summary>


`warn`. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 How to turn on `debug` for one module without a rebuild?

<details>
<summary>Answer</summary>


Through `RUST_LOG` and `EnvFilter`. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 What is dangerous about writing the log straight to stdout?

<details>
<summary>Answer</summary>


A slow reader blocks the runtime's threads. → [Expert](expert.en.md)


</details>

## 10. 🔴 Which sampling keeps rare errors?

<details>
<summary>Answer</summary>


The one decided at the tail, in the collector. → [Expert](expert.en.md)


</details>
