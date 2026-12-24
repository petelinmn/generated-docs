---
title: "Observability: basics"
lang: en
track: microservices
kind: module
doc: basics
slug: 09-observability
part: 2
tags: [observability, logging, metrics, tracing, correlation-id, slo, health-check]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Observability: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

When an order checkout request passes through the gateway, orders, stock and payment ([05 · Gateway and service discovery](../05-gateway-and-discovery/overview.en.md)), and a delay or error appears somewhere ([06 · Resilience](../06-resilience/overview.en.md)), the question "where did it break?" needs tools. By the end the reader can:

- join log records from different services with one identifier;
- read metrics through percentiles rather than the average;
- read a trace tree and find the slow call;
- distinguish liveness from readiness and know what an SLO is.

The module relies on service boundaries ([02 · Decomposition](../02-decomposition/overview.en.md)), calls between them ([03 · Service communication](../03-communication/overview.en.md)) and resilience to failures ([06 · Resilience](../06-resilience/overview.en.md)).

## Three signals

An analogy: a doctor examining a patient. The log is the medical history ("at 10:05 a complaint of pain"), the metric is the vital signs ("pulse 80, temperature 37"), the trace is the path of tests through departments. One signal does not give the full picture.

| Signal | Answers the question | Example |
|---|---|---|
| log | what exactly happened | "charge started" |
| metric | how much and how fast | p99 = 1165 ms |
| trace | where time was spent | `payment.charge` 210 ms |

```mermaid
flowchart LR
    R[Request] --> GW[Gateway] --> O[Orders] --> S[Stock]
    O --> P[Payment]
    GW -. correlation id .-> O
    O -. correlation id .-> P
```

## Correlation id

In a monolith all logs of one request sit in one file, one after another. In microservices the records of different services are interleaved. A **correlation id** is an identifier created at the entry and passed into every call (usually in a header); every log record contains it.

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

### Walkthrough

- Two requests (`req-1`, `req-2`) produced six records, interleaved between services.
- Filtering by `req-1` shows the whole history of one request: `order received → charge started → order done`, including the payment service record.
- This works because `orders` passed `cid` to `payment`. If it is not passed, the payment records are lost for that request: passing the identifier is the main rule.

## Metrics and percentiles

A **metric** is a number that changes over time: request count, error rate, duration. For duration the average misleads: a small share of very slow requests barely moves the average, yet real users suffer.

```python
# Metrics and percentiles: the average hides the slow tail.
import random
random.seed(7)
lat = [random.uniform(20, 60) for _ in range(980)] + [random.uniform(900, 1500) for _ in range(20)]
lat.sort()

def pct(p):
    return lat[int(len(lat) * p / 100) - 1]

print(f"avg  = {sum(lat) / len(lat):6.1f} ms")
print(f"p50  = {pct(50):6.1f} ms")
print(f"p99  = {pct(99):6.1f} ms")
```

Output:

```text
avg  =   61.4 ms
p50  =   39.0 ms
p99  = 1165.2 ms
```

### Walkthrough

- Of 1000 requests 20 (2 %) are very slow (0.9–1.5 s), the rest fast (20–60 ms).
- The average of 61.4 ms looks acceptable, the median (p50) of 39 ms even better.
- p99 = 1165 ms exposes the tail: one in a hundred requests waits over a second. A **percentile** pN is the value not exceeded by N % of requests.
- p95 in this sample is 58.8 ms and shows no tail: the share of slow requests (2 %) is below 5 %. Which percentile to watch depends on user expectations; for critical paths p99 is used.

## Distributed tracing

**Tracing** (distributed tracing) records the path of one request. The unit is a **span**: one operation with a name, a start and a duration. Spans form a tree: each has a parent.

```python
# Distributed trace: spans with parent links show where the time went.
import itertools
spans = []
ids = itertools.count(1)

def span(trace, parent, name, start, dur):
    sid = next(ids)
    spans.append(dict(trace=trace, id=sid, parent=parent, name=name, start=start, dur=dur))
    return sid

root = span("t1", None, "POST /orders", 0, 300)
o = span("t1", root, "orders.create", 5, 280)
span("t1", o, "stock.reserve", 10, 40)
span("t1", o, "payment.charge", 60, 210)

def show(parent=None, depth=0):
    for s in spans:
        if s["parent"] == parent:
            print(f"{'  ' * depth}{s['name']:<20} {s['dur']:>4} ms")
            show(s["id"], depth + 1)

show()
slow = max((s for s in spans if s["name"] not in ("POST /orders", "orders.create")), key=lambda s: s["dur"])
print("slowest leaf:", slow["name"])
```

