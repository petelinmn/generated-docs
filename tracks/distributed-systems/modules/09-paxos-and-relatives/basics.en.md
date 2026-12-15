---
title: "Paxos and relatives: basics"
lang: en
track: distributed-systems
kind: module
doc: basics
slug: 09-paxos-and-relatives
part: 2
tags: [paxos, multi-paxos, viewstamped-replication, zab, consensus, proposer, acceptor, ballot, flexible-paxos, livelock]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# Paxos and relatives: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Consensus and Raft](../08-consensus-and-raft/basics.en.md) · **Time:** ~3 h

**Paxos** (Lamport) is the first practical consensus algorithm and the basis of many systems (Chubby, Spanner, Cassandra for lightweight transactions — ⚠️ from literature). It is famous for being hard to understand, although the core is two simple phases. The module implements **single-decree Paxos** (choose **one** value) in Python 3.14 and checks its safety with 3000 random schedules with message loss. Output is copied from runs.

## Roles and two phases

- A **proposer** wants its value to be chosen.
- **Acceptors** hold state; a value is **chosen** when a majority of acceptors accepted it.
- Learners learn the result (in the code — the `chosen_values` check).

Each proposal has a **unique number** `n` (the larger number wins).

**Phase 1 (prepare).** The proposer sends `prepare(n)`. An acceptor, if `n` is greater than anything it promised before, **promises** not to accept proposals with smaller numbers and returns **what it has already accepted** (number and value).

**Phase 2 (accept).** If a majority answered, the proposer chooses a value: **if among the replies there is an already accepted value — it takes the value with the highest number**, otherwise its own. It sends `accept(n, v)`; an acceptor accepts if it has not promised a larger number. The value is chosen when accepted by a majority.

The rule "take the already accepted value" is the essence of Paxos safety: **a chosen value never changes**.

```python
import random

class Acceptor:
    def __init__(self): self.promised, self.accepted_n, self.accepted_v = 0, 0, None
    def prepare(self, n):                                           # phase 1b
        if n > self.promised:
            self.promised = n
            return ("promise", self.accepted_n, self.accepted_v)    # tells the proposer what it has already accepted
        return None
    def accept(self, n, v):                                         # phase 2b
        if n >= self.promised:
            self.promised, self.accepted_n, self.accepted_v = n, n, v
            return True
        return False

class Proposer:
    def __init__(self, pid, value, n_proposers):
        self.pid, self.value, self.step_n, self.k = pid, value, n_proposers, pid
        self.phase, self.n, self.v, self.decided = 1, pid, None, None
    def next_round(self):
        self.n += self.step_n                                       # proposal numbers are unique: pid + k * n_proposers
        self.phase = 1

    def step(self, acceptors, rng, reach=1.0):
        quorum = len(acceptors) // 2 + 1
        ok = [a for a in acceptors if rng.random() < reach]         # the acceptors this message exchange reaches
        if self.phase == 1:
            promises = [r for r in (a.prepare(self.n) for a in ok) if r]
            if len(promises) >= quorum:
                best = max(promises, key=lambda r: r[1])            # the value with the highest accepted proposal number...
                self.v = best[2] if best[1] > 0 else self.value     # ...MUST be adopted; only otherwise use our own
                self.phase = 2
            else:
                self.next_round()
        else:
            acks = sum(a.accept(self.n, self.v) for a in ok)
            if acks >= quorum: self.decided = (self.n, self.v)
            else: self.next_round()

def chosen_values(acceptors):
    """A value is chosen when a majority of acceptors have accepted the same proposal number."""
    quorum, by_n = len(acceptors) // 2 + 1, {}
    for a in acceptors:
        if a.accepted_n: by_n.setdefault(a.accepted_n, []).append(a.accepted_v)
    return {vs[0] for n, vs in by_n.items() if len(vs) >= quorum}
```

```python
# (Acceptor, Proposer, chosen_values from above)
rng = random.Random(0)
acc = [Acceptor() for _ in range(5)]
p1 = Proposer(1, "A", 2)
while not p1.decided: p1.step(acc, rng)
print("proposer 1 proposes 'A' ->", "decided", p1.decided, "| acceptors hold:", [(a.accepted_n, a.accepted_v) for a in acc])
p2 = Proposer(2, "B", 2)                                            # a later proposer wants 'B'
while not p2.decided: p2.step(acc, rng)
print("proposer 2 proposes 'B' ->", "decided", p2.decided, "  (it had to adopt the chosen value)")
print("values chosen overall:", chosen_values(acc))
```

```text
proposer 1 proposes 'A' -> decided (1, 'A') | acceptors hold: [(1, 'A'), (1, 'A'), (1, 'A'), (1, 'A'), (1, 'A')]
proposer 2 proposes 'B' -> decided (2, 'A')   (it had to adopt the chosen value)
values chosen overall: {'A'}
```

The first proposer got `'A'` chosen: all five acceptors hold `(1, 'A')`. The second proposer wanted `'B'`, but in phase 1 learned that `'A'` was already accepted and **adopted exactly it** (`decided (2, 'A')`). The result: a single chosen value `{'A'}`.

## How many acceptors are needed

```python
# (Acceptor, Proposer from above)
class Dead(Acceptor):
    def prepare(self, n): return None
    def accept(self, n, v): return False

for alive in (5, 4, 3, 2):
    group = [Acceptor() for _ in range(alive)] + [Dead() for _ in range(5 - alive)]
    q = Proposer(1, "A", 1)
    for _ in range(30):
        if not q.decided: q.step(group, random.Random(1))
    print(f"{alive} of 5 acceptors alive: decided = {q.decided}")
```

```text
5 of 5 acceptors alive: decided = (1, 'A')
4 of 5 acceptors alive: decided = (1, 'A')
3 of 5 acceptors alive: decided = (1, 'A')
2 of 5 acceptors alive: decided = None
```

With 5, 4 and 3 live of 5 a decision is made, with **2 live — not**: a majority (3 of 5) is unavailable. Paxos survives the failure of a **minority**, like Raft.

## Key points

- Paxos: two phases, unique proposal numbers, a majority of acceptors.
- Safety: in phase 2 the value with the highest number from the phase 1 replies must be taken.
- The choice of the value does not depend on who proposed it and when.
- A majority of live acceptors is needed.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- Lamport. Paxos Made Simple, ACM SIGACT News 2001
- Lamport. The Part-Time Parliament, TOCS 1998
- Oki, Liskov. Viewstamped Replication: A New Primary Copy Method to Support Highly-Available Distributed Systems, PODC 1988
- Liskov, Cowling. Viewstamped Replication Revisited, MIT-CSAIL-TR-2012-021
- Junqueira, Reed, Serafini. Zab: High-performance broadcast for primary-backup systems, DSN 2011
- Van Renesse, Altinbuken. Paxos Made Moderately Complex, ACM Computing Surveys 2015
- Howard, Malkhi, Spiegelman. Flexible Paxos: Quorum intersection revisited, 2016
