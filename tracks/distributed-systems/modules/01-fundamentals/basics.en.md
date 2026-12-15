---
title: "Distributed systems fundamentals: basics"
lang: en
track: distributed-systems
kind: module
doc: basics
slug: 01-fundamentals
part: 1
tags: [distributed-systems, failure-models, partial-failure, idempotency, tail-latency, availability, timeout, fallacies-of-distributed-computing]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# Distributed systems fundamentals: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Networks](../../../networks/overview.en.md) (general idea) · **Time:** ~2 h

A program on one machine either works or crashes as a whole. A distributed system — a set of machines talking over a network — behaves differently: some nodes may work and some not, messages are lost, delayed and duplicated, and what happened often **cannot** be determined. This module explains why this is hard with Python 3.14 simulations (with a fixed random seed, so the numbers are reproducible). Output is copied from runs.

## Partial failure

On one machine a failure is "all or nothing". In a distributed system a **partial failure** is possible: one node is down, another is slow, the network between the third and the fourth is cut, and the rest works. Worse, failures are **nondeterministic**: the same request sometimes passes and sometimes does not.

The main difficulty: a client sent a request and got no answer. What happened?

1. the request was lost — the work was not done;
2. the server did the work but the response was lost — the work **was done**;
3. the server is still working or stuck — the answer will come later;
4. the server crashed.

From the client's point of view all four cases look the same: a **timeout**. Let us check on a simulated network that loses 10% of messages in each direction:

```python
import random

class Server:
    def __init__(self):
        self.balance, self.executed, self.seen = 1000, 0, {}

    def withdraw(self, amount, request_id=None):
        if request_id is not None and request_id in self.seen:      # idempotent: a repeated request is answered, not executed again
            return self.seen[request_id]
        self.balance -= amount
        self.executed += 1
        if request_id is not None:
            self.seen[request_id] = "ok"
        return "ok"

def call(server, amount, rng, loss=0.1, request_id=None):
    """The network may lose the request or the response. The client only sees "ok" or "timeout"."""
    if rng.random() < loss:
        return "timeout"                                            # the request was lost: nothing happened
    server.withdraw(amount, request_id)
    if rng.random() < loss:
        return "timeout"                                            # the response was lost: the work WAS done
    return "ok"
```

```python
# (Server, call from above)
rng = random.Random(7)
server, outcomes = Server(), {"ok": 0, "timeout": 0}
for _ in range(1000):
    outcomes[call(server, 1, rng)] += 1
timeouts_but_done = server.executed - outcomes["ok"]
print("calls: 1000   ok:", outcomes["ok"], "  timeouts:", outcomes["timeout"])
print("withdrawals actually executed:", server.executed)
print("timeouts where the work WAS done:", timeouts_but_done, "of", outcomes["timeout"])
```

```text
calls: 1000   ok: 800   timeouts: 200
withdrawals actually executed: 896
timeouts where the work WAS done: 96 of 200
```

Of 1000 calls 200 ended with a timeout, but the server executed 896 withdrawals while the client got 800 successful answers. So in **96 of the 200** timeouts the work was done: the client does not know whether it was done or not.

## A retry is dangerous without idempotency

The simplest solution is to repeat the request until "ok" arrives. But a retry after a lost **response** does the work twice:

```python
# (Server, call from above)
def pay_with_retries(request_id=None, n=1000, seed=7):
    rng, server = random.Random(seed), Server()
    for i in range(n):
        while call(server, 1, rng, request_id=None if request_id is None else i) != "ok":
            pass                                                    # retry until we see "ok"
    return server

naive = pay_with_retries()
safe = pay_with_retries(request_id=True)
print("naive retries : 1000 payments requested, withdrawn =", naive.executed, " balance =", naive.balance)
print("with request id: 1000 payments requested, withdrawn =", safe.executed, " balance =", safe.balance)
```

```text
naive retries : 1000 payments requested, withdrawn = 1107  balance = -107
with request id: 1000 payments requested, withdrawn = 1000  balance = 0
```

Naive retries withdrew 1107 times instead of 1000, and the balance went negative (−107). If a request has a unique **identifier** and the server remembers the processed ones, a retry is harmless: 1000 withdrawals, balance 0. This property is called **idempotency**: executing again gives the same result as once. More in [module 03](../03-communication/basics.en.md).

## Tail latency and request fan-out

A user request often calls dozens of services. If each call is slow with probability 1%, a request with a fan-out of 100 calls will be slow almost always:

```python
import random
rng = random.Random(1)
P_SLOW = 0.01                                    # each backend call is slow (>1 s) with probability 1%
def request(fanout):
    return any(rng.random() < P_SLOW for _ in range(fanout))
for fanout in (1, 10, 100):
    slow = sum(request(fanout) for _ in range(20_000)) / 20_000
    print(f"fan-out {fanout:>3}: share of slow user requests = {slow:6.3f}   (theory {1 - (1 - P_SLOW) ** fanout:.3f})")
```

```text
fan-out   1: share of slow user requests =  0.011   (theory 0.010)
fan-out  10: share of slow user requests =  0.095   (theory 0.096)
fan-out 100: share of slow user requests =  0.631   (theory 0.634)
```

With a fan-out of 1 about 1% of requests are slow, with 10 — about 9.5%, with 100 — **63%** (theory: 1 − 0.99ⁿ). So in distributed systems what matters is not the mean but the **tail latency**: rare slow calls dominate when there are many.

## Availability: a chain and redundancy

```python
def serial(*a):                                  # all components must work
    r = 1.0
    for x in a: r *= x
    return r
def parallel(*a):                                # it is enough that one works
    r = 1.0
    for x in a: r *= (1 - x)
    return 1 - r
print("3 services in a chain, each 99.9%       :", f"{serial(.999, .999, .999):.5f}")
print("one 99% server                          :", f"{.99:.5f}")
print("three independent 99% replicas (any one) :", f"{parallel(.99, .99, .99):.6f}")
minutes = lambda a: (1 - a) * 365 * 24 * 60
print("downtime per year, 99.9% chain of 3      :", round(minutes(serial(.999, .999, .999))), "min")
print("downtime per year, 3 replicas of 99%     :", round(minutes(parallel(.99, .99, .99)), 1), "min")
```

```text
3 services in a chain, each 99.9%       : 0.99700
one 99% server                          : 0.99000
three independent 99% replicas (any one) : 0.999999
downtime per year, 99.9% chain of 3      : 1575 min
downtime per year, 3 replicas of 99%     : 0.5 min
```

Three services in a chain at 99.9% give only 99.7% (about 1575 minutes of downtime a year): the chain's reliability is **lower** than any link. Three independent replicas at 99% give 99.9999% (about 0.5 minutes a year): redundancy raises availability. But "independent" is a strong assumption: common causes (one rack, one update, one bug) make failures dependent.

## Key points

- A distributed system is distinguished by partial failures and an unreliable network.
- A timeout does not say whether the work was done; the solution is idempotent requests.
- Tail latency grows with fan-out.
- A chain of dependencies lowers availability, independent replicas raise it.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- Deutsch, Gosling. The Eight Fallacies of Distributed Computing (Sun Microsystems, 1994–97)
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 8 (O'Reilly)
- Dean, Barroso. The Tail at Scale, Communications of the ACM, 2013
- Chandra, Toueg. Unreliable Failure Detectors for Reliable Distributed Systems, JACM 1996
- Python: random
- Lamport. Distribution (email, 1987)
