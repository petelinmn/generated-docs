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
updated: 2026-12-24
---

# Distributed systems fundamentals: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Networks](../../../networks/overview.en.md) (general idea) · **Time:** ~2 h

A program on one machine either works or crashes as a whole. A distributed system — a set of machines talking over a network — behaves differently: some nodes may work and some not, messages are lost, delayed and duplicated, and what happened often **cannot** be determined. This module explains why this is hard with Python 3.14 simulations (with a fixed random seed, so the numbers are reproducible). Output is copied from runs.

## What this module is about

A program on one machine either works or crashes as a whole. A distributed system — a set of machines talking over a network — behaves differently: some nodes are alive and some not, messages are lost, delayed and duplicated and what happened often cannot be found out. The module explains why this is fundamentally hard and introduces three tools: a timeout as the only signal, idempotency as a way to repeat requests safely and availability arithmetic for chains and replicas. The running example is charging money for an order of an online shop. The prerequisite is a general idea of [networks](../../../networks/overview.en.md): a request and a response go over an unreliable channel. Python basics (classes, dictionaries) are from the [Python track](../../../python/modules/05-oop/basics.en.md).

By the end of the module the reader can:

- list the outcomes of one request and explain why a client cannot tell them apart;
- explain why repeating a request without idempotency is dangerous;
- compute the availability of a chain of dependencies and a set of replicas;
- name the assumption of independent failures and when it is violated.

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

## An analogy: a letter without a delivery receipt

You sent a registered letter asking to transfer money and got no reply. Three cases are possible: the letter did not arrive, the addressee did what was asked but the reply got lost or they have not yet replied. From outside they are indistinguishable. Sending a second letter "just in case" is dangerous: if the first arrived the money will be transferred twice. The way out is to put a reference number in each letter: the addressee, seeing a repeated number, answers "already done" and does not transfer again.

```mermaid
sequenceDiagram
    participant C as Client
    participant N as Network
    participant S as Server
    C->>N: pay(30, key)
    N--xS: request lost (case 1)
    C->>N: pay(30, key)
    N->>S: delivered
    S-->>N: ok
    N--xC: response lost (case 2)
    Note over C: timeout in both cases
    C->>N: retry pay(30, key)
    N->>S: delivered
    S-->>C: ok (already done, balance unchanged)
```

## A scenario: charging money and three outcomes of a call

`Server.pay` charges an amount and, if an idempotency key is passed, remembers the result. The dictionary `FATES` describes the fate of a call: the request is lost, the response is lost, all arrived. The function `call` models the network deterministically (without randomness) so the output is reproducible. The script `ambiguity.py` uses only the standard library (Python 3.13):

```python
class Server:
    def __init__(self):
        self.balance, self.seen = 100, {}
    def pay(self, amount, key=None):
        if key is not None and key in self.seen:
            return self.seen[key]              # answered again, not executed again
        self.balance -= amount
        if key is not None:
            self.seen[key] = "ok"
        return "ok"

# One call has four possible fates; the client sees only "ok" or "timeout".
FATES = {
    "request lost":  dict(req_arrives=False, resp_arrives=False),
    "response lost": dict(req_arrives=True,  resp_arrives=False),
    "all fine":      dict(req_arrives=True,  resp_arrives=True),
}

def call(server, amount, fate, key=None):
    if not fate["req_arrives"]:
        return "timeout"
    result = server.pay(amount, key)
    return result if fate["resp_arrives"] else "timeout"

print("1. what the client sees vs what happened")
for name, fate in FATES.items():
    s = Server()
    seen = call(s, 30, fate)
    print(f"  {name:14} client sees {seen:8} server balance {s.balance}")

print("2. retry after a timeout")
for use_key in (False, True):
    s = Server()
    key = "pay-42" if use_key else None
    fate_first = FATES["response lost"]                 # the worst case: work done, answer lost
    first = call(s, 30, fate_first, key)
    second = call(s, 30, FATES["all fine"], key) if first == "timeout" else first
    print(f"  idempotency key: {str(use_key):5} -> {second}, balance {s.balance} (expected 70)")

print("3. availability of a chain vs redundancy")
chain = 0.999 ** 3
replicas = 1 - (1 - 0.99) ** 3
print(f"  3 services in a chain at 99.9%: {chain:.4%}")
print(f"  3 independent replicas at 99%:  {replicas:.4%}")
```

