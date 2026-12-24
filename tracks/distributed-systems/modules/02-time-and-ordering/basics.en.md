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
updated: 2026-12-24
---

# Time and ordering of events: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Distributed systems fundamentals](../01-fundamentals/basics.en.md) · **Time:** ~2 h

On one machine a single time counter defines "earlier" and "later". In a distributed system each machine has its own clock, and the clocks diverge. How then do we know what happened first? The module shows why physical clocks cannot be trusted for event order and introduces logical clocks in Python 3.14. Output is copied from runs.

## What this module is about

A customer added a book to the cart on a phone and a pen on a laptop, both devices being offline. When the connection appears the system must decide what is in the cart. If the "last write by time" is chosen one of the edits is lost because the device clocks diverge. The module shows why physical clocks cannot be trusted for event order and introduces ordering by causality: the "happened-before" relation, Lamport clocks and vector clocks that can detect concurrent edits. The running example is an order cart on two devices. It builds on [module 01](../01-fundamentals/basics.en.md): nodes work independently and messages are lost and delayed so there is no common "now".

By the end of the module the reader can:

- explain why "last write by time" loses data when clocks are skewed;
- define the "happened-before" relation and concurrency of events;
- compare vector clocks and tell "before", "after" and "concurrent";
- merge concurrent edits instead of silently losing one.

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

## An analogy: letters without dates

Two people edit a shared document and send each other copies by mail. If edits are reconciled by the stamps on envelopes we will be wrong: one person's clock runs fast. It is more reliable to keep a counter "my edit number and how many of my neighbor's edits I have seen". If you have seen all of the neighbor's edits your copy is newer. If neither has — the edits went in parallel and the copies must be merged and not one chosen. Such a counter is a vector clock.

```mermaid
flowchart TD
    A["phone: book, clock (1,0)"] --> C{compare clocks}
    B["laptop: pen, clock (0,1)"] --> C
    C -->|"before / after"| N[take the newer cart]
    C -->|concurrent| M[merge: book + pen]
    C -->|"LWW by wall clock"| L[keeps one cart: pen is lost]
```

## A scenario: a cart on two devices

`Replica` stores a set of items and a vector clock: one counter per replica which grows on each local edit. `compare` compares two vectors. `sync_lww` picks a cart by a timestamp, `sync_vector` by vectors: it takes a newer cart whole and merges concurrent edits. The laptop clock is two seconds behind so its later edit gets a smaller stamp. The script `cart.py` uses only the standard library (Python 3.13):

```python
def compare(x, y):
    le, ge = all(a <= b for a, b in zip(x, y)), all(a >= b for a, b in zip(x, y))
    return "equal" if le and ge else "before" if le else "after" if ge else "concurrent"

class Replica:
    """A cart replica: items plus a vector clock (one counter per replica)."""
    def __init__(self, idx, n=2):
        self.idx, self.items, self.clock = idx, set(), [0] * n
    def add(self, item):
        self.items.add(item)
        self.clock[self.idx] += 1
    def state(self):
        return set(self.items), tuple(self.clock)

def sync_lww(a_ts, b_ts, a, b):
    """Last-write-wins by wall-clock time: the whole cart of the newer timestamp replaces the other."""
    return a if a_ts > b_ts else b

def sync_vector(a, b):
    """Compare vector clocks: take the newer cart, or merge when the edits are concurrent."""
    (ia, ca), (ib, cb) = a.state(), b.state()
    verdict = compare(ca, cb)
    if verdict in ("equal", "after"):
        return ia, verdict
    if verdict == "before":
        return ib, verdict
    return ia | ib, verdict                      # concurrent: keep both edits

phone, laptop = Replica(0), Replica(1)
phone.add("book")                                # an edit on the phone ...
laptop.add("pen")                                # ... and an edit on the laptop, while offline
print("phone :", phone.state())
print("laptop:", laptop.state())

# the laptop's clock is 2 seconds behind, so its later edit has the smaller timestamp
winner = sync_lww(a_ts=1002.0, b_ts=1000.5, a=phone.state()[0], b=laptop.state()[0])
print("LWW keeps:", sorted(winner), "-> the pen is lost")

merged, verdict = sync_vector(phone, laptop)
print("vector clocks say:", verdict, "-> merged cart:", sorted(merged))

# after the merge both replicas continue from the merged state
joined = [max(a, b) for a, b in zip(phone.clock, laptop.clock)]
for r in (phone, laptop):                        # separate copies: replicas must not share state
    r.items, r.clock = set(merged), list(joined)
laptop.add("ink")
print("later edit:", sync_vector(phone, laptop)[1], "->", sorted(sync_vector(phone, laptop)[0]))
```

