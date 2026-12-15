---
title: "Paxos and relatives: advanced"
lang: en
track: distributed-systems
kind: module
doc: advanced
slug: 09-paxos-and-relatives
part: 2
tags: [paxos, multi-paxos, viewstamped-replication, zab, consensus, proposer, acceptor, ballot, flexible-paxos, livelock]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# Paxos and relatives: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Safety check

Paxos safety — "two different values are never chosen" — we check on 3000 random schedules: three proposers with different values (`A`, `B`, `C`), five acceptors, message loss (50%, 80% or 100% of acceptors reachable per exchange), 60 steps.

```python
# (Acceptor, Proposer, chosen_values from above)
violations = decided_runs = 0
for seed in range(3000):
    rng = random.Random(seed)
    acc = [Acceptor() for _ in range(5)]
    props = [Proposer(i + 1, "ABC"[i], 3) for i in range(3)]
    seen = set()
    for _ in range(60):
        p = rng.choice(props)
        if p.decided: continue
        p.step(acc, rng, reach=rng.choice([0.5, 0.8, 1.0]))          # random message loss
        seen |= chosen_values(acc)
    violations += len(seen) > 1
    decided_runs += any(p.decided for p in props)
print("schedules:", 3000, "| runs where some proposer decided:", decided_runs, "| runs where two different values were chosen:", violations)
```

```text
schedules: 3000 | runs where some proposer decided: 3000 | runs where two different values were chosen: 0
```

In none of the 3000 schedules were two different values chosen, and in each some proposer reached a decision. This is not a proof but a **check on random schedules**: it catches a bug if the bug is frequent. Let us show the check is sensitive — **break** the algorithm by removing the "take the already accepted value" rule:

```python
# (Acceptor, Proposer, chosen_values from above)
class BrokenProposer(Proposer):
    def step(self, acceptors, rng, reach=1.0):
        quorum = len(acceptors) // 2 + 1
        ok = [a for a in acceptors if rng.random() < reach]
        if self.phase == 1:
            promises = [r for r in (a.prepare(self.n) for a in ok) if r]
            if len(promises) >= quorum: self.v, self.phase = self.value, 2          # BUG: ignores already accepted values
            else: self.next_round()
        else:
            acks = sum(a.accept(self.n, self.v) for a in ok)
            if acks >= quorum: self.decided = (self.n, self.v)
            else: self.next_round()

violations = 0
for seed in range(3000):
    rng = random.Random(seed)
    acc = [Acceptor() for _ in range(5)]
    props = [BrokenProposer(i + 1, "ABC"[i], 3) for i in range(3)]
    seen = set()
    for _ in range(60):
        p = rng.choice(props)
        if p.decided: continue
        p.step(acc, rng, reach=rng.choice([0.5, 0.8, 1.0]))
        seen |= chosen_values(acc)
    violations += len(seen) > 1
print("broken Paxos: runs where two different values were chosen:", violations, "of 3000")
```

```text
broken Paxos: runs where two different values were chosen: 3000 of 3000
```

In **all 3000** schedules the broken algorithm chose two different values: safety is violated. So the phase 2 rule is not an optimization but a necessary condition.

## Liveness: dueling proposers

Paxos is always safe but **does not guarantee termination** (FLP, [module 08](../08-consensus-and-raft/advanced.en.md)). Two proposers can forever interfere with each other: each new `prepare` invalidates the other's `accept`.

```python
# (Acceptor, Proposer from above)
def duel(schedule, rounds=40, seed=1):
    rng = random.Random(seed)
    acc = [Acceptor() for _ in range(5)]
    p = [Proposer(1, "A", 2), Proposer(2, "B", 2)]
    for step in range(rounds):
        who = p[step % 2] if schedule == "alternating" else rng.choice(p)
        if not who.decided: who.step(acc, rng)
        if p[0].decided or p[1].decided: return step + 1
    return None

print("livelock schedule: decided after", duel("livelock"), "steps (None = not within 40 steps)")
res = [duel("random", seed=s) for s in range(500)]
print("random schedule: decided within 40 steps in", sum(r is not None for r in res), "of 500 runs; average steps =", round(sum(r for r in res if r) / sum(r is not None for r in res), 1))
```

```text
livelock schedule: decided after None steps (None = not within 40 steps)
random schedule: decided within 40 steps in 500 of 500 runs; average steps = 3.0
```

On the "evil" schedule (prepare P1, prepare P2, then alternating accept and a new prepare) no decision is made in 40 steps; on a random schedule a decision comes in 500 of 500 runs in 3 steps on average. In practice the duel is broken by **random delays** before a retry and by **choosing a single leading proposer**.

## From single-decree Paxos to a log: Multi-Paxos

Single-decree Paxos chooses one value. A replicated log is a sequence of values: **Multi-Paxos** runs a separate instance for each log index. To avoid paying two phases per entry, a stable **leader** executes phase 1 **once** for all future indices and then sends only phase 2 (⚠️ from literature). Then normal operation resembles Raft: a leader, one round trip and a majority acknowledgment.

## Related protocols

| Protocol | Idea | Difference |
|---|---|---|
| Multi-Paxos | a separate Paxos per log index, a stable leader | allows "holes" in the log; details are not fixed |
| Viewstamped Replication (VR) | a primary copy, **views**, view change | close to Raft; appeared earlier than Lamport's Paxos in practical form |
| Zab (ZooKeeper) | primary-to-backups broadcast order, epochs | focus on ordered delivery and recovery |
| Raft | a strong leader, a log without holes, terms | easier to understand; a rigid structure |

All are **equivalent in safety** and differ in structure, log constraints and the way the leader changes. ⚠️ The table is from literature, not run.

## Checklist

- Do not implement Paxos "from memory": use a proven implementation (etcd/Raft, ZooKeeper) or check against a formal specification (TLA+).
- Checks on random schedules and fault injection are mandatory ([module 16](../16-testing-distributed-systems/overview.en.md)).
- Unique proposal numbers (an identifier + a counter).
- Persist the acceptor's state (`promised`, `accepted`) to disk before replying.
- Limit duels: a random delay and a single proposer.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- Lamport. Paxos Made Simple, ACM SIGACT News 2001
- Lamport. The Part-Time Parliament, TOCS 1998
- Oki, Liskov. Viewstamped Replication: A New Primary Copy Method to Support Highly-Available Distributed Systems, PODC 1988
- Liskov, Cowling. Viewstamped Replication Revisited, MIT-CSAIL-TR-2012-021
- Junqueira, Reed, Serafini. Zab: High-performance broadcast for primary-backup systems, DSN 2011
- Van Renesse, Altinbuken. Paxos Made Moderately Complex, ACM Computing Surveys 2015
- Howard, Malkhi, Spiegelman. Flexible Paxos: Quorum intersection revisited, 2016