```text
1. what the client sees vs what happened
  request lost   client sees timeout  server balance 100
  response lost  client sees timeout  server balance 70
  all fine       client sees ok       server balance 70
2. retry after a timeout
  idempotency key: False -> ok, balance 40 (expected 70)
  idempotency key: True  -> ok, balance 70 (expected 70)
3. availability of a chain vs redundancy
  3 services in a chain at 99.9%: 99.7003%
  3 independent replicas at 99%:  99.9999%
```

### Walkthrough

- Block 1: in two cases the client sees the same thing — `timeout` — but the server state differs: balance 100 (the request is lost) and 70 (the response is lost). From its observation the client cannot know whether the money was charged. This is the main difficulty of distributed systems: a timeout says "I did not receive an answer" and not "the work was not done".
- Block 2: the worst case — the work is done and the response is lost. The client repeats the request. Without a key the money is charged twice: balance 40 instead of 70. With the key `pay-42` the server found the repeated key, returned the earlier result and did not charge again: balance 70. An operation is called idempotent if repeating it gives the same effect as executing it once; for charging, it is provided by a key which the client generates once per logical operation.
- Block 3: a chain of three services at 99.9% gives 99.7%: the availability of a chain is lower than any link because all are needed for success (`0.999³`). Three independent replicas at 99% give 99.9999%: the failure of all three is unlikely (`1 − 0.01³`). But "independent" is a strong assumption: a shared rack, a shared update and a shared bug make failures dependent and the gain disappears.

## When to use what

| Approach | Suits | Does not suit, better |
|---|---|---|
| a retry with an idempotency key | payments, order creation | safe reads: no key is needed |
| a retry without a key | operations idempotent by nature (`PUT` of a value, a read) | charging, sending a letter: a key is needed |
| not retrying, showing an error | the action is not critical, a user will repeat | automatic background processes |
| redundancy (replicas) | high availability is needed | failures are dependent: different zones, versions are needed |
| a single machine | data fits, downtime is acceptable | availability requirements are higher than one machine gives |

Comparison: on one machine a function call either returned a result or threw an exception; on a network there is a third outcome — "unknown". Idempotency is an analogue of the "exactly once" transaction which a network cannot give by itself: it is imitated by a key and a table of already executed requests ([messaging in system design](../../../system-design/modules/08-messaging-and-events/basics.en.md)).

## Try it yourself

1. Repeat the payment with another key (`pay-43`) instead of `pay-42`. What is the balance?
2. Compute the availability of a chain of five services at 99.9%.
3. Compute the availability of three independent replicas at 90%.

<details>
<summary>Answers</summary>

1. 40: for the server it is a new operation and it is executed a second time. The key must stay constant for one logical operation and be generated by the client once before the first attempt.
2. `0.999⁵ ≈ 0.995`, that is 99.5%: each link of the chain takes away a share of availability.
3. `1 − 0.1³ = 0.999`, that is 99.9%: even unreliable replicas together give high availability — on condition that failures are independent.

</details>

## Summary

- A distributed system is distinguished by partial failures and an unreliable network.
- A timeout does not say whether the work was done; a safe retry requires idempotency.
- A chain of dependencies lowers availability, independent replicas raise it.
- Independence of failures is an assumption and not a given.

**Next:** if events on different nodes cannot be ordered by clocks, how to say what happened earlier at all? This is the topic of the module [Time and ordering](../02-time-and-ordering/basics.en.md).

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- Deutsch, Gosling. The Eight Fallacies of Distributed Computing (Sun Microsystems, 1994–97)
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 8 (O'Reilly)
- Dean, Barroso. The Tail at Scale, Communications of the ACM, 2013
- Chandra, Toueg. Unreliable Failure Detectors for Reliable Distributed Systems, JACM 1996
- Python: random
- Lamport. Distribution (email, 1987)
