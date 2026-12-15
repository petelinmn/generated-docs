---
title: "Paxos and relatives: expert"
lang: en
track: distributed-systems
kind: module
doc: expert
slug: 09-paxos-and-relatives
part: 2
tags: [paxos, multi-paxos, viewstamped-replication, zab, consensus, proposer, acceptor, ballot, flexible-paxos, livelock]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# Paxos and relatives: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**The safety invariant.** Lamport states it as P2c: if a proposal `(n, v)` is issued, then there is a majority of acceptors such that either none of them accepted a proposal numbered below `n`, or `v` is the value of the highest-numbered proposal below `n` accepted by any of them. Phase 1 gathers exactly this information, and the rule "take the value with the highest number" implements P2c. Verified: removing it gives 3000 of 3000 schedules with two chosen values. ⚠️ The wording is from the paper.

**Persisting a promise and an acceptance.** An acceptor must persist `promised`, `accepted_n`, `accepted_v` before replying; otherwise after a restart it will break its promise and safety is lost. The model keeps everything in memory (⚠️ a simplification, [module 15 of "Database internals"](../../../databases-internals/modules/15-toy-database/expert.en.md)).

**Uniqueness of numbers.** `n = pid + k·N` (verified in code): numbers of different proposers do not coincide; without uniqueness two proposals with the same number could accept different values. ⚠️ From literature.

**Liveness and the leader.** Paxos does not terminate under an endless duel (verified on the "evil" schedule); a stable leading proposer (in Multi-Paxos) removes the duel in normal operation, and leader choice relies on a failure detector ([module 04](../04-failure-detection/expert.en.md)).

**Flexible Paxos.** It is enough for the quorums of **phase 1** and **phase 2** to intersect, not for each to be a majority: phase 2 (frequent) can be small and phase 1 (rare, leader change) large. ⚠️ From literature.

**Fast Paxos and EPaxos.** Fast Paxos lets a client send a write straight to acceptors (in one round trip but with a larger quorum); EPaxos removes the single leader altogether, ordering only **conflicting** commands. ⚠️ From literature.

**Viewstamped Replication.** Primary-copy replication: the view number grows on a change of leader, a write is acknowledged by a majority, a view change gathers logs. Practically close to Raft. ⚠️ From literature.

**Zab.** The ZooKeeper protocol: discovery, synchronization and broadcast phases; preserves the **order** of the leader's transactions. ⚠️ From literature.

**Verification.** For consensus protocols it is customary to write formal specifications (TLA+) and check them by model checking ([module 16](../16-testing-distributed-systems/overview.en.md)); the random schedules in this module are a simplified version.

> ⚠️ Verify: the wording of P2c, Flexible Paxos, Fast Paxos, EPaxos, VR and Zab are described from literature; single-decree Paxos on the model, safety on 3000 schedules, the broken variant, dueling proposers and the majority threshold were verified by running.

## Reference

| Message | From → to | Meaning |
|---|---|---|
| `prepare(n)` | proposer → acceptors | "promise not to accept below `n`" |
| `promise(n, n_acc, v_acc)` | acceptor → proposer | a promise + what is already accepted |
| `accept(n, v)` | proposer → acceptors | "accept `v` with number `n`" |
| `accepted` | acceptor → | a confirmation |

| Indicator | Value (verified) |
|---|---|
| the second proposer wanted `B` | accepted `A` |
| 5, 4, 3 live of 5 | a decision is made |
| 2 live of 5 | no decision |
| 3000 random schedules | 0 safety violations |
| without the "take the accepted" rule | 3000 of 3000 violations |
| the "evil" schedule | no decision in 40 steps |
| a random schedule | 500 of 500, 3 steps on average |

## Gotchas

### Gotcha 1. The "take the accepted" rule is mandatory

Without it 3000 of 3000 schedules choose two values (verified).

### Gotcha 2. The second proposer adopts another's value

Wanted `B`, decided `A` (verified).

### Gotcha 3. Paxos is safe but does not always terminate

The "evil" schedule: no decision in 40 steps (verified).

