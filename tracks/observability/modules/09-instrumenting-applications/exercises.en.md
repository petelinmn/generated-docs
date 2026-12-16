---
title: "Exercises: instrumenting applications"
lang: en
track: observability
kind: module
doc: exercises
slug: 09-instrumenting-applications
part: 2
tags: [observability, instrumentation, dotnet, python, metrics, activity]
status: draft
updated: 2026-12-16
---

# Exercises: instrumenting applications

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Errors

Mark a failed span.

<details><summary>Hint</summary>

`SetStatus`.

</details>

<details><summary>Solution</summary>

```csharp
activity?.SetStatus(ActivityStatusCode.Error, "card declined");
```

</details>

## 2. A gauge

Expose a queue length to Prometheus.

<details><summary>Hint</summary>

`Gauge`.

</details>

<details><summary>Solution</summary>

```python
depth = Gauge("shop_queue_depth", "Jobs waiting", registry=registry)
depth.set(len(queue))
```

</details>

## 3. A factory

Create a `Meter` through DI.

<details><summary>Hint</summary>

`IMeterFactory`.

</details>

<details><summary>Solution</summary>

```csharp
public ShopMetrics(IMeterFactory factory)
{
    var meter = factory.Create("Shop");
    Orders = meter.CreateCounter<int>("shop.orders");
}
```

</details>
