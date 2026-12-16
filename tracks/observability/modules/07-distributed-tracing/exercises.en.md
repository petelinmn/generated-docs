---
title: "Exercises: distributed tracing"
lang: en
track: observability
kind: module
doc: exercises
slug: 07-distributed-tracing
part: 2
tags: [observability, tracing, spans, context-propagation, sampling]
status: draft
updated: 2026-12-16
---

# Exercises: distributed tracing

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. An attribute

Add the order number to a span.

<details><summary>Hint</summary>

`set_attribute`.

</details>

<details><summary>Solution</summary>

```python
span.set_attribute("order.id", 42)
```
A high-cardinality attribute is fine in a span, not in a metric label.

</details>

## 2. A queue

Where to call `inject` and `extract` when working with a queue?

<details><summary>Hint</summary>

Sender and receiver.

</details>

<details><summary>Solution</summary>

`inject(message.headers)` before publishing; `extract(message.headers)` in the handler, then a span of kind `CONSUMER` with that context.

</details>

## 3. Errors

All errors and 5% of the rest must be kept. How?

<details><summary>Hint</summary>

Where is the result known?

</details>

<details><summary>Solution</summary>

Tail sampling in the Collector: a policy by the `ERROR` status plus a probabilistic 5%.

</details>
