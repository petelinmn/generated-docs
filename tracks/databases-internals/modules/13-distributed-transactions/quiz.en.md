---
title: "Quiz: distributed transactions"
lang: en
track: databases-internals
kind: module
doc: quiz
slug: 13-distributed-transactions
part: 3
tags: [distributed-transactions, two-phase-commit, saga, prepared-transactions, outbox-pattern, truetime, commit-wait, calvin, idempotency, atomic-commit]
status: draft
updated: 2026-12-28
---

# Quiz: distributed transactions

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does it mean that a participant voted "yes" in 2PC?

- A) the transaction is already committed
- B) it can change its mind
- C) it promised to commit and waits for the decision
- D) it finished work

<details><summary>Answer</summary>

**C.** The promise is written to disk. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 2. 🟢 In what state did participants stay when the coordinator failed after voting?

- A) `PREPARED`
- B) `COMMITTED`
- C) `ABORTED`
- D) `INIT`

<details><summary>Answer</summary>

**A.** They do not know the decision. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does a third session do when trying to change a row of a prepared transaction?

- A) changes it at once
- B) gets an error
- C) sees the old version and writes over it
- D) waits for the decision

<details><summary>Answer</summary>

**D.** Locks are held until `COMMIT PREPARED`. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is the default `max_prepared_transactions`?

- A) 10
- B) 0
- C) 100
- D) 1

<details><summary>Answer</summary>

**B.** `boot_val = 0`. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does a saga do on a failure at the third step?

- A) rolls back a transaction
- B) runs compensations of the completed steps in reverse order
- C) retries the step forever
- D) ignores the failure

<details><summary>Answer</summary>

**B.** `compensate charge card`, then `compensate reserve stock`. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does a saga lack compared with 2PC?

- A) atomicity
- B) compensations
- C) local transactions
- D) isolation: intermediate states are visible

<details><summary>Answer</summary>

**D.** Money is already charged, goods reserved. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How many times was `deliver()` called in the outbox example and how many events did the consumer keep?

- A) 2 times, 1 event
- B) 1 time, 1 event
- C) 2 times, 2 events
- D) 0 times

<details><summary>Answer</summary>

**A.** "At least once" + idempotency. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What delay does commit wait have in the TrueTime example?

- A) none
- B) ≈ ε/2
- C) ≈ 2ε
- D) ≈ 100ε

<details><summary>Answer</summary>

**C.** Acknowledged at 1015 instead of 1000. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What does Calvin achieve instead of agreeing on the result?

- A) locks
- B) clocks
- C) rollback
- D) an agreed order of transactions

<details><summary>Answer</summary>

**D.** Deterministic transactions give the same state. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 10. 🔴 How to avoid the single point of failure of a 2PC coordinator?

- A) increase the timeout
- B) remove the prepare phase
- C) use more participants
- D) replicate the coordinator and participants by consensus (Paxos/Raft)

<details><summary>Answer</summary>

**D.** Spanner does this. ⚠️ From literature. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>

## 11. 🔴 What does "presumed abort" mean?

- A) the absence of a transaction record at the coordinator means abort
- B) all transactions abort
- C) aborts are not logged
- D) abort is impossible

<details><summary>Answer</summary>

**A.** Aborts become cheaper. ⚠️ From literature. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>

## 12. 🔴 What is XA?

- A) a compression algorithm
- B) an index type
- C) a standard interface of a transaction manager to resources for 2PC
- D) a log format

<details><summary>Answer</summary>

**C.** PostgreSQL supports it via `PREPARE TRANSACTION`. ⚠️ From documentation. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>
