---
title: "Replication basics: advanced"
lang: en
track: distributed-systems
kind: module
doc: advanced
slug: 05-replication-basics
part: 1
tags: [replication, primary-backup, chain-replication, quorum, split-brain, fencing-token, state-machine-replication, read-quorum, write-quorum]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# Replication basics: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Chain replication

In **chain replication** the replicas are arranged in a chain: a write enters the **head**, passes along the chain and is acknowledged by the **tail**; reads go to the tail. The tail sees only writes accepted by all, so a read from it is **strongly consistent**; the write load is spread along the chain, and no leader sends data to everyone.

```python
class ChainNode:
    def __init__(self, name): self.name, self.log = name, []

class Chain:
    """Chain replication: writes enter at the head and flow to the tail; the tail acknowledges; reads go to the tail."""
    def __init__(self, names): self.nodes = [ChainNode(n) for n in names]

    def write(self, value):
        for node in self.nodes:                                    # head -> ... -> tail
            node.log.append(value)
        return "ack from " + self.nodes[-1].name

    def read(self):
        return self.nodes[-1].log[-1] if self.nodes[-1].log else None

    def fail(self, name):
        i = [n.name for n in self.nodes].index(name)
        removed = self.nodes.pop(i)                                # the chain is re-linked around the failed node
        return removed.name
```

```python
# (Chain from above)
c = Chain(["head", "mid", "tail"])
print(c.write("a"), "|", c.write("b"), "| read:", c.read())
print("failed:", c.fail("mid"), "| chain is now", [n.name for n in c.nodes], "| read:", c.read())
print(c.write("c"), "| read:", c.read())
c.fail("tail")
print("tail failed; new tail =", c.nodes[-1].name, "| read:", c.read(), "| log:", c.nodes[-1].log)
```

```text
ack from tail | ack from tail | read: b
failed: mid | chain is now ['head', 'tail'] | read: b
ack from tail | read: c
tail failed; new tail = head | read: c | log: ['a', 'b', 'c']
```

After the middle node failed the chain closed around it (`head → tail`), writes `a`, `b` are not lost, and a read returned `b`. After the tail failed, the new tail became the head, which has the full log `['a', 'b', 'c']`. The model is simplified: in a real chain a write is "in flight" between nodes, and when a link fails the neighbors resend what is missing; a coordinator (a separate service) decides who is in the chain. ⚠️ From literature (van Renesse, Schneider, 2004).

## Split brain and fencing tokens

If the [detector](../04-failure-detection/basics.en.md) was wrong or a node "fell asleep" (a pause), **two leaders** may appear, both accepting writes: **split brain**. The protection is an **epoch** (term, fencing token): each new leader gets a larger number, and the storage rejects writes with an old epoch.

```python
class Storage:
    """A storage that remembers the highest epoch (fencing token) it has seen and rejects writes from older epochs."""
    def __init__(self, fencing): self.data, self.max_epoch, self.fencing = [], 0, fencing
    def write(self, epoch, value):
        if self.fencing and epoch < self.max_epoch:
            return "REJECTED (stale epoch %d < %d)" % (epoch, self.max_epoch)
        self.max_epoch = max(self.max_epoch, epoch)
        self.data.append((epoch, value))
        return "ok"
```

```python
# (Storage from above)
for fencing in (False, True):
    s = Storage(fencing)
    print("fencing" if fencing else "no fencing", "->",
          s.write(1, "old primary, before its pause"),
          "|", s.write(2, "new primary elected"),
          "|", s.write(1, "old primary wakes up, still thinks it leads"))
    print("   stored:", s.data)
```

```text
no fencing -> ok | ok | ok
   stored: [(1, 'old primary, before its pause'), (2, 'new primary elected'), (1, 'old primary wakes up, still thinks it leads')]
fencing -> ok | ok | REJECTED (stale epoch 1 < 2)
   stored: [(1, 'old primary, before its pause'), (2, 'new primary elected')]
```

Without fencing the write of the "awakened" old leader was **accepted** and mixed with the new leader's data. With fencing it is rejected: `REJECTED (stale epoch 1 < 2)`. The epoch is the basis of leader election in [Raft](../08-consensus-and-raft/overview.en.md) (where it is called a term).

## Comparing schemes

| Scheme | Read | Write | Failure | Consistency |
|---|---|---|---|---|
| primary-backup (sync) | primary or backups | through the primary | re-election of the primary | strong when reading from the primary |
| primary-backup (async) | possibly stale | through the primary | writes may be lost | eventual |
| chain | from the tail | through the head | chain reconfiguration | strong |
| quorum W/R | R replicas | W replicas | up to `N − max(W,R)` failures | strong when `W + R > N` (with caveats) |

## State machine replication

The general idea: replicas are deterministic **state machines** fed the **same sequence of commands**; then their states match. The task reduces to agreeing on the **order of commands** — this is consensus ([module 08](../08-consensus-and-raft/overview.en.md)). It is the same principle as in Calvin and [WAL replication](../../../databases-internals/modules/11-replication/advanced.en.md).

## Checklist

- Decide what matters more: not losing a write (synchronous) or latency (asynchronous).
- For quorums `W + R > N`, and `W`, `R` are chosen for fault tolerance; an odd `N`.
- Any leader is protected by an epoch: storage rejects old epochs.
- Do not read your own write from an asynchronous replica without guarantees (read-your-writes).
- Monitor replica lag and the size of the forwarding queue.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- van Renesse, Schneider. Chain Replication for Supporting High Throughput and Availability, OSDI 2004
- Gifford. Weighted Voting for Replicated Data, SOSP 1979
- Schneider. Implementing Fault-Tolerant Services Using the State Machine Approach, ACM Computing Surveys 1990
- DeCandia et al. Dynamo: Amazon's Highly Available Key-value Store, SOSP 2007
- Martin Kleppmann. Designing Data-Intensive Applications, chapters 5 and 8 (O'Reilly)
- Python: itertools.combinations
