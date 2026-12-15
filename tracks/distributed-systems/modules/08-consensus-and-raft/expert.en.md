---
title: "Consensus and Raft: expert"
lang: en
track: distributed-systems
kind: module
doc: expert
slug: 08-consensus-and-raft
part: 2
tags: [consensus, raft, leader-election, log-replication, flp-impossibility, quorum, term, replicated-state-machine, split-vote]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# Consensus and Raft: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**FLP.** In the asynchronous model (no delay bounds) with one possible stop failure there is no deterministic consensus algorithm that always terminates: there is always an execution in which the system stays "undecided". Workarounds: partial synchrony (timeouts), randomness, failure detectors (◇S, [module 04](../04-failure-detection/expert.en.md)). Verified on the model: with identical timeouts no leader was chosen in 400 ticks in any of 200 runs (the symmetry is not broken), with random ones it was. ⚠️ The theorem's wording is from literature.

**Safety and liveness.** Safety (nothing bad) — agreement, never violated at any delays; liveness (something good) — a leader and progress, depend on timing. Raft always chooses safety. ⚠️ From literature.

**The rule for committing entries of earlier terms.** A leader does not commit an earlier-term entry merely by the number of copies: otherwise a scenario is possible (figure 8 of the paper) in which a "committed" entry is then overwritten by a leader of another term. An entry of the **current** term is committed, and preceding ones are committed along with it. In code: `self.log[n - 1][0] == self.term`. ⚠️ From the paper, not demonstrated.

**Log and matching.** `AppendEntries` contains `prev_index` and `prev_term`; a follower refuses if it lacks them; the leader decreases `next_index` and retries (in code: `next_i[src] − 1`). After matching, the follower's conflicting tail is **deleted** (`del self.log[idx - 1:]`): verified in the partition (the entry `lost-write` disappeared at the old leader).

**Persisting state.** Before answering an RPC a node must persist `current_term`, `voted_for` and the log to disk ([`fsync`](../../../databases-internals/modules/15-toy-database/expert.en.md)): otherwise after a restart it would vote again or forget acknowledged entries. The model has none of this (⚠️ a simplification).

**Reads.** A read from the leader without a check may return a stale value if the leader has already been deposed. Solutions: an empty log entry and waiting for its commit (read index), a leader lease by clocks (depends on clocks), a read through the log. ⚠️ From literature.

**Membership change and snapshots.** Joint consensus or adding one node at a time; log snapshots bound its growth. ⚠️ From the paper.

**Raft and Paxos.** Both are equivalent in safety; Raft is more rigidly structured (a strong leader, a log without holes) and easier to implement; Multi-Paxos allows holes and concurrent proposals ([module 09](../09-paxos-and-relatives/overview.en.md)). ⚠️ From literature.

> ⚠️ Verify: the wording of FLP, the rule for committing earlier-term entries, membership changes, snapshots, reads and the comparison with Paxos are described from literature; leader election and change, replication, quorum and the loss of an uncommitted entry on the model, and the role of random timeouts were verified by running.

## Reference

| Message | Content | Reply |
|---|---|---|
| `RequestVote` | term, candidate, last log index and term | a vote (yes/no) |
| `AppendEntries` | term, leader, `prev_index`, `prev_term`, entries, `leader_commit` | success/no, the match index |

| Role | Transition |
|---|---|
| follower → candidate | a timeout with no word from the leader |
| candidate → leader | the votes of a majority |
| any → follower | saw a larger term |

| Indicator | Value (verified) |
|---|---|
| first leader | node 2, term 1 |
| after the leader's failure | node 1, term 2 |
| identical timeouts | no leader in 200 of 200 runs |
| range (10, 11) | average term 1.24, worst 4 |
| a leader without a majority | `commit` does not grow |
| the old leader's uncommitted entry | overwritten |

## Gotchas

### Gotcha 1. Identical timeouts — endless elections

0 of 200 runs chose a leader (verified).

### Gotcha 2. A leader ≠ a commit

