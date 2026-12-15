---
title: "Consensus and Raft: advanced"
lang: en
track: distributed-systems
kind: module
doc: advanced
slug: 08-consensus-and-raft
part: 2
tags: [consensus, raft, leader-election, log-replication, flp-impossibility, quorum, term, replicated-state-machine, split-vote]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# Consensus and Raft: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## No majority — no commit

A leader may accept a command into its log but can **commit** it only with a majority. Let us check: first two followers fail (3 of 5 remain — a majority), then the others too:

```python
# (Cluster, Node from above)
c = Cluster(5, seed=1)
c.run(60)
lead = c.leader().id
down = [i for i in c.ids if i != lead][:2]                      # two followers go down: 3 of 5 remain (a majority)
for i in down: c.nodes[i].up = False
c.submit("A"); c.run(15)
print("two followers down:   commit index on the leader =", c.nodes[lead].commit)
for i in c.ids:
    if i not in (lead,):
        if i not in down: c.nodes[i].up = False                  # now kill the others: only the leader remains
c.submit("B"); c.run(15)
print("only the leader left: commit index on the leader =", c.nodes[lead].commit, "(entry B is in its log:", len(c.nodes[lead].log) == 2, ")")
for i in c.ids: c.nodes[i].up = True                             # everybody comes back
c.run(60)
print("after recovery: leader", c.leader().id, "| commit indexes:", {n.id: n.commit for n in c.nodes.values()}, "| log lengths:", {n.id: len(n.log) for n in c.nodes.values()})
```

```text
two followers down:   commit index on the leader = 1
only the leader left: commit index on the leader = 1 (entry B is in its log: True )
after recovery: leader 2 | commit indexes: {0: 2, 1: 2, 2: 2, 3: 2, 4: 2} | log lengths: {0: 2, 1: 2, 2: 2, 3: 2, 4: 2}
```

With three live nodes the entry `A` was committed (`commit = 1`). When only the leader remained, the entry `B` landed in its log (log length 2), but `commit` stayed 1: **one node is not a majority**. After the nodes returned, the leader replicated `B`, and everyone has `commit = 2`, the logs match. Only committed entries may be acknowledged to a client.

## A partition: a leader in the minority

The most instructive scenario: the old leader ended up in the minority and accepts writes without knowing the majority chose a new one.

```python
# (Cluster, Node from above)
c = Cluster(5, seed=1)
c.run(60)
old = c.leader().id
others = [i for i in c.ids if i != old]
minority, majority = [old, others[0]], others[1:]               # the old leader is cut off together with one follower
c.partition(minority, majority)
c.submit("lost-write")                                          # the old leader accepts it but cannot reach a majority
c.run(80)
print("old leader", old, "commit =", c.nodes[old].commit, "| its log:", [e[1] for e in c.nodes[old].log])
new = max((n for n in c.nodes.values() if n.id in majority and n.role == "leader"), key=lambda n: n.term)
print("majority side elected node", new.id, "in term", new.term)
c.submit("kept-write")                                          # goes to the highest-term leader
c.run(30)
c.heal(); c.run(60)
print("after healing: leader node", c.leader().id, "term", c.leader().term, "| old leader role:", c.nodes[old].role)
for n in c.nodes.values():
    print(f"  node {n.id} commit={n.commit} log={[e[1] for e in n.log]}")
```

```text
old leader 2 commit = 0 | its log: ['lost-write']
majority side elected node 1 in term 2
after healing: leader node 1 term 2 | old leader role: follower
  node 0 commit=1 log=['kept-write']
  node 1 commit=1 log=['kept-write']
  node 2 commit=1 log=['kept-write']
  node 3 commit=1 log=['kept-write']
  node 4 commit=1 log=['kept-write']
```

- The old leader (node 2) accepted `lost-write` but could not commit it (`commit = 0`): a majority is unreachable.
- The majority chose a new leader (node 1) in the **higher term** 2 and committed `kept-write`.
- After the network was restored the old leader saw the larger term, **became a follower**, and its **uncommitted entry `lost-write` was overwritten**: all five nodes have the log `['kept-write']`.

This is acceptable because `lost-write` was **never acknowledged to a client** (it was not committed). This is Raft's main guarantee: **committed entries do not vanish**, uncommitted ones may be discarded.

## Why it is safe

Raft maintains invariants (⚠️ wording after the paper by Ongaro and Ousterhout):

| Property | Meaning |
|---|---|
| Election Safety | at most one leader per term |
| Leader Append-Only | a leader only appends to its log |
| Log Matching | if two logs have an entry with the same index and term, the logs are identical up to it |
| Leader Completeness | the leader of term T contains all entries committed in terms before T |
| State Machine Safety | different commands are never applied at the same index |

A key detail of voting in the implementation: a candidate gets a vote **only if its log is at least as up to date** (the term of the last entry is compared, then the length): `(lt, li) >= (my_lt, my_li)`. So a node with a lagging log cannot become a leader, and committed entries are not lost.

## What the model does not show

- **Persisting** `term`, `voted_for` and the log to disk before replying (in the model nodes are not restarted with memory loss) — otherwise a node could vote twice per term.
- **The commit rule**: a leader commits only entries **of its own term** (the code does this: `log[n-1][0] == self.term`); entries of earlier terms are committed indirectly. ⚠️ From the paper (figure 8), not demonstrated.
- **Membership changes**, log **snapshots**, compaction, client idempotency, reads without losing linearizability.

## Checklist

- An odd cluster size: 3 (survives 1 failure), 5 (2 failures).
- Acknowledge to a client only committed entries.
- Choose election timeouts larger than the typical delay and with random spread.
- Persist `term`, `voted_for` and the log to disk (`fsync`, [module 15 of "Database internals"](../../../databases-internals/modules/15-toy-database/basics.en.md)) before replying.
- Do not place a majority of nodes in one failure zone.
- Monitor leader changes: frequent elections signal network problems or overload.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- Ongaro, Ousterhout. In Search of an Understandable Consensus Algorithm (Extended Version), USENIX ATC 2014 (raft.github.io/raft.pdf)
- Ongaro. Consensus: Bridging Theory and Practice (PhD thesis, Stanford 2014)
- Fischer, Lynch, Paterson. Impossibility of Distributed Consensus with One Faulty Process, JACM 1985
- Lamport. Paxos Made Simple, 2001
- Raft visualization and TLA+ specification (raft.github.io)
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 9 (O'Reilly)
