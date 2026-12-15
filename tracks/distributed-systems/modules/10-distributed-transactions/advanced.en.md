---
title: "Distributed transactions: advanced"
lang: en
track: distributed-systems
kind: module
doc: advanced
slug: 10-distributed-transactions
part: 2
tags: [distributed-transactions, two-phase-commit, three-phase-commit, saga, outbox, idempotency, blocking, compensation, atomic-commit]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# Distributed transactions: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## 3PC and why it does not save us

**Three-phase commit** adds a "pre-commit" phase so that on a coordinator crash the participants can decide themselves: if anyone saw a pre-commit — commit, otherwise — abort.

```python
def termination_3pc(states):
    """3PC recovery by a group of participants that cannot reach the coordinator."""
    if "precommitted" in states: return "commit"
    return "abort"                                                          # nobody saw a pre-commit, so nobody could have committed

# the coordinator sent pre-commit to P0 only, then the network split {P0} | {P1, P2}
left, right = termination_3pc(["precommitted"]), termination_3pc(["uncertain", "uncertain"])
print("group {P0}:", left)
print("group {P1, P2}:", right)
print("split-brain:", left != right)
# without a partition (a real crash) every group sees the same or consistent states
print("crash only, everyone sees all states:", termination_3pc(["precommitted", "uncertain", "uncertain"]))
```

```text
group {P0}: commit
group {P1, P2}: abort
split-brain: True
crash only, everyone sees all states: commit
```

On a clean crash the rule works. But under a **network partition**, when only P0 received the pre-commit, the group `{P0}` commits while the group `{P1, P2}` aborts: **disagreement**. 3PC avoids blocking at the price of safety under partitions, which is why it is hardly used in practice. The real solution is **consensus for the commit decision** (Paxos Commit, Spanner transactions over Paxos/Raft; ⚠️ from literature, [module 14](../14-spanner-and-newsql/overview.en.md)): the coordinator stops being a single point of failure.

## Compensations: what counts as a rollback

- A compensation must be **idempotent** (it may be repeated) and, as far as possible, **commutative**.
- Not everything is compensable: a sent email cannot be taken back — such steps are placed **last** (a "pivot" and retriable steps after it) ⚠️ from literature.
- The visibility of intermediate states calls for **semantic locks** (an "in progress" flag) and handling of anomalies (a dirty read between steps).

## Orchestration and choreography

| Approach | How | Pros | Cons |
|---|---|---|---|
| Orchestration | a central service drives the saga | all the logic is visible, easier to debug | a single point of complexity |
| Choreography | services react to each other's events | loose coupling | the logic is scattered, the end-to-end flow is hard to grasp |

## Idempotency and deduplication

Outbox gives "at least once", so the consumer needs an idempotency key (in the model — the order `id`) and **storage of processed keys in the same transaction** as the effect. The link to retries and timeouts — [module 01](../01-fundamentals/advanced.en.md) and [module 03](../03-communication/advanced.en.md).

## An alternative to outbox: change capture

Instead of the relay polling an outbox table, it can read the DB log (change data capture, CDC) ⚠️ from literature. The guarantee is the same: "at least once", order within a key.

## Checklist

- Is a cross-service transaction needed at all? Often service boundaries were drawn badly.
- If 2PC is needed — why, with what lock timeout; who recovers "hung" prepared transactions.
- Compensations are idempotent; irreversible steps go last.
- Events are published through outbox, consumers are idempotent.
- Sagas and outbox are tested by injecting failures between steps ([module 16](../16-testing-distributed-systems/overview.en.md)).

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- Gray, Lamport. Consensus on Transaction Commit, TODS 2006
- Skeen. Nonblocking Commit Protocols, SIGMOD 1981
- Garcia-Molina, Salem. Sagas, SIGMOD 1987
- Richardson. Pattern: Transactional outbox, microservices.io
- Kleppmann. Designing Data-Intensive Applications, глава 9 / chapter 9
