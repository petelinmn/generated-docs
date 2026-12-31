---
title: "11 · Reliability: expert"
lang: en
track: go-web
kind: module
doc: expert
slug: 11-reliability
part: 3
tags: [go, reliability, rate-limiting, graceful-shutdown, circuit-breaker, timeouts]
versions: "Go 1.27, golang.org/x/time"
status: draft
updated: 2026-12-31
---

# 11 · Reliability: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## What `Shutdown` does

1. Closes the listening ports.
2. Closes free connections.
3. Waits until the busy ones finish a request, and closes them.
4. Starts the functions of `RegisterOnShutdown` but does not wait for them.

It does not cancel request contexts and does not touch hijacked connections (WebSocket). If the deadline is over, the error of the context is returned while the work still goes on: call `Close`. For long handlers to learn about the stop, set `Server.BaseContext` and cancel it.

The order of stopping a program: readiness → HTTP → background tasks → the database and the broker → sending metrics and traces.

## Limiting algorithms

| Algorithm | Bursts | Memory per client |
|---|---|---|
| a token bucket (`x/time/rate`) | up to the bucket size | two numbers |
| a fixed window | double at the border of windows | a counter |
| a sliding log | an exact limit | all timestamps |
| a sliding counter | almost exact | two counters |

Methods of `rate.Limiter`: `Allow` is yes or no, `Reserve` is when it is allowed, `Wait` is to wait (for a client and not a server).

## A panic

`net/http` catches a panic of a handler and closes the connection. A panic in **another** goroutine started by the handler ends the whole program: `recover` is placed inside it.

## Memory and the processor

- `GOMEMLIMIT` a little below the container limit makes the garbage collector work more often instead of the process being killed.
- `GOMAXPROCS` takes the container's processor limit into account since Go 1.25.

## Gotchas

- 503 without `Retry-After` causes immediate retries: the overload grows.
- A liveness check that calls the database restarts all copies when the database fails.
- A queue with a long wait serves those who have left: check `ctx.Err()` before the work.
- A limit by IP punishes an office behind one address.
- `http.MaxBytesReader` is protection from overload too.

## Interview questions

<details>
<summary>How does 429 differ from 503?</summary>


429 means this client exceeded a limit, 503 means the server cannot cope.


</details>

<details>
<summary>How do you stop a server properly?</summary>


Remove readiness, wait, `Shutdown` with a deadline, close dependencies.


</details>

<details>
<summary>Why is a refusal better than a queue?</summary>


The queue grows faster than it is served, and you answer those who have left.


</details>

<details>
<summary>How does a token bucket work?</summary>


Tokens arrive at a constant rate up to a limit; a request spends one.


</details>

<details>
<summary>Does `TimeoutHandler` cancel the work?</summary>


Only the request context; code deaf to it goes on.


</details>

<details>
<summary>What does a circuit breaker do?</summary>


After a series of errors it refuses calls, then tries one.


</details>

<details>
<summary>How do you make a `POST` repeatable?</summary>


An idempotency key and a saved answer.


</details>

<details>
<summary>A panic in a goroutine of a handler: what happens?</summary>


The whole process crashes.


</details>

<details>
<summary>How does readiness differ from liveness?</summary>


Readiness decides whether to send requests; liveness whether to restart.


</details>

<details>
<summary>How do you choose the parallelism limit?</summary>


With a measurement: where the latency starts to grow and the throughput does not.


</details>

## Code review checklist

- The server has timeouts set.
- The deadline reaches the database and external calls.
- The limit is common for the copies, or it is deliberately not.
- The stop is checked with a request in progress.
- Goroutines of a handler do not panic and do end.

## Related materials

- [An HTTP client](../08-http-client/overview.en.md)
- [Reliability in Rust](../../../rust-web/modules/10-reliability/overview.en.md)
- [System design](../../../system-design/overview.en.md)

## Sources

- [Server.RegisterOnShutdown](https://pkg.go.dev/net/http#Server.RegisterOnShutdown)
- [Go GC guide: memory limit](https://go.dev/doc/gc-guide#Memory_limit)
- [Container-aware GOMAXPROCS](https://go.dev/blog/container-aware-gomaxprocs)
