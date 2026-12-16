---
title: "Retries and resilience: advanced theory"
lang: en
track: grpc-and-protobuf
kind: module
doc: advanced
slug: 09-retries-and-resilience
part: 2
tags: [grpc, retry, hedging, health-check, idempotency]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Retries and resilience: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## When a retry is safe

Retry only transient codes (usually `Unavailable`) and only idempotent operations. For writes add a request identifier and drop duplicates.

## Limits of retries

- the delay grows exponentially with jitter;
- retries fit inside the deadline of the call;
- after response headers are received the call is "committed" and not retried;
- `retryThrottling` stops retries when there are too many failures.

## Hedging

The client sends a copy without waiting for a failure and takes the first answer. It lowers tail latency, raises load and suits only idempotent methods. Retry and hedging are not combined for one method.

## Other resilience

Deadlines, limiting concurrency, rejecting when overloaded (`ResourceExhausted`), a circuit breaker on the client or a proxy.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [gRPC: Retry](https://grpc.io/docs/guides/retry/)
- [gRPC: Request hedging](https://grpc.io/docs/guides/request-hedging/)
- [gRPC: Health checking](https://grpc.io/docs/guides/health-checking/)
- [Transient fault handling with gRPC retries (.NET)](https://learn.microsoft.com/en-us/aspnet/core/grpc/retries)
- [gRPC health checks in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/grpc/health-checks)
