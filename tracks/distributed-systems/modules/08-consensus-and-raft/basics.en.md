---
title: "Consensus and Raft: basics"
lang: en
track: distributed-systems
kind: module
doc: basics
slug: 08-consensus-and-raft
part: 2
tags: [consensus, raft, leader-election, log-replication, flp-impossibility, quorum, term, replicated-state-machine, split-vote]
versions: "Python 3.14"
status: draft
updated: 2026-12-24
---

# Consensus and Raft: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Replication basics](../05-replication-basics/basics.en.md), [Failure detection](../04-failure-detection/basics.en.md), [CAP](../07-cap-and-pacelc/basics.en.md) · **Time:** ~3 h

**Consensus** is a problem in which several nodes must **agree on one value**, even if some nodes fail and messages are lost. It is the basis of leader election, a consistent order of log entries, distributed locks and configuration (etcd, ZooKeeper, Consul use consensus). The module covers the **Raft** algorithm (Ongaro, Ousterhout) — an understandable variant of consensus — and implements it in Python 3.14 (about 100 lines) on a deterministic network simulation. Output is copied from runs.

## What this module is about

A cluster stores the shop configuration: who is the leader now, which features are on. The nodes must agree on one value even if some of them are down and messages were lost. This is consensus, the basis of leader election, a consistent log, distributed locks and stores like etcd and ZooKeeper. The module states the requirements for consensus, the FLP limit and shows how Raft obtains a decision through a majority: leader election and log replication. The running example is a log of configuration changes on five nodes. It builds on [module 05](../05-replication-basics/basics.en.md) (quorums and intersection), [module 04](../04-failure-detection/basics.en.md) (a leader failure is noticed with errors so epochs and tokens are needed) and [module 07](../07-cap-and-pacelc/basics.en.md) (consensus chooses C under a partition).

By the end of the module the reader can:

- name the three properties of consensus and explain the meaning of the FLP theorem;
- compute the majority and the number of survivable failures for a cluster of any size;
- explain when a log entry is considered committed;
- explain why a new leader must have all committed entries.

## What consensus requires

- **Agreement**: no two nodes decide differently.
- **Validity**: the decided value was proposed by someone.
- **Termination**: a decision is eventually made (provided a majority of nodes work and the network is "good").

The **FLP** theorem (Fischer, Lynch, Paterson) states: in an **asynchronous** network even with one possible failure there is no deterministic algorithm that always guarantees termination. Practical algorithms (Raft, Paxos) are always **safe** (agreement is never violated) and ensure **liveness** (termination) under partial synchrony: timeouts and randomness ([module 01](../01-fundamentals/advanced.en.md)).

## Raft on one page

A node is a **follower**, a **candidate** or a **leader**. Time is divided into **terms** — monotonically growing numbers. A term has at most one leader. The leader accepts client commands, appends them to its **log** and replicates them to the others; an entry is **committed** when stored on a **majority** of nodes. Each node applies committed entries to its state machine ([state machine replication](../05-replication-basics/advanced.en.md)).

Two subproblems: **leader election** and **log replication**.

## Leader election

A follower that has not heard from the leader for longer than a **random** timeout becomes a candidate: it increases the term, votes for itself and asks the others for votes (`RequestVote`). Having received the votes of a **majority**, it becomes the leader and sends heartbeats (`AppendEntries`). Each node votes **once per term**.

