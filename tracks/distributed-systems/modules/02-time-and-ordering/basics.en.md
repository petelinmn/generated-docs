---
title: "Time and ordering of events: basics"
lang: en
track: distributed-systems
kind: module
doc: basics
slug: 02-time-and-ordering
part: 1
tags: [logical-clocks, lamport-clock, vector-clock, hybrid-logical-clock, happens-before, clock-skew, last-write-wins, causality, ntp]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# Time and ordering of events: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Distributed systems fundamentals](../01-fundamentals/basics.en.md) · **Time:** ~2 h

On one machine a single time counter defines "earlier" and "later". In a distributed system each machine has its own clock, and the clocks diverge. How then do we know what happened first? The module shows why physical clocks cannot be trusted for event order and introduces logical clocks in Python 3.14. Output is copied from runs.

## Physical clocks and their offset

The clocks of different machines differ (skew) and "run away" (drift); synchronization with the [NTP](https://www.rfc-editor.org/rfc/rfc5905) protocol gives a precision on the order of milliseconds, but not zero, and may step time back. If we pick the "last write" by timestamps (last-write-wins, LWW), data is lost:

```python
class Node:
    """A node whose clock is off by `skew` milliseconds from true time."""
    def __init__(self, name, skew):
        self.name, self.skew = name, skew
    def now(self, true_time):
        return true_time + self.skew

store = {}                                           # key -> (timestamp, value): last-write-wins by timestamp
def lww_write(key, value, ts):
    if key not in store or ts > store[key][0]:
        store[key] = (ts, value)
```

```python
# (Node, store, lww_write from above)
a, b = Node("A", skew=+50), Node("B", skew=0)        # A's clock runs 50 ms ahead
lww_write("x", "from A (true time 1000)", a.now(1000))
lww_write("x", "from B (true time 1020, later)", b.now(1020))
print("stored:", store["x"])
print("the later write in real time was lost:", store["x"][1].startswith("from A"))
```

```text
stored: (1050, 'from A (true time 1000)')
the later write in real time was lost: True
```

Node A with a clock 50 ms ahead wrote a value at true time 1000, node B — **later**, at 1020. But A's timestamp (1050) is greater than B's (1020), and the store kept the **earlier** write: the later write is lost. Physical clocks do not give a reliable event order across machines.

## The "happened-before" relation

Lamport proposed to give up physical time and define the order by causality. Event *a* **happened before** *b* (`a → b`) if:

1. *a* and *b* are on one process and *a* is earlier;
2. *a* is a send of a message and *b* is its receipt;
3. transitivity: `a → c` and `c → b` ⇒ `a → b`.

If neither `a → b` nor `b → a`, the events are **concurrent**: they could not have affected each other. Concurrent does not mean "at the same time" but "without a causal link".

## Lamport clocks

Each process keeps a counter: it increments it on every event, sends it with a message, and on receipt takes `max(own, received) + 1`.

```python
class Lamport:
    """Lamport logical clock: tick on every local event; on receive take max(local, message) + 1."""
    def __init__(self): self.t = 0
    def local(self):
        self.t += 1
        return self.t
    def send(self):
        return self.local()                          # the message carries the timestamp of the send event
    def receive(self, msg_t):
        self.t = max(self.t, msg_t) + 1
        return self.t
```

```python
# (Lamport from above)
p, q, r = Lamport(), Lamport(), Lamport()
a1 = p.local()                       # event a on P
m  = p.send()                        # P sends a message to Q
b1 = q.receive(m)                    # Q receives it: a -> b
c1 = r.local(); c2 = r.local(); c3 = r.local(); c4 = r.local()      # R does four unrelated local events
print("a (P) =", a1, " send =", m, " receive on Q =", b1)
print("R's events:", c1, c2, c3, c4)
print("a happened before b, and L(a) < L(b):", a1 < b1)
print("c4 (R) has a larger stamp than b (Q), but they are concurrent:", c4 > b1)
```

```text
a (P) = 1  send = 2  receive on Q = 3
R's events: 1 2 3 4
a happened before b, and L(a) < L(b): True
c4 (R) has a larger stamp than b (Q), but they are concurrent: True
```

Event `a` on P got 1, the send — 2, the receipt on Q — 3: `a → b` and `L(a) < L(b)`. But the converse is false: event `c4` on R has stamp 4, greater than `b`'s (3), although they are **concurrent**. The rule: `a → b` implies `L(a) < L(b)`, but `L(a) < L(b)` does **not** imply `a → b`.

To get a **total order**, ties are broken by process id:

```python
events = [(3, "P"), (3, "Q"), (1, "R"), (2, "P"), (2, "Q")]   # (Lamport stamp, process id)
print(sorted(events))
```

```text
[(1, 'R'), (2, 'P'), (2, 'Q'), (3, 'P'), (3, 'Q')]
```

Such an order is consistent with causality but arbitrarily orders concurrent events (more in [module 08](../08-consensus-and-raft/overview.en.md)).

## Vector clocks

To **recognize** concurrency each process keeps a vector of counters — one per process:

```python
class VClock:
    """Vector clock: one counter per process. v1 happened-before v2 iff v1 <= v2 componentwise and v1 != v2."""
    def __init__(self, pid, n):
        self.pid, self.v = pid, [0] * n
    def local(self):
        self.v[self.pid] += 1
        return tuple(self.v)
    def receive(self, other):
        self.v = [max(a, b) for a, b in zip(self.v, other)]
        return self.local()

def compare(x, y):
    le, ge = all(a <= b for a, b in zip(x, y)), all(a >= b for a, b in zip(x, y))
    return "equal" if le and ge else "before" if le else "after" if ge else "concurrent"
```

```python
# (VClock, compare from above)
P, Q, R = VClock(0, 3), VClock(1, 3), VClock(2, 3)
a = P.local()                        # (1,0,0)
send = P.local()                     # (2,0,0)  P sends to Q
b = Q.receive(send)                  # (2,1,0)
c = R.local()                        # (0,0,1)  unrelated event on R
print("a    =", a)
print("b    =", b)
print("c    =", c)
print("a vs b:", compare(a, b))
print("b vs c:", compare(b, c))
print("c vs a:", compare(c, a))
```

```text
a    = (1, 0, 0)
b    = (2, 1, 0)
c    = (0, 0, 1)
a vs b: before
b vs c: concurrent
c vs a: concurrent
```

`a = (1,0,0)` and `b = (2,1,0)`: `a ≤ b` componentwise, so `a` is **before** `b`. And `b = (2,1,0)` and `c = (0,0,1)` are incomparable — the events are **concurrent**. A vector lets you detect a conflict (two concurrent writes to one key) instead of silently picking one.

## Key points

- Physical clocks diverge; LWW by timestamps may lose a later write.
- `a → b` is the causal order; concurrent events are not causally related.
- Lamport clocks: `a → b ⇒ L(a) < L(b)`, but not conversely.
- Vector clocks distinguish "before", "after" and "concurrent".

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- Lamport. Time, Clocks, and the Ordering of Events in a Distributed System, CACM 1978
- Fidge. Timestamps in Message-Passing Systems That Preserve the Partial Ordering, 1988
- Mattern. Virtual Time and Global States of Distributed Systems, 1989
- Kulkarni et al. Logical Physical Clocks and Consistent Snapshots in Globally Distributed Databases, 2014
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 8 (O'Reilly)
- RFC 5905: Network Time Protocol Version 4