Output:

```text
POST /orders          300 ms
  orders.create         280 ms
    stock.reserve          40 ms
    payment.charge        210 ms
slowest leaf: payment.charge
```

### Walkthrough

- The root span `POST /orders` took 300 ms. Inside it `orders.create` took 280 ms.
- Its children: `stock.reserve` 40 ms and `payment.charge` 210 ms. Payment contributes the most (`slowest leaf: payment.charge`).
- Without tracing the logs would have to be matched by hand. The tree shows at once where the time went and which service to optimise.

## Health checks

The platform must know the state of a process.

- **Liveness**: the process is alive and not hung. On failure it is restarted.
- **Readiness**: the process is ready to accept requests (warmed its cache, connected to the database). On failure traffic stops being sent to it, but it is not restarted.

Mixing them up is dangerous: if liveness checks an external database, when it fails the platform will start restarting all instances, making the problem worse.

## SLO

An **SLI** (service level indicator) is a measured quality indicator (share of successful requests, p99). An **SLO** (objective) is the target for it, for example "99.9 % of requests succeed over 30 days". The allowed error share (0.1 %) is called the **error budget**. While the budget is not exhausted the team ships new things; when it is exhausted, it stabilises.

## A scenario: "checkout is slow"

Support reports: customers complain that checkout sometimes takes several seconds. How to find the cause in a system of a gateway, orders, stock and payment? Let us go through the order of actions: it is the same for most such investigations.

### Step 1. Metrics: where and how much

Open the gateway metrics panel: request rate, error share, duration percentiles ([09 · Observability](../09-observability/overview.en.md), the advanced level describes the RED method). We see that p50 is normal while p99 has grown from a fraction of a second to several seconds. So the problem affects a small share of requests, and that is exactly why "on average all is fine".

### Step 2. Tracing: which call

From the metrics or logs we take the identifier of one slow request and find its trace. The span tree shows that most of the time went into the `payment.charge` call, the other spans are short. The question has narrowed from "the whole system" to "the payment service".

### Step 3. Logs: what exactly happened

By the same identifier (correlation id) we gather the log records of all services. In the payment log we see repeated attempts to call the external payment provider: the first attempt ended in a timeout, the second succeeded. The cause is found: the provider is temporarily slow, and the retry adds the timeout to the latency.

### Step 4. The solution and its check

Options: lower the timeout and add a circuit breaker ([06 · Resilience](../06-resilience/overview.en.md)), switch to asynchronous payment confirmation ([07 · Sagas and consistency](../07-sagas-and-consistency/overview.en.md)), agree with the provider. Having chosen a solution, we check the effect on the same metrics: p99 must return to normal.

### What it would be without observability

Without a correlation id the logs would have to be matched by time by hand, knowing that server clocks diverge. Without percentiles the problem would not be noticed at all until complaints piled up. Without tracing it would be unclear which of the four services is to blame. Each signal answers its own question, and the investigation goes from general to particular: metrics → traces → logs.

### What to set up in advance

- Correlation id generation at the gateway and passing it into every call, including broker messages.
- Structured logs with the fields `service`, `trace_id`, `level`.
- Rate, error and duration metrics for every service.
- Liveness and readiness checks that differ in meaning.
- At least one SLO target for the main scenario ("checkout succeeds in 99.9 % of cases").

### What not to overdo

Collecting everything is expensive: storing logs and traces costs money and creates noise. Start with the minimum that answers "what broke and where", and add detail where an investigation hit a lack of data. Metric labels with an unbounded number of values (user identifiers) are not used at all: they overload the store.

## A scenario: investigating "orders became slow"

Buyers complain that checkout is slow. Let us show how the three observability signals — metrics, traces and logs — are used together. The order matters: from the general to the particular.

### Step 1. Metrics: what exactly changed

