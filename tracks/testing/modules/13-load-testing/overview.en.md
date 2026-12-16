---
title: "Load testing"
lang: en
track: testing
kind: module
doc: overview
slug: 13-load-testing
part: 3
levels: [1, 2, 3, 4]
tags: [load-testing, k6, latency-percentiles, throughput, performance-testing]
versions: "k6 2.4, Python 3.15, Docker"
status: draft
updated: 2026-12-16
---

# Load testing

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A load test answers whether the system will withstand the expected flow and where it breaks. One looks not at the mean but at latency **percentiles**, the error rate and throughput. Criteria are set in advance as thresholds.

## Key ideas

- Look at percentiles
- Criteria in advance
- The load model matters
- Watch the generator
- Only agreed targets

## Minimal example

```python
import statistics

# 98 requests take 10 ms, 2 take 2 seconds
latencies = [10] * 98 + [2000] * 2
q = statistics.quantiles(latencies, n=100, method="inclusive")
print("mean", statistics.mean(latencies))
print("p50", q[49], "p95", q[94], "p99", q[98], "max", max(latencies))
```

```text
mean 49.8
p50 10.0 p95 10.0 p99 2000.0 max 2000
```

## When you need this

- **Needed:** before load growth or the release of a critical path.
- **Too early:** while there are no latency and throughput goals.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | percentiles and the first k6 test |
| [2. Advanced](advanced.en.md) | kinds of tests and load models |
| [3. Expert](expert.en.md) | k6 internals, the generator |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: testing in production](../14-testing-in-production/overview.en.md)
- [Observability](../../../observability/overview.en.md)
- [System design](../../../system-design/overview.en.md)
- [Docker](../../../docker/overview.en.md)
- [Track glossary](../../glossary.en.md)