```python
import random
from collections import defaultdict

class Node:
    """One Raft server: term, vote, log of (term, command), role. Index 1 is the first log entry."""
    def __init__(self, nid, cluster):
        self.id, self.c = nid, cluster
        self.term, self.voted_for, self.log, self.commit = 0, None, [], 0
        self.role, self.up, self.votes, self.next_i, self.match_i = "follower", True, set(), {}, {}
        self.reset_timer()

    def reset_timer(self):
        self.timer = self.c.rng.randint(*self.c.timeout_range)          # randomized election timeout (in ticks)

    def last(self):
        return (len(self.log), self.log[-1][0] if self.log else 0)      # (last index, last term)

    def tick(self):
        if not self.up: return
        if self.role == "leader":
            if self.c.now % 3 == 0: self.broadcast_append()              # heartbeat every 3 ticks
            return
        self.timer -= 1
        if self.timer <= 0:                                              # nobody has spoken for a while: stand for election
            self.term += 1; self.role, self.voted_for, self.votes = "candidate", self.id, {self.id}
            self.reset_timer()
            li, lt = self.last()
            for p in self.c.ids:
                if p != self.id: self.c.send(self.id, p, ("RV", self.term, self.id, li, lt))

    def broadcast_append(self):
        for p in self.c.ids:
            if p == self.id: continue
            prev = self.next_i[p] - 1
            prev_term = self.log[prev - 1][0] if prev > 0 else 0
            self.c.send(self.id, p, ("AE", self.term, self.id, prev, prev_term, self.log[prev:], self.commit))

    def on_message(self, src, m):
        if not self.up: return
        kind, term = m[0], m[1]
        if term > self.term:                                             # a newer term: step down
            self.term, self.voted_for, self.role = term, None, "follower"
        if kind == "RV":
            _, _, cand, li, lt = m
            my_li, my_lt = self.last()
            up_to_date = (lt, li) >= (my_lt, my_li)                      # the candidate's log must be at least as up to date
            grant = term == self.term and self.voted_for in (None, cand) and up_to_date
            if grant: self.voted_for = cand; self.reset_timer()
            self.c.send(self.id, src, ("RVR", self.term, grant))
        elif kind == "RVR":
            if self.role == "candidate" and term == self.term and m[2]:
                self.votes.add(src)
                if len(self.votes) > len(self.c.ids) // 2:               # a majority: become the leader
                    self.role = "leader"
                    self.next_i = {p: len(self.log) + 1 for p in self.c.ids}
                    self.match_i = {p: 0 for p in self.c.ids}
                    self.c.leader_log.append((self.c.now, self.id, self.term))
                    self.broadcast_append()
        elif kind == "AE":
            _, _, leader, prev, prev_term, entries, leader_commit = m
            if term < self.term:
                self.c.send(self.id, src, ("AER", self.term, False, 0)); return
            self.role = "follower"; self.reset_timer()
            if prev > 0 and (len(self.log) < prev or self.log[prev - 1][0] != prev_term):
                self.c.send(self.id, src, ("AER", self.term, False, 0)); return   # the logs do not match at prev: the leader will back up
            for k, e in enumerate(entries):
                idx = prev + 1 + k
                if len(self.log) >= idx and self.log[idx - 1][0] != e[0]:
                    del self.log[idx - 1:]                               # a conflicting suffix is thrown away
                if len(self.log) < idx: self.log.append(e)
            if leader_commit > self.commit:
                self.commit = min(leader_commit, prev + len(entries))
            self.c.send(self.id, src, ("AER", self.term, True, prev + len(entries)))
        elif kind == "AER":
            if self.role != "leader" or term != self.term: return
            if m[2]:
                self.match_i[src] = max(self.match_i[src], m[3]); self.next_i[src] = self.match_i[src] + 1
                for n in range(len(self.log), self.commit, -1):          # commit the highest entry of OUR term stored on a majority
                    if self.log[n - 1][0] == self.term and 1 + sum(v >= n for p, v in self.match_i.items() if p != self.id) > len(self.c.ids) // 2:
                        self.commit = n; break
            else:
                self.next_i[src] = max(1, self.next_i[src] - 1)

class Cluster:
    def __init__(self, n=5, seed=0, timeout_range=(10, 20)):
        self.ids, self.rng, self.timeout_range, self.now = list(range(n)), random.Random(seed), timeout_range, 0
        self.nodes, self.inbox, self.groups, self.leader_log = {i: Node(i, self) for i in self.ids}, defaultdict(list), None, []

    def send(self, src, dst, msg):
        if self.groups and self.groups[src] != self.groups[dst]: return          # the partition drops it
        self.inbox[self.now + 1].append((src, dst, msg))                         # delivery takes 1 tick

    def run(self, ticks):
        for _ in range(ticks):
            self.now += 1
            for src, dst, msg in self.inbox.pop(self.now, []):
                if self.nodes[dst].up: self.nodes[dst].on_message(src, msg)
            for n in self.nodes.values(): n.tick()

    def leader(self):
        ls = [n for n in self.nodes.values() if n.up and n.role == "leader"]
        return max(ls, key=lambda n: n.term) if ls else None

    def submit(self, cmd):
        l = self.leader()
        if l is None: return None
        l.log.append((l.term, cmd)); return len(l.log)

    def partition(self, *groups):
        self.groups = {i: gi for gi, g in enumerate(groups) for i in g}
    def heal(self): self.groups = None
```