Without a majority an entry sits in the log but `commit = 1` (verified).

### Gotcha 3. An uncommitted entry may vanish

`lost-write` was overwritten by `kept-write` (verified).

### Gotcha 4. The old leader does not know it is deposed

It accepted a write in the minority until it saw a larger term (verified).

### Gotcha 5. State must be persisted to disk

Otherwise a repeated vote in the same term is possible. ⚠️ From the paper.

### Gotcha 6. A read from the leader is not always fresh

A deposed leader may return a stale value. ⚠️ From literature.

## Code review checklist

- [ ] An odd number of nodes, the majority does not lie in one failure zone.
- [ ] Only committed entries are acknowledged to clients.
- [ ] State (`term`, `voted_for`, log) is persisted to disk before replying.
- [ ] Election timeouts have a random spread and a margin over latency.
- [ ] Reads are linearizable (read index, lease) or explicitly marked as possibly stale.
- [ ] Cluster membership changes are done safely (one node at a time).

## Interview questions

**1. What is consensus?**

<details><summary>Answer</summary>

Nodes agreeing on one value despite failures; properties: agreement, validity, termination.

</details>

**2. What does FLP state?**

<details><summary>Answer</summary>

In an asynchronous system with one possible failure there is no deterministic consensus algorithm that always terminates. ⚠️ From literature.

</details>

**3. (Trick) (Trick) If FLP forbids it, how do Raft and Paxos work?**

<details><summary>Answer</summary>

They are always safe and get liveness from timeouts and randomness (partial synchrony).

</details>

**4. What is a term in Raft?**

<details><summary>Answer</summary>

A monotonic epoch number; at most one leader per term; a larger term deposes a leader.

</details>

**5. Why random election timeouts?**

<details><summary>Answer</summary>

So candidates do not appear simultaneously and split votes; with identical ones — endless elections (verified).

</details>

**6. (Trick) (Trick) When is an entry considered committed?**

<details><summary>Answer</summary>

When it is on a majority of nodes (and is an entry of the leader's current term); not when the leader wrote it locally.

</details>

**7. Why can't a candidate with a lagging log become a leader?**

<details><summary>Answer</summary>

Nodes vote only for a candidate with an at-least-as-up-to-date log (term, then length); so the leader contains all committed entries.

</details>

**8. What happened to `lost-write` after the partition?**

<details><summary>Answer</summary>

It was not committed and was overwritten by the new leader's log; it was never acknowledged to a client.

</details>

**9. (Trick) (Trick) Can a node vote twice in one term?**

<details><summary>Answer</summary>

It must not: `voted_for` is stored and persisted; without persistence it is possible after a restart. ⚠️ From the paper.

</details>

**10. How many failures does a 5-node cluster survive?**

<details><summary>Answer</summary>

Two (3 of 5 are needed for a majority).

</details>

**11. How to provide a linearizable read?**

<details><summary>Answer</summary>

Read index (confirming leadership with a majority), a leader lease or a read through the log. ⚠️ From literature.

</details>

**12. How does Raft differ from Paxos?**

<details><summary>Answer</summary>

A strong leader and a log without holes, easier to understand and implement; the same safety. ⚠️ From literature.

</details>

## Cheat sheet

```text
Raft: follower/candidate/leader; term; one vote per term; leader — by majority; entry committed — on a majority
vote only for a candidate with an at-least-as-up-to-date log: (last_term, last_index)
leader in the minority: uncommitted is lost; random timeouts; term/voted_for/log — to disk
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- Ongaro, Ousterhout. In Search of an Understandable Consensus Algorithm (Extended Version), USENIX ATC 2014 (raft.github.io/raft.pdf)
- Ongaro. Consensus: Bridging Theory and Practice (PhD thesis, Stanford 2014)
- Fischer, Lynch, Paterson. Impossibility of Distributed Consensus with One Faulty Process, JACM 1985
- Lamport. Paxos Made Simple, 2001
- Raft visualization and TLA+ specification (raft.github.io)
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 9 (O'Reilly)
