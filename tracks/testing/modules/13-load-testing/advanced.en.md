---
title: "Load testing: advanced theory"
lang: en
track: testing
kind: module
doc: advanced
slug: 13-load-testing
part: 3
tags: [load-testing, k6, latency-percentiles, throughput, performance-testing]
versions: "k6 2.4, Python 3.15, Docker"
status: draft
updated: 2026-12-16
---

# Load testing: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Kinds of tests

| Type | Load | Question |
|---|---|---|
| smoke | minimal | do the script and system work? |
| load | expected | are the goals met? |
| stress | above expected | how does it degrade? |
| spike | a sharp burst | will it survive? |
| soak | long, average | are there leaks? |
| breakpoint | rising until failure | where is the limit? |

## Open and closed models

```python
# Little's law: requests in flight = arrival rate * time in the system
rate, latency = 200, 0.25  # requests per second, seconds
print("concurrency:", rate * latency)

# a closed model: N users, each waits for the answer and then thinks
users, think = 10, 0.1
for response in (0.01, 0.5, 2.0):
    print(f"response {response}s -> {users / (response + think):.0f} req/s")
```

```text
concurrency: 50.0
response 0.01s -> 91 req/s
response 0.5s -> 17 req/s
response 2.0s -> 5 req/s
```

In the closed model (virtual users) the load **drops by itself** when the server slows down and hides the problem (coordinated omission). For a given RPS k6 uses the `constant-arrival-rate` or `ramping-arrival-rate` executor.

## Rules

- Load an environment similar to production and warn its owners.
- Data must vary, otherwise everything gets cached.
- Watch server resources together with client metrics.
- Do not shoot at other people systems.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [k6: Running k6](https://grafana.com/docs/k6/latest/get-started/running-k6/)
- [k6: Thresholds](https://grafana.com/docs/k6/latest/using-k6/thresholds/)
- [k6: Scenarios and executors](https://grafana.com/docs/k6/latest/using-k6/scenarios/)
- [k6: Test types](https://grafana.com/docs/k6/latest/testing-guides/test-types/)