```python
# (Cluster, Node from above)
c = Cluster(5, seed=1)
c.run(60)
l = c.leader()
print("leader elected:", f"node {l.id}, term {l.term}", "| elections so far (tick, node, term):", c.leader_log)
old = l.id
l.up = False                                                    # the leader crashes
c.run(60)
l2 = c.leader()
print("after the crash of node", old, "-> new leader: node", l2.id, "term", l2.term, "| elections:", c.leader_log)
print("terms of the live nodes:", {n.id: n.term for n in c.nodes.values() if n.up})
```

```text
leader elected: node 2, term 1 | elections so far (tick, node, term): [(13, 2, 1)]
after the crash of node 2 -> new leader: node 1 term 2 | elections: [(13, 2, 1), (74, 1, 2)]
terms of the live nodes: {0: 2, 1: 2, 3: 2, 4: 2}
```

A cluster of 5 nodes chose node 2 as leader in term 1 (at tick 13). When the leader "crashed", the others got no heartbeats and after a while node 1 won in term 2. All live nodes moved to term 2.

**Why random timeouts?** If all nodes have the same timeout, they all become candidates **at once**, each votes for itself, and there is no majority — again and again:

```python
# (Cluster, Node from above)
def first_leader_term(timeout_range, seed):
    c = Cluster(5, seed, timeout_range)
    for _ in range(400):
        c.run(1)
        if c.leader(): return c.leader().term
    return None                                                  # no leader within 400 ticks

for label, rng in (("identical timeouts (15, 15)", (15, 15)), ("narrow range      (10, 11)", (10, 11)), ("narrow range      (10, 12)", (10, 12)), ("wide range        (10, 20)", (10, 20))):
    res = [first_leader_term(rng, s) for s in range(200)]
    ok = [r for r in res if r]
    print(f"{label}: leader within 400 ticks in {len(ok)}/200 runs; average term when elected = {sum(ok) / max(1, len(ok)):.2f}, worst = {max(ok, default=0)}")
```

```text
identical timeouts (15, 15): leader within 400 ticks in 0/200 runs; average term when elected = 0.00, worst = 0
narrow range      (10, 11): leader within 400 ticks in 200/200 runs; average term when elected = 1.24, worst = 4
narrow range      (10, 12): leader within 400 ticks in 200/200 runs; average term when elected = 1.06, worst = 2
wide range        (10, 20): leader within 400 ticks in 200/200 runs; average term when elected = 1.00, worst = 1
```

With identical timeouts (15, 15) no leader was chosen in any of the 200 runs in 400 ticks. With a narrow range (10, 11) **split votes** sometimes happen: an average term of 1.24, 4 at worst. With a wide one (10, 20) a leader is chosen on the first try in every one of the 200 runs.

## Log replication

The leader appends a command to its log and sends it with `AppendEntries`; followers check that their log matches **at the previous entry** (index and term) and append. When an entry is stored on a majority, the leader increases `commit` and announces it in the next messages.

```python
# (Cluster, Node from above)
c = Cluster(5, seed=1)
c.run(60)
for cmd in ("set x=1", "set y=2", "set x=3"):
    c.submit(cmd)
c.run(20)
print("logs and commit index per node:")
for n in c.nodes.values():
    print(f"  node {n.id} ({n.role:9}) commit={n.commit} log={[e[1] for e in n.log]}")
```

