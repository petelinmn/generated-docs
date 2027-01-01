---
title: "Observability"
lang: en
track: microservices
kind: module
doc: overview
slug: 09-observability
part: 2
levels: [1, 2, 3, 4]
tags: [observability, logging, metrics, tracing, correlation-id, slo, health-check]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Observability

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

In a monolith a failure is looked for in one log. In microservices one request passes through a dozen processes, and without tooling the cause cannot be found. Observability rests on three signals: logs with a shared request id, metrics with percentiles, and distributed tracing. Health checks and alerts on service level objectives (SLOs) work on top of them.

## Key ideas

- Three signals: logs (what happened), metrics (how much and how fast), traces (where time was spent).
- A correlation id joins the logs of different services for one request.
- The average hides the slow tail: look at percentiles (p95, p99).
- A trace is a tree of spans with parent links; it shows which call is slow.
- Health checks: liveness (is the process alive) and readiness (is it ready to accept requests).
- An SLI measures quality, an SLO sets the target, alerts are built on error budget burn.
- Structured logs (JSON) are easier to search than strings.

## Minimal example

One id passed from the order service to payment joins their log lines.

```mermaid
sequenceDiagram
    participant C as Client
    participant O as Orders
    participant P as Payment
    C->>O: request (id req-1 created)
    Note over O: log req-1: order received
    O->>P: charge (req-1)
    Note over P: log req-1: charge started
    P-->>O: done
    Note over O: log req-1: order done
```

The shared log after two requests, `req-1` and `req-2`:

| # | Service | id | Message |
|---|---|---|---|
| 1 | orders | req-1 | order received |
| 2 | orders | req-2 | order received |
| 3 | payment | req-1 | charge started |
| 4 | payment | req-2 | charge started |
| 5 | orders | req-1 | order done |
| 6 | orders | req-2 | order done |

Filtering by `req-1` leaves rows 1, 3 and 5 — the whole story of one request across two services.


## When to use and when not

- ✅ A request passes through several services: a shared id and tracing are needed.
- ✅ You need to know whether a service meets the promised quality: SLO.
- ❌ Do not collect "everything": storage cost and alert noise.
- ❌ Do not alert on every error: alert on symptoms visible to the user.

## Levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | correlation id, metrics and percentiles, tracing step by step |
| [2. Advanced](advanced.en.md) | structured logs, RED/USE, SLO and error budget, health checks, sampling |
| [3. Expert](expert.en.md) | cardinality gotchas, cost, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: event-driven architecture](../08-event-driven/overview.en.md)
- Next module: [10 · Security](../10-security/overview.en.md)
- [The observability track](../../../observability/overview.en.md)
- [Resilience](../06-resilience/overview.en.md)
- [Track glossary](../../glossary.en.md)
- [08 · Observability (Go microservices)](../../../go-microservices/modules/08-observability/overview.en.md)
