---
title: "Quiz: 08 · Observability"
lang: en
track: go-microservices
kind: module
doc: quiz
slug: 08-observability
part: 2
tags: [go, microservices, observability, opentelemetry, tracing, metrics, slog]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Quiz: 08 · Observability

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is a span?

- A) the whole road of a request
- B) one operation with a start and an end
- C) a log line
- D) a trace server

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 How does the trace number get from orders to the warehouse?

- A) through a database
- B) in the header `traceparent`
- C) in the body of the request
- D) through the trace server

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 The traces of two services are not connected. Name a frequent reason.

<details>
<summary>Answer</summary>


`otel.SetTextMapPropagator` was not called or the outgoing request was created without the context of the incoming one. → [Basics](basics.en.md)


</details>

## 4. 🟢 Why does `log.Info` not show the trace number?

<details>
<summary>Answer</summary>


It does not get the context. `InfoContext` is needed. → [Basics](basics.en.md)


</details>

## 5. 🟢 Where to open your own span?

- A) in every function
- B) around a database, the network and long work
- C) only in `main`
- D) nowhere

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 6. 🟡 Which label is dangerous?

- A) `code`
- B) `route`
- C) `order_id`
- D) `method`

<details>
<summary>Answer</summary>


**C.** Every order creates a new series. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What is RED?

<details>
<summary>Answer</summary>


The rate of requests, errors, duration: the minimum of service metrics. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 A batch of 100 messages was handled at once. How to tie it with the original traces?

- A) impossible
- B) with links
- C) choose the first as the parent
- D) make 100 `main` spans

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 The bank answered "not enough money". Should the span be painted red?

<details>
<summary>Answer</summary>


No: the service worked correctly, it is an ordinary answer. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 How to keep all traces with errors but not the rest?

<details>
<summary>Answer</summary>


Decide at the end (tail sampling) in the Collector when the trace is gathered. → [Expert](expert.en.md)


</details>

## 11. 🔴 20 routes × 5 codes × 10 copies × 10 buckets. How many series?

- A) 45
- B) 1000
- C) 10,000
- D) 100,000

<details>
<summary>Answer</summary>


**C.** → [Expert](expert.en.md)


</details>

## 12. 🔴 How to get p99 for all copies?

<details>
<summary>Answer</summary>


Add up the histogram buckets of all copies and compute; ready p99 values must not be averaged. → [Expert](expert.en.md)


</details>