```text
logs and commit index per node:
  node 0 (follower ) commit=3 log=['set x=1', 'set y=2', 'set x=3']
  node 1 (follower ) commit=3 log=['set x=1', 'set y=2', 'set x=3']
  node 2 (leader   ) commit=3 log=['set x=1', 'set y=2', 'set x=3']
  node 3 (follower ) commit=3 log=['set x=1', 'set y=2', 'set x=3']
  node 4 (follower ) commit=3 log=['set x=1', 'set y=2', 'set x=3']
```

Three commands are replicated to all five nodes, and `commit = 3` on each.

## Key points

- Consensus: agreement, validity, termination; FLP — under asynchrony termination is not guaranteed.
- Raft: a term, one vote per term, a leader by majority, random timeouts.
- An entry is committed when it lies on a majority of nodes.
- A follower's log is checked at the previous entry (`prev_index`, `prev_term`).

## An analogy: a meeting where a majority decides

There are five people at a meeting. The chair proposes an entry for the minutes and it is considered accepted when at least three have recorded it: any two of the rest cannot accept the opposite decision because any two triples intersect in at least one person. If the chair disappears the new chair becomes the one whose minutes are not shorter than those of a majority: otherwise accepted decisions would vanish. The convocation number (term) does not let the old chair come back and command as if nothing had happened.

```mermaid
sequenceDiagram
    participant L as Leader A
    participant F as Followers B..E
    L->>L: append entry to own log
    L->>F: AppendEntries(entry)
    F-->>L: ack (from a majority)
    L->>L: commit: majority stores the entry
    L->>F: commit index advances
```

## A scenario: an entry is committed by a majority

Part 1 counts the majority for clusters of different sizes. Part 2 models log replication: the leader `A` appends an entry to its own log, sends it to the reachable followers and considers the entry committed when it is stored on a majority (3 of 5). Three entries go while the link gets worse: first all are available, then two followers, then one. Part 3 "drops" the leader and shows which candidates are entitled to become the new leader. This is a simplified model of one Raft mechanism: leader election, terms and log rollbacks are absent from it and are described in the sections below. The script `commit.py` uses only the standard library (Python 3.13):

```python
def majority(n):
    return n // 2 + 1

print("1. cluster size and failures tolerated")
for n in (1, 2, 3, 4, 5, 7):
    print(f"  {n} nodes: majority {majority(n)}, survives {n - majority(n)} failure(s)")

class Node:
    def __init__(self, name):
        self.name, self.log, self.up = name, [], True

def replicate(leader, followers, entry, reachable):
    """The leader appends, sends to reachable followers, and commits once a majority stores the entry."""
    leader.log.append(entry)
    stored = 1
    for f in followers:
        if f.name in reachable and f.up:
            f.log.append(entry)
            stored += 1
    committed = stored >= majority(len(followers) + 1)
    return committed, stored

nodes = [Node(c) for c in "ABCDE"]
leader, followers = nodes[0], nodes[1:]

print("2. replication with a majority")
for entry, reachable in [("set x=1", "BCDE"), ("set x=2", "BC"), ("set x=3", "B")]:
    ok, stored = replicate(leader, followers, entry, reachable)
    print(f"  {entry}: stored on {stored}/5 -> {'COMMITTED' if ok else 'not committed'}")

print("3. the leader crashes; a new leader must come from a node holding every committed entry")
leader.up = False
for cand in followers:
    has_all = cand.log[:2] == ["set x=1", "set x=2"]
    print(f"  candidate {cand.name}: log {cand.log} -> can win the election: {has_all}")
```

```text
1. cluster size and failures tolerated
  1 nodes: majority 1, survives 0 failure(s)
  2 nodes: majority 2, survives 0 failure(s)
  3 nodes: majority 2, survives 1 failure(s)
  4 nodes: majority 3, survives 1 failure(s)
  5 nodes: majority 3, survives 2 failure(s)
  7 nodes: majority 4, survives 3 failure(s)
2. replication with a majority
  set x=1: stored on 5/5 -> COMMITTED
  set x=2: stored on 3/5 -> COMMITTED
  set x=3: stored on 2/5 -> not committed
3. the leader crashes; a new leader must come from a node holding every committed entry
  candidate B: log ['set x=1', 'set x=2', 'set x=3'] -> can win the election: True
  candidate C: log ['set x=1', 'set x=2'] -> can win the election: True
  candidate D: log ['set x=1'] -> can win the election: False
  candidate E: log ['set x=1'] -> can win the election: False
```

