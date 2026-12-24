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
updated: 2026-12-24
---

# Paxos and relatives: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Consensus and Raft](../08-consensus-and-raft/basics.en.md) · **Time:** ~3 h

**Paxos** (Lamport) is the first practical consensus algorithm and the basis of many systems (Chubby, Spanner, Cassandra for lightweight transactions — ⚠️ from literature). It is famous for being hard to understand, although the core is two simple phases. The module implements **single-decree Paxos** (choose **one** value) in Python 3.14 and checks its safety with 3000 random schedules with message loss. Output is copied from runs.

## What this module is about

Two administrators want to choose the color of the shop banner at once: one proposes blue, the other green. The storing nodes must choose exactly one value and a value chosen once must never change even if the proposers fail or are late. This is the single-decree consensus problem and the Paxos algorithm solves it in two phases. The module shows the roles, the rule "adopt the already accepted value" as the core of safety and three scenarios: without competition, with a late proposal and with two proposers competing. The running example is choosing a value for a shared parameter. It builds on [module 08](../08-consensus-and-raft/basics.en.md) (consensus, majority, epochs): Raft can be seen as Paxos with a ready scheme for a log.

By the end of the module the reader can:

- name the Paxos roles and describe the two phases;
- explain the rule of choosing a value in the second phase and why it ensures safety;
- trace the competition of proposers and explain why a retry with a larger number is needed;
- relate Paxos to Raft and to the multi- variant.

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

## An analogy: voting with application numbers

An organizer collects applications; each has a unique number, the larger the fresher. Before proposing their own they ask the keepers: "do you promise not to accept applications with a number smaller than mine? And what have you already accepted?" If anyone has already accepted a value the organizer must propose exactly it, the freshest of those accepted: possibly it has already gathered a majority and cannot be changed. If nobody accepted anything they propose their own. This way any two attempts lead to one value.

```mermaid
sequenceDiagram
    participant P as Proposer
    participant A as Acceptors (3)
    P->>A: prepare(n)
    A-->>P: promise + already accepted (n, v)
    Note over P: pick v of the highest accepted n, else own
    P->>A: accept(n, v)
    A-->>P: accepted (majority = chosen)
```

## A scenario: four scenarios of choosing a value

`Acceptor` stores three numbers: the promised number and the number and value of the accepted one. `phase1` sends `prepare(n)` and collects promises, `choose_value` applies the safety rule (take the value with the highest accepted number, otherwise your own), `phase2` sends `accept(n, v)`. A value is chosen when a majority of three keepers accepted it. The scenarios go in order and the interleaving of messages is set by hand so the output is reproducible. The script `paxos.py` uses only the standard library (Python 3.13):

```python
class Acceptor:
    def __init__(self, name):
        self.name, self.promised, self.acc_n, self.acc_v = name, 0, 0, None
    def prepare(self, n):
        if n > self.promised:
            self.promised = n
            return ("promise", self.acc_n, self.acc_v)
        return None
    def accept(self, n, v):
        if n >= self.promised:
            self.promised, self.acc_n, self.acc_v = n, n, v
            return True
        return False

def phase1(n, acceptors):
    replies = [(a, a.prepare(n)) for a in acceptors]
    return [(a, r) for a, r in replies if r]

def choose_value(promises, own):
    """Safety rule: adopt the value with the highest accepted number, otherwise use your own."""
    accepted = [(r[1], r[2]) for _, r in promises if r[2] is not None]
    return max(accepted)[1] if accepted else own

def phase2(n, v, promises):
    return sum(a.accept(n, v) for a, _ in promises)

def chosen(acceptors):
    values = [a.acc_v for a in acceptors if a.acc_v is not None]
    return [v for v in set(values) if values.count(v) >= len(acceptors) // 2 + 1]

def fresh():
    return [Acceptor(c) for c in "XYZ"]

print("1. one proposer, no competition")
acc = fresh()
p = phase1(1, acc)
v = choose_value(p, "blue")
print("  prepare(1) promises:", len(p), "| accept(1, %s) accepted by:" % v, phase2(1, v, p), "| chosen:", chosen(acc))

print("2. a second proposer arrives AFTER the value was chosen")
p2 = phase1(2, acc)
v2 = choose_value(p2, "green")
print("  B wanted green, adopts:", v2, "| accepted by:", phase2(2, v2, p2), "| chosen:", chosen(acc))

print("3. duelling proposers: B's prepare lands between A's phases")
acc = fresh()
pa = phase1(1, acc)
pb = phase1(2, acc)                                  # B overtakes: acceptors now promise 2
print("  A accept(1, blue) accepted by:", phase2(1, choose_value(pa, "blue"), pa), "-> A must retry with a higher number")
vb = choose_value(pb, "green")
print("  B accept(2, %s) accepted by:" % vb, phase2(2, vb, pb), "| chosen:", chosen(acc))

print("4. A's accept reached only X before A crashed; B talks to Y and Z only")
acc = fresh()
pa = phase1(1, acc)
acc[0].accept(1, "blue")                             # blue is accepted by 1 of 3: not chosen
pb = phase1(2, acc[1:])
vb = choose_value(pb, "green")
print("  B sees accepted values:", [r[2] for _, r in pb], "-> proposes", vb, "| accepted by:", phase2(2, vb, pb))
print("  chosen now:", chosen(acc), "| X still holds", (acc[0].acc_n, acc[0].acc_v))
pc = phase1(3, acc[:2])                              # a later proposer asks X and Y
print("  a later proposer sees:", [(r[1], r[2]) for _, r in pc], "-> must adopt", choose_value(pc, "red"))
```

