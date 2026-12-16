---
title: "Load testing: expert theory"
lang: en
track: testing
kind: module
doc: expert
slug: 13-load-testing
part: 3
tags: [load-testing, k6, latency-percentiles, throughput, performance-testing]
versions: "k6 2.4, Python 3.15, Docker"
status: draft
updated: 2026-12-16
---

# Load testing: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## How k6 creates load

One Go process executes a JavaScript scenario in many virtual users (VUs); it is not Node.js, npm modules do not work directly. Thresholds are computed from metrics, and when one fails k6 exits with a non-zero code, which CI sees.

## The generator as a bottleneck

If the generator CPU is busy, measured latency grows although the server is innocent. Watch the load of the machine running k6 and the queues: the test server above sets `request_queue_size`, because the default connection backlog is small.

## Reference

| k6 metric | Meaning |
|---|---|
| `http_req_duration` | request time |
| `http_req_failed` | share of failures |
| `http_reqs` | total and per second |
| `iterations`, `vus` | scenario passes and users |

| Tool | Scenario language |
|---|---|
| k6 | JavaScript |
| Locust | Python |
| JMeter | GUI / XML |
| Gatling | Scala, Java, JS |
| NBomber | C#, F# |

## Gotchas

### Gotcha 1. Averaging percentiles

The p95 of two servers cannot be averaged; merge the raw data or histograms.

### Gotcha 2. Warm-up

The first seconds with JIT and empty caches distort the result; cut the ramp-up.

### Gotcha 3. A local test as a forecast

A laptop with one container says nothing about production; compare changes on the same bench.

## Code review checklist

- [ ] Goals are set as thresholds
- [ ] p95/p99 and errors are watched
- [ ] The load model matches reality
- [ ] Data is varied
- [ ] Server resources are observed
- [ ] Time and environment are agreed

## Interview questions

**1. What is p95?**

<details><summary>Answer</summary>

The value below which 95% of measurements lie.

</details>

**2. Why not the mean?**

<details><summary>Answer</summary>

It hides the tail.

</details>

**3. How does load differ from stress?**

<details><summary>Answer</summary>

Expected load against exceeding it.

</details>

**4. What is a soak test?**

<details><summary>Answer</summary>

A long run looking for leaks.

</details>

**5. Trick: what is coordinated omission?**

<details><summary>Answer</summary>

The generator waits for a slow answer and sends no requests, understating latency.

</details>

**6. Little's law?**

<details><summary>Answer</summary>

Number in the system = rate × time.

</details>

**7. How to set a criterion in k6?**

<details><summary>Answer</summary>

`thresholds`.

</details>

**8. What to do when p99 grows and CPU is fine?**

<details><summary>Answer</summary>

Look for queues, locks, connection pools.

</details>

**9. Is a test needed in CI?**

<details><summary>Answer</summary>

A short smoke with thresholds yes; big ones on a schedule.

</details>

**10. What is throughput?**

<details><summary>Answer</summary>

Requests processed per unit of time.

</details>

## Cheat sheet

```text
look at p95/p99, error rate, throughput
types: smoke, load, stress, spike, soak, breakpoint
closed model hides slowness -> arrival-rate executors
thresholds -> non-zero exit code in CI
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [k6: Running k6](https://grafana.com/docs/k6/latest/get-started/running-k6/)
- [k6: Thresholds](https://grafana.com/docs/k6/latest/using-k6/thresholds/)
- [k6: Scenarios and executors](https://grafana.com/docs/k6/latest/using-k6/scenarios/)
- [k6: Test types](https://grafana.com/docs/k6/latest/testing-guides/test-types/)
