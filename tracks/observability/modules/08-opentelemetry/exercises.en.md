---
title: "Exercises: OpenTelemetry"
lang: en
track: observability
kind: module
doc: exercises
slug: 08-opentelemetry
part: 2
tags: [opentelemetry, otlp, metrics, resource, semantic-conventions]
status: draft
updated: 2026-12-16
---

# Exercises: OpenTelemetry

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. UpDownCounter

Count active orders.

<details><summary>Hint</summary>

The value can fall.

</details>

<details><summary>Solution</summary>

```python
active = meter.create_up_down_counter("shop.orders.active")
active.add(1); active.add(-1)
```

</details>

## 2. The service name

Set the name without code changes.

<details><summary>Hint</summary>

An environment variable.

</details>

<details><summary>Solution</summary>

```bash
OTEL_SERVICE_NAME=checkout python app.py
```

</details>

## 3. Removing an attribute

How to keep `user_id` out of a metric?

<details><summary>Hint</summary>

A view.

</details>

<details><summary>Solution</summary>

```python
View(instrument_name="shop.orders", attribute_keys={"status"})
```

</details>
