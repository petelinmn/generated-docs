---
title: "Distributed tracing: expert theory"
lang: en
track: observability
kind: module
doc: expert
slug: 07-distributed-tracing
part: 2
tags: [observability, tracing, spans, context-propagation, sampling]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-16
---

# Distributed tracing: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Where the context breaks

Queues, background jobs, threads, your own protocols: the context must be put into the message on sending (`inject`) and taken out on processing (`extract`). For batch processing of several messages **links** are used instead of one parent.

## Storages

Grafana Tempo keeps traces in object storage; Jaeger and Zipkin are other common systems.

> ⚠️ Verify: Tempo and Jaeger were not run in this module.

## Connection with metrics and logs

A `trace_id` in a log record and **exemplars** on histograms allow going from a spike on a graph to a particular request.

## Reference

| Span field | Meaning |
|---|---|
| name | an operation of low cardinality (`GET /orders/{id}`) |
| kind | `SERVER`, `CLIENT`, `PRODUCER`, `CONSUMER`, `INTERNAL` |
| status | `UNSET`, `OK`, `ERROR` |
| attributes | key-value |
| events | timestamps inside a span |
| links | connections with other traces |

## Gotchas

### Gotcha 1. A span name with an identifier

`GET /orders/123` creates thousands of different names; use the route template.

### Gotcha 2. A break at a queue

Without `inject`/`extract` two unconnected traces appear.

### Gotcha 3. Each service samples in its own way

Traces come out with holes.

## Code review checklist

- [ ] The context passes all boundaries
- [ ] Span names have no variable parts
- [ ] Errors are marked with a status
- [ ] No secrets in attributes
- [ ] There is one sampling strategy
- [ ] Logs contain `trace_id`

## Interview questions

**1. What is a span?**

<details><summary>Answer</summary>

One operation with a start, an end and attributes.

</details>

**2. What is a trace?**

<details><summary>Answer</summary>

The tree of spans of one request.

</details>

**3. What is in `traceparent`?**

<details><summary>Answer</summary>

Version, trace id, parent id, flags.

</details>

**4. Head against tail sampling?**

<details><summary>Answer</summary>

Deciding at the start or after completion.

</details>

**5. Why `ParentBased`?**

<details><summary>Answer</summary>

So that a trace has no holes.

</details>

**6. How to pass the context through a queue?**

<details><summary>Answer</summary>

In message headers.

</details>

**7. Trick: does `UNSET` mean an error?**

<details><summary>Answer</summary>

No.

</details>

**8. What is an exemplar?**

<details><summary>Answer</summary>

A link from a metric to a trace.

</details>

**9. How do traces differ from logs?**

<details><summary>Answer</summary>

They show the connection and duration of operations.

</details>

**10. What is baggage?**

<details><summary>Answer</summary>

Key-value pairs passed along with the context.

</details>

## Cheat sheet

```text
trace = tree of spans with one trace_id
traceparent: 00-<trace id>-<parent span id>-<flags>
inject on send, extract on receive
head sampling: cheap; tail sampling: keeps errors
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [OpenTelemetry: Traces](https://opentelemetry.io/docs/concepts/signals/traces/)
- [OpenTelemetry: Context propagation](https://opentelemetry.io/docs/concepts/context-propagation/)
- [W3C Trace Context](https://www.w3.org/TR/trace-context/)
- [OpenTelemetry: Sampling](https://opentelemetry.io/docs/concepts/sampling/)
- [Grafana Tempo](https://grafana.com/docs/tempo/latest/)
