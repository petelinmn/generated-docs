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
updated: 2026-12-15
---

# Consensus and Raft: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Replication basics](../05-replication-basics/basics.en.md), [Failure detection](../04-failure-detection/basics.en.md), [CAP](../07-cap-and-pacelc/basics.en.md) · **Time:** ~3 h

**Consensus** is a problem in which several nodes must **agree on one value**, even if some nodes fail and messages are lost. It is the basis of leader election, a consistent order of log entries, distributed locks and configuration (etcd, ZooKeeper, Consul use consensus). The module covers the **Raft** algorithm (Ongaro, Ousterhout) — an understandable variant of consensus — and implements it in Python 3.14 (about 100 lines) on a deterministic network simulation. Output is copied from runs.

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

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- Ongaro, Ousterhout. In Search of an Understandable Consensus Algorithm (Extended Version), USENIX ATC 2014 (raft.github.io/raft.pdf)
- Ongaro. Consensus: Bridging Theory and Practice (PhD thesis, Stanford 2014)
- Fischer, Lynch, Paterson. Impossibility of Distributed Consensus with One Faulty Process, JACM 1985
- Lamport. Paxos Made Simple, 2001
- Raft visualization and TLA+ specification (raft.github.io)
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 9 (O'Reilly)