### Walkthrough

- Part 1: the majority is `n // 2 + 1`. A cluster of 3 nodes survives one failure, of 5 — two, of 7 — three. Four nodes survive as many as three (one) so even sizes make no sense: an extra node increases costs but not resilience. Two nodes are enough for a majority only if both work, that is there is no fault tolerance.
- Part 2: the entry `x=1` is stored on all five and committed; `x=2` on three of five and also committed; `x=3` on two of five and is **not** committed. The client is told "success" only for committed entries because only they will survive a leader failure: any majority intersects any other majority.
- Part 3: the leader is down. The nodes `D` and `E` know only `x=1`; if either became the leader the committed entry `x=2` would vanish. So in Raft a candidate gets votes only from nodes whose log is not newer than its own and nodes with a lagging log cannot be elected. The candidates `B` and `C` are admissible: `B` also has the uncommitted `x=3` and a new leader may bring it to commit but may also overwrite it — a client without a success answer must not consider it executed.
- FLP does not hinder practice: Raft guarantees safety (agreement) always and liveness (a decision will be made) when the network and nodes work normally for long enough. Random election timeouts lower the chance of two candidates competing endlessly.

## When to use what

| Approach | Suits | Does not suit, better |
|---|---|---|
| consensus (Raft, Paxos) | configuration, leader election, locks, metadata | a large data stream: consensus slows it down |
| a single machine | small systems | fault tolerance is needed |
| replication without consensus (Dynamo) | high availability, merge is acceptable | a single order is needed |
| databases with built-in Raft (etcd, CockroachDB) | a ready solution | there is no need to write your own algorithm |
| 5 nodes | surviving two failures | 3 nodes suffice and are cheaper |

Comparison: consensus is a "distributed lock with a majority check", the same principle as quorums from [module 05](../05-replication-basics/basics.en.md) but with order and epochs. Real implementations are etcd (Raft) for Kubernetes ([control plane](../../../kubernetes/overview.en.md)), ZooKeeper (Zab) and the general Paxos is analyzed in [module 09](../09-paxos-and-relatives/basics.en.md).

## Try it yourself

1. How many failures does a cluster of 6 nodes survive?
2. Send `x=2` only to `B` and `C` and `x=3` to `B`. Is `x=2` committed?
3. Why can the client not be answered "success" right after a write at the leader?

<details>
<summary>Answers</summary>

1. Two: the majority is 4, as for a cluster of 5 — the sixth node adds no resilience.
2. Yes, `x=2` is on three nodes (`A`, `B`, `C`) — a majority; `x=3` on two — no.
3. The entry exists only on the leader: if it fails the new leader does not know it and a write acknowledged to the client vanishes. "Success" is given after a majority commits.

</details>

## Summary

- Consensus: agreement, validity and termination; FLP does not allow guaranteeing termination in an asynchronous network.
- A majority decides; `2f + 1` nodes survive `f` failures.
- An entry is committed when stored on a majority; only such entries are reported to the client as executed.
- A new leader must know all committed entries; epochs do not let an old leader return.

**Next:** Raft is not the only way to reach consensus. Historically the first and most general was Paxos; its structure and relatives are analyzed in the module [Paxos and relatives](../09-paxos-and-relatives/basics.en.md).

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- Ongaro, Ousterhout. In Search of an Understandable Consensus Algorithm (Extended Version), USENIX ATC 2014 (raft.github.io/raft.pdf)
- Ongaro. Consensus: Bridging Theory and Practice (PhD thesis, Stanford 2014)
- Fischer, Lynch, Paterson. Impossibility of Distributed Consensus with One Faulty Process, JACM 1985
- Lamport. Paxos Made Simple, 2001
- Raft visualization and TLA+ specification (raft.github.io)
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 9 (O'Reilly)
