---
title: "Retries and resilience: expert theory"
lang: en
track: grpc-and-protobuf
kind: module
doc: expert
slug: 09-retries-and-resilience
part: 2
tags: [grpc, retry, hedging, health-check, idempotency]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Retries and resilience: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Multiplying retries

If three layers of services make three attempts each, the bottom service gets up to 27 requests for one outer one. Retry at one layer.

## The health protocol

`grpc.health.v1.Health` has the `Check` and `Watch` methods; an empty service name means the state of the whole server. Load balancers and Kubernetes (the `grpc` probe) can call it.

## Keepalive

HTTP/2 ping finds dead connections (`KeepAlivePingDelay` in `SocketsHttpHandler`). Too frequent pings may be treated by a server as a violation and the connection closed.

## Reference

| `RetryPolicy` field | Meaning |
|---|---|
| `MaxAttempts` | attempts in total, the first included (the .NET client limits to 5 by default) |
| `InitialBackoff`, `MaxBackoff` | delays |
| `BackoffMultiplier` | delay growth |
| `RetryableStatusCodes` | what to retry |

| Health status | Meaning |
|---|---|
| `Serving` | takes requests |
| `NotServing` | send no traffic |

## Gotchas

### Gotcha 1. Retrying a non-idempotent method

"Charge money" may run twice: the reply was lost while the action happened.

### Gotcha 2. Retries at every layer

A failure turns into an avalanche of requests.

### Gotcha 3. Health always `Serving`

If the check checks nothing, the balancer sends traffic to a broken instance.

## Code review checklist

- [ ] Only transient codes are retried
- [ ] Operations are idempotent
- [ ] There is a common deadline
- [ ] Retries at one layer
- [ ] Health reflects real readiness
- [ ] Overload is rejected quickly

## Interview questions

**1. What is a retry policy?**

<details><summary>Answer</summary>

Declarative rules of client retries.

</details>

**2. Which code is usually retried?**

<details><summary>Answer</summary>

`Unavailable`.

</details>

**3. Why backoff and jitter?**

<details><summary>Answer</summary>

Not to hit the server with a synchronous wave.

</details>

**4. What is hedging?**

<details><summary>Answer</summary>

A spare copy of a request before a failure.

</details>

**5. Trick: can a call be retried after headers are received?**

<details><summary>Answer</summary>

No, it is committed.

</details>

**6. How does a server learn the attempt number?**

<details><summary>Answer</summary>

`grpc-previous-rpc-attempts`.

</details>

**7. What is a retry storm?**

<details><summary>Answer</summary>

An avalanche of retries during a failure.

</details>

**8. What is health checking for?**

<details><summary>Answer</summary>

To send traffic only to the ready.

</details>

**9. Liveness or readiness?**

<details><summary>Answer</summary>

Readiness depends on dependencies, liveness does not; do not mix them.

</details>

**10. Are retries needed on `InvalidArgument`?**

<details><summary>Answer</summary>

No.

</details>

## Cheat sheet

```text
ServiceConfig -> MethodConfig -> RetryPolicy on the channel
retry: transient codes + idempotent methods + deadline
health: grpc.health.v1.Health (Check, Watch)
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [gRPC: Retry](https://grpc.io/docs/guides/retry/)
- [gRPC: Request hedging](https://grpc.io/docs/guides/request-hedging/)
- [gRPC: Health checking](https://grpc.io/docs/guides/health-checking/)
- [Transient fault handling with gRPC retries (.NET)](https://learn.microsoft.com/en-us/aspnet/core/grpc/retries)
- [gRPC health checks in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/grpc/health-checks)
