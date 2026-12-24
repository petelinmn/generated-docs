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
versions: "Python 3.13"
status: draft
updated: 2026-12-23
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

```python
# Correlation id: one id travels through all services so logs can be joined.
logs = []

def log(service, cid, msg):
    logs.append((service, cid, msg))

def payment(cid):
    log("payment", cid, "charge started")

def orders(cid):
    log("orders", cid, "order received")
    payment(cid)                          # the id is passed along with the call
    log("orders", cid, "order done")

orders("req-1")
orders("req-2")
print("all logs   :", len(logs))
print("for req-1  :")
for s, c, m in logs:
    if c == "req-1":
        print(f"  {s:8} {m}")
```

Output:

```text
all logs   : 6
for req-1  :
  orders   order received
  payment  charge started
  orders   order done
```

## When to use and when not

- ✅ A request passes through several services: a shared id and tracing are needed.
- ✅ You need to know whether a service meets the promised quality: SLO.
- ❌ Do not collect "everything": storage cost and alert noise.
- ❌ Do not alert on every error: alert on symptoms visible to the user.

## Levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | correlation id, metrics and percentiles, tracing on models |
| [2. Advanced](advanced.en.md) | structured logs, RED/USE, SLO and error budget, health checks, sampling |
| [3. Expert](expert.en.md) | cardinality gotchas, cost, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: event-driven architecture](../08-event-driven/overview.en.md)
- Next module: [10 · Security](../10-security/overview.en.md)
- [The observability track](../../../observability/overview.en.md)
- [Resilience](../06-resilience/overview.en.md)
- [Track glossary](../../glossary.en.md)
