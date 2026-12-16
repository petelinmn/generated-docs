---
title: "Exercises: retries and resilience"
lang: en
track: grpc-and-protobuf
kind: module
doc: exercises
slug: 09-retries-and-resilience
part: 2
tags: [grpc, retry, hedging, health-check, idempotency]
status: draft
updated: 2026-12-16
---

# Exercises: retries and resilience

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Adding a code

Retry `ResourceExhausted` too. What else is needed?

<details><summary>Hint</summary>

Delay.

</details>

<details><summary>Solution</summary>

Add the code to `RetryableStatusCodes` and raise backoff; otherwise the overload grows.

</details>

## 2. Idempotency

How to make `CreateOrder` safe to retry?

<details><summary>Hint</summary>

A request identifier.

</details>

<details><summary>Solution</summary>

A `request_id` field, a unique index in the database; a repeated request returns the order already created.

</details>

## 3. Health of a service

How to check a particular service?

<details><summary>Hint</summary>

The `Service` field.

</details>

<details><summary>Solution</summary>

```csharp
await health.CheckAsync(new HealthCheckRequest { Service = "greet.v1.Greeter" });
```
The service must be mapped to checks in the health settings.

</details>
