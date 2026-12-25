---
title: "Resilience: advanced"
lang: en
track: microservices
kind: module
doc: advanced
slug: 06-resilience
part: 2
tags: [resilience, timeout, retry, circuit-breaker, bulkhead, fallback, backoff]
versions: "Python 3.13"
status: draft
updated: 2026-12-25
---

# Resilience: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics level](basics.en.md): timeout, retry, circuit breaker, bulkhead, fallback.

## Budgets: retries at the system level

Retries at every level of a chain multiply. If three levels of services make three attempts each, up to 27 calls reach the bottom for one user request. Techniques against amplification:

- a **retry budget**: retries are allowed while they are no more than, say, 10 % of the total flow; above that retries are switched off;
- **retry at one level**: usually closer to the client, inner levels do not retry;
- **respect headers** such as "do not retry" and overload signs (the "too many requests" answer, code 429).

## Load limiting and shedding

Resilience includes protecting the service itself:

- **rate limiting**: accept no more than N requests per second from a client ([05 · Gateway and service discovery](../05-gateway-and-discovery/overview.en.md));
- **load shedding**: under overload quickly reject part of the requests (better at once than slowly for everyone);
- **backpressure**: tell the producer to slow down;
- **bounded queues**: an unbounded queue hides overload, a bounded one returns a refusal.

## Limiting concurrency

The simplest bulkhead is a semaphore limiting the number of simultaneous calls to a dependency (see [synchronization primitives in C#](../../../csharp/modules/18a-synchronization-primitives/overview.en.md) as an example). The limit is chosen by Little's law: the number of simultaneous calls is roughly the request rate times the response time.

## Fallback: degradation levels

Degradation is planned in advance: a full mode, a limited one (no recommendations), an emergency one (read only). Each level switches on when the corresponding dependency fails, and the user is, where possible, shown that part of the functions is unavailable.

## Hedged requests

To reduce tail latency, read requests are sent to a second instance if the first has not answered within p95, and the first answer is taken. This is also a retry, so it is acceptable only for idempotent requests and is limited by a budget.

## Retry amplification and the budget in numbers

Three attempts at every level of a chain look harmless while the dependency at the bottom works. The model counts calls during a total outage and compares them with a budget that allows retries of no more than 10% of requests.

```python
# Retries multiply through layers; a retry budget caps the extra load.
def calls_at_bottom(layers, attempts):
    if layers == 0:
        return 1
    return sum(calls_at_bottom(layers - 1, attempts) for _ in range(attempts))

for layers in (1, 2, 3):
    print(f"layers={layers}: one request -> {calls_at_bottom(layers, 3)} calls when all fail")

class RetryBudget:
    def __init__(self, ratio):
        self.ratio, self.requests, self.retries = ratio, 0, 0

    def request(self):
        self.requests += 1

    def try_retry(self):
        if self.retries + 1 > self.requests * self.ratio:
            return False
        self.retries += 1
        return True

budget, calls = RetryBudget(0.1), 0
for _ in range(1000):                       # the dependency is down
    budget.request()
    calls += 1
    for _ in range(2):
        if not budget.try_retry():
            break
        calls += 1
print(f"with a 10% budget: 1000 requests -> {calls} calls instead of 3000")
```

Output:

```text
layers=1: one request -> 3 calls when all fail
layers=2: one request -> 9 calls when all fail
layers=3: one request -> 27 calls when all fail
with a 10% budget: 1000 requests -> 1100 calls instead of 3000
```

The load grows as a product: 3 × 3 × 3 = 27 calls for one user request, exactly when the dependency is at its worst. A budget limits the addition to a share of normal traffic: 1100 calls instead of 3000 at one level. Isolated failures are still retried, because they do not use up the whole budget.

Real implementations count the budget over a sliding window and add a small minimum of retries, so that a service with rare requests is not left without them.

## When to use

| Situation | Approach |
|---|---|
| a cascade of retries across levels | a retry budget, retry at one level |
| service overload | rate limiting and load shedding |
| read tail latency matters | hedged requests with a budget |
| partial failure | degradation levels |
| not suitable: hedging a write | only idempotent reads |

## Try it yourself

1. How many calls to the bottom service does a chain of three levels with three attempts each give?
2. How is load shedding better than "process everything slowly"?
3. Which concurrency limit to choose for 100 requests per second and a 50 ms response time?

<details><summary>Answers</summary>

1. Up to 27 (3 × 3 × 3) per user request when the bottom service is completely unavailable.
2. A fast refusal of part of the requests frees resources for the rest, while slow processing of everything makes all of them exceed the timeout and get lost.
3. By Little's law: 100 × 0.05 = 5 simultaneous calls on average; the limit is set with a margin (for example 10–15) to withstand fluctuations.

</details>

## Common mistakes

- ❌ Retries at every level.
- ❌ Unbounded queues.
- ❌ Hedging non-idempotent operations.

## Related materials

- [Previous module: gateway and service discovery](../05-gateway-and-discovery/overview.en.md)
- Next module: 07 · Sagas and consistency
- [Reliability in system design](../../../system-design/modules/09-reliability-patterns/overview.en.md)
- [Failure detection](../../../distributed-systems/modules/04-failure-detection/overview.en.md)
- [Communication: timeouts and retries](../../../distributed-systems/modules/03-communication/overview.en.md)

## Sources

- [Microsoft. Circuit Breaker pattern](https://learn.microsoft.com/azure/architecture/patterns/circuit-breaker)
- [Microsoft. Retry pattern](https://learn.microsoft.com/azure/architecture/patterns/retry)
- [Microsoft. Bulkhead pattern](https://learn.microsoft.com/azure/architecture/patterns/bulkhead)
- [AWS Builders Library. Timeouts, retries and backoff with jitter](https://aws.amazon.com/builders-library/timeouts-retries-and-backoff-with-jitter/)