### Gotcha 4. A minority alive — no decision

2 of 5 alive: `None` (verified).

### Gotcha 5. Numbers must be unique

`pid + k·N`; otherwise different values with one number are possible. ⚠️ From literature.

### Gotcha 6. An acceptor's state to disk

Without it promises are broken after a restart. ⚠️ A model simplification.

## Code review checklist

- [ ] The acceptor's state is persisted to disk before replying.
- [ ] Proposal numbers are unique and monotonic.
- [ ] Phase 2 takes the value with the highest accepted number.
- [ ] Duels are limited: a random delay and a stable leader.
- [ ] The implementation is checked by random schedules and/or a TLA+ model.
- [ ] Quorums intersect (a majority or Flexible Paxos with a check).

## Interview questions

**1. Describe the two phases of Paxos.**

<details><summary>Answer</summary>

Prepare: a promise and the return of what is accepted; Accept: propose a value (the accepted one with the highest number or its own); chosen on a majority.

</details>

**2. What is chosen when the second proposer wanted `B` but `A` was already accepted by a majority?**

<details><summary>Answer</summary>

`A`: phase 1 returned the accepted value and the proposer must take it.

</details>

**3. (Trick) (Trick) What happens if the "take the accepted value" rule is removed?**

<details><summary>Answer</summary>

Safety is violated: 3000 of 3000 schedules chose two values.

</details>

**4. Why are unique proposal numbers needed?**

<details><summary>Answer</summary>

So acceptors can strictly order proposals; `pid + k·N`.

</details>

**5. (Trick) (Trick) Does Paxos guarantee termination?**

<details><summary>Answer</summary>

No (FLP): a duel of proposers can last forever; random delays and a leader help.

</details>

**6. How many acceptors are needed for a decision among 5?**

<details><summary>Answer</summary>

A majority — 3 (verified: with 2 alive there is no decision).

</details>

**7. What is Multi-Paxos?**

<details><summary>Answer</summary>

A Paxos instance per log index; a stable leader executes phase 1 once. ⚠️ From literature.

</details>

**8. How does Raft differ from Multi-Paxos?**

<details><summary>Answer</summary>

A strong leader, a log without holes, strict election rules; the same safety. ⚠️ From literature.

</details>

**9. (Trick) (Trick) Why must an acceptor write its promise to disk?**

<details><summary>Answer</summary>

After a restart without writing it could accept a lower number and break an earlier promise, which breaks safety. ⚠️ From literature.

</details>

**10. What does Flexible Paxos give?**

<details><summary>Answer</summary>

It is enough for the quorums of phases 1 and 2 to intersect: the frequent phase 2 can be made smaller. ⚠️ From literature.

</details>

**11. What are VR and Zab?**

<details><summary>Answer</summary>

Related replication protocols: VR — views and a primary copy, Zab — ZooKeeper's broadcast order. ⚠️ From literature.

</details>

**12. How to test consensus implementations?**

<details><summary>Answer</summary>

Random schedules and fault injection, model checking (TLA+), history analysis; one run is not enough.

</details>

## Cheat sheet

```text
prepare(n) → promise(+accepted); accept(n, v); chosen on a majority
rule: v = the accepted value with the highest number, otherwise its own
always safe, termination not guaranteed (a duel); state to disk; Multi-Paxos: phase 1 once
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- Lamport. Paxos Made Simple, ACM SIGACT News 2001
- Lamport. The Part-Time Parliament, TOCS 1998
- Oki, Liskov. Viewstamped Replication: A New Primary Copy Method to Support Highly-Available Distributed Systems, PODC 1988
- Liskov, Cowling. Viewstamped Replication Revisited, MIT-CSAIL-TR-2012-021
- Junqueira, Reed, Serafini. Zab: High-performance broadcast for primary-backup systems, DSN 2011
- Van Renesse, Altinbuken. Paxos Made Moderately Complex, ACM Computing Surveys 2015
- Howard, Malkhi, Spiegelman. Flexible Paxos: Quorum intersection revisited, 2016