We open the orders service dashboard. We look not at the average response time but at percentiles: the 50th, 95th, 99th. If only the 99th has grown, the problem touches a small share of requests; if the 50th has grown, everyone suffers. We look at the error rate and the number of requests per second: growth of load explains one thing, unchanged load with growing latency another. We find the moment it started and match it with releases and configuration changes.

### Step 2. Traces: where time is lost

We take several slow requests and open their traces. A trace shows the chain of calls with the duration of every segment. If most of the time is taken by the call to stock, we look at stock next. If time is lost between services while the services themselves are fast, the cause is the network, request queues or waiting for a connection.

### Step 3. Logs: why

By the trace identifier we find records in the logs of the problem service. The cause is there: a slow database query, an exhausted connection pool, retries after errors. The trace identifier in every log record is what ties the three signals into one investigation.

### Step 4. Checking the hypothesis and closing

We verify the fix with the same metrics: have the percentiles returned to normal? We write down conclusions: what the cause was, why it was not caught earlier, which signal or alert to add.

### What hinders an investigation

| Problem | Consequence |
|---|---|
| only averages | hide the tail of slow requests |
| no trace identifier in logs | logs cannot be tied to a request |
| free-form logs | cannot be searched and counted |
| only some services are traced | the chain breaks |
| labels with an unbounded number of values | metrics become too expensive |

### Which alerts are useful

Alert on symptoms for the user, not on every internal detail: the checkout error rate above a threshold, the 99th latency percentile above the target, queue lag growing. An alert on processor load without an effect on users wakes the on-call engineer for nothing and teaches people to ignore messages. It is useful to attach to each alert a link to the dashboard and a description of the first steps.

## When to use

| Situation | What is needed |
|---|---|
| a request goes through several services | correlation id and tracing |
| "on average all is fine, but people complain" | percentiles |
| the process hung but the port is open | liveness |
| the service starts slowly | readiness |
| meaningful alerts are needed | SLO and error budget |

Comparison of approaches:

| Criterion | Logs only | Logs and metrics | Three signals |
|---|---|---|---|
| what happened | yes | yes | yes |
| trends and thresholds | no | yes | yes |
| where time is lost in a chain | hard | hard | yes (tracing) |
| cost | low | medium | higher |

Tooling and the stack are in the [observability track](../../../observability/overview.en.md).

## Try it yourself

1. What remains in the `req-1` logs if `orders` does not pass `cid` to `payment`?
2. Why did p95 in the metrics model not show the slow tail?
3. Which span in the trace tree should be optimised first, and why?

<details><summary>Answers</summary>

1. Only the `orders` records: the payment records end up without the identifier and do not pass the filter.
2. The slow requests are 2 %, and p95 ignores the top 5 %; the tail is visible only from p99.
3. `payment.charge` (210 ms of 300): it contributes the most to the response time.

</details>

## Common beginner mistakes

- ❌ Not passing the correlation id between services.
- ❌ Looking only at the average response time.
- ❌ Alerting on every error instead of on symptoms.
- ❌ Checking external dependencies in liveness.
- ❌ Logging passwords and personal data.

## Summary

- Three signals: logs, metrics, traces.
- A correlation id joins the records of one request across services.
- The average hides the tail: look at percentiles.
- A trace is a tree of spans; the slow call is visible.
- Liveness and readiness differ; quality targets are set by SLOs.

**Next:** how to protect such a system — authentication, authorisation and trust between services — is in module [10 · Security](../10-security/overview.en.md).

## Related materials

- [Previous module: event-driven architecture](../08-event-driven/overview.en.md)
- Next module: [10 · Security](../10-security/overview.en.md)
- [The observability track](../../../observability/overview.en.md)
- [Resilience](../06-resilience/overview.en.md)

## Sources

- [OpenTelemetry. Observability primer](https://opentelemetry.io/docs/concepts/observability-primer/)
- [OpenTelemetry. Traces](https://opentelemetry.io/docs/concepts/signals/traces/)
- [Google SRE Book. Service Level Objectives](https://sre.google/sre-book/service-level-objectives/)
- [Microsoft. Health Endpoint Monitoring pattern](https://learn.microsoft.com/azure/architecture/patterns/health-endpoint-monitoring)