```text
1. one proposer, no competition
  prepare(1) promises: 3 | accept(1, blue) accepted by: 3 | chosen: ['blue']
2. a second proposer arrives AFTER the value was chosen
  B wanted green, adopts: blue | accepted by: 3 | chosen: ['blue']
3. duelling proposers: B's prepare lands between A's phases
  A accept(1, blue) accepted by: 0 -> A must retry with a higher number
  B accept(2, green) accepted by: 3 | chosen: ['green']
4. A's accept reached only X before A crashed; B talks to Y and Z only
  B sees accepted values: [None, None] -> proposes green | accepted by: 2
  chosen now: ['green'] | X still holds (1, 'blue')
  a later proposer sees: [(1, 'blue'), (2, 'green')] -> must adopt green
```

### Walkthrough

- Scenario 1: one proposer, three promises, three acceptances, `blue` is chosen. This is the "happy path" with two message exchanges.
- Scenario 2: `B` came later and wanted `green` but in reply to `prepare(2)` the keepers reported that they had already accepted `blue`. By the rule `B` must propose `blue` and itself helps bring it to the end: a chosen value does not change however many proposers come. This is what safety is.
- Scenario 3: `prepare(2)` from `B` wedged between the phases of `A` and the keepers promised number 2. When `A` sent `accept(1, blue)` all refused (`accepted by: 0`): `A` must retry with a larger number. `B` brought `green` to acceptance. If `A` and `B` kept overtaking each other no value would be chosen: this is a livelock. So practical implementations choose one leader-proposer and this leads to Multi-Paxos and Raft.
- Scenario 4 is the subtlest: `blue` is accepted by only one keeper and so is not chosen. `B`, reaching the two others, saw nothing and proposed `green`, got a majority — `green` is chosen. The keeper `X` still holds `(1, blue)` but the next proposer, asking `X` and `Y`, sees `(1, blue)` and `(2, green)` and takes the value with the highest number — `green`. A value accepted by a minority may vanish, one chosen by a majority may not.

## When to use what

| Algorithm | Feature | When |
|---|---|---|
| Paxos (single-decree) | choosing one value | explanation, a building block |
| Multi-Paxos | a sequence of values with a leader | a log, a database |
| Raft | the same but with a clear scheme of leader and log | implementations, learning |
| Zab (ZooKeeper) | order of broadcast messages | coordination |
| EPaxos | leaderless, fast paths | many regions, rare conflicts |

Comparison: Paxos is a proof that choosing a value is possible and Raft is an engineering recipe for a log. When consensus is needed a ready implementation is taken (etcd, Consul, ZooKeeper) and Paxos is not written from scratch: errors in corners (membership change, restarts) make homemade versions dangerous.

## Try it yourself

1. In scenario 3 repeat `A` with number 3. Which value is chosen?
2. What happens if two proposers use the same number 2?
3. Why must proposal numbers be unique?

<details>
<summary>Answers</summary>

1. `green`: phase 1 with number 3 shows the accepted `(2, green)` and `A` must adopt it and not `blue`. The result is the same as `B`'s.
2. The second `prepare(2)` gets zero promises: the condition `n > promised` is false. An equal number does not let two proposers go in parallel so the number is built from `(counter, proposer id)`.
3. Otherwise two different values with one number could get majorities on different sets of keepers and the rule "take the value with the highest number" would stop determining the choice unambiguously.

</details>

## Summary

- Paxos chooses one value in two phases: preparation (a promise and information about what is accepted) and acceptance.
- A value is chosen when a majority accepted it; a chosen one does not change.
- A proposer must take the accepted value with the highest number: this is safety.
- Competing proposers may block each other; a single leader helps (Multi-Paxos, Raft).

**Next:** consensus is also needed when an operation touches the data of several nodes at once: how to commit a change atomically in several stores is in the module [Distributed transactions](../10-distributed-transactions/basics.en.md).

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