```text
phone : ({'book'}, (1, 0))
laptop: ({'pen'}, (0, 1))
LWW keeps: ['book'] -> the pen is lost
vector clocks say: concurrent -> merged cart: ['book', 'pen']
later edit: before -> ['book', 'ink', 'pen']
```

### Walkthrough

- Before synchronization the phone has the state `({book}, (1, 0))` and the laptop `({pen}, (0, 1))`. Each replica increased only its own counter: they did not see each other's edits.
- `LWW keeps: ['book']`: the laptop edited later in real time but its clock is behind, the stamp 1000.5 is smaller than 1002.0 and the cart is replaced whole by the phone's. The pen is lost without an error and without a trace. This is not a rare case: clock skews of milliseconds and seconds are normal and any "the larger stamp wins" policy loses data.
- The vectors `(1, 0)` and `(0, 1)` are incomparable: neither is smaller than the other componentwise and `compare` returns `concurrent`. This is not a "tie in time" but an established fact: the edits did not know about each other. The server knows there is a conflict and merges the sets: `[book, pen]`.
- After the merge both replicas get copies of the merged state and the merged vector (copies and not shared objects: otherwise an edit of one would "fix" the other and the conflict would not be detected). The edit `ink` on the laptop gave `before` for the phone: now the phone simply lags behind and the laptop state is taken whole.
- Lamport clocks give less: `a → b` implies `L(a) < L(b)` but not conversely so they cannot tell concurrent events from ordered ones. Vector clocks can but cost one counter per participant. The choice between them is a compromise between the size of a stamp and precision.

## When to use what

| Approach | Suits | Does not suit, better |
|---|---|---|
| time by a stamp (LWW) | caches, metrics where loss is acceptable | carts, documents, payments |
| Lamport clocks | a single order of events, a journal | it must be known whether edits were concurrent |
| vector clocks | detecting edit conflicts | thousands of participants: the vector is too large |
| a single server (one ordering) | a single write point is acceptable | offline edits and several regions |
| CRDT ([module 11](../11-crdt/basics.en.md)) | automatic conflict-free merge | operations that cannot be made commutative |

Comparison: vector clocks are the same as branches in Git. If one history contains the other a fast-forward is done; if branches diverged a merge is needed. Clocks by a stamp are "take the file with the last modification date", which nobody does in Git precisely because of lost edits. Implementation in databases: [Dynamo and leaderless replication](../13-dynamo-and-leaderless/basics.en.md).

## Try it yourself

1. Call `sync_vector` for two fresh replicas without edits. What is returned?
2. Add an item only to the first replica and compare `sync_vector(a, b)` and `sync_vector(b, a)`.
3. Remove "book" on the phone (take it out of the set and increase the counter) and add "pen" on the laptop, then synchronize. What is in the cart?

<details>
<summary>Answers</summary>

1. `(set(), 'equal')`: the vectors are equal and there is no difference.
2. `after` and `before`: the result depends on the order of arguments and in both cases the edit with the larger vector is taken.
3. `{book, pen}` with the verdict `concurrent`: a union brings back the removed item. Removals need deletion marks or a CRDT ([module 11](../11-crdt/basics.en.md)).

</details>

## Summary

- Physical clocks diverge; choosing by a stamp loses a later edit.
- Order is defined by causality: `a → b`; events without a causal link are concurrent.
- Lamport clocks give a consistent order but do not distinguish concurrency.
- Vector clocks detect a conflict; a conflict must be merged and not a winner chosen.

**Next:** a vector lets you know that a node lags behind but how to know that a node does not work at all? This is the topic of the module [Failure detection](../04-failure-detection/basics.en.md). How nodes exchange messages is in the module [Communication](../03-communication/basics.en.md).

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- Lamport. Time, Clocks, and the Ordering of Events in a Distributed System, CACM 1978
- Fidge. Timestamps in Message-Passing Systems That Preserve the Partial Ordering, 1988
- Mattern. Virtual Time and Global States of Distributed Systems, 1989
- Kulkarni et al. Logical Physical Clocks and Consistent Snapshots in Globally Distributed Databases, 2014
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 8 (O'Reilly)
- RFC 5905: Network Time Protocol Version 4
