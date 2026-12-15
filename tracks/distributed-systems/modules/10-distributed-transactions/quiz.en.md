---
title: "Quiz: distributed transactions"
lang: en
track: distributed-systems
kind: module
doc: quiz
slug: 10-distributed-transactions
part: 2
tags: [distributed-transactions, two-phase-commit, three-phase-commit, saga, outbox, idempotency, blocking, compensation, atomic-commit]
status: draft
updated: 2026-12-15
---

# Quiz: distributed transactions

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a "yes" vote do in 2PC?

- A) nothing
- B) a promise: the participant can no longer abort alone
- C) commits the transaction
- D) deletes data

<details><summary>Answer</summary>

**B.** See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 2. 🟢 In what state were participants stuck on a coordinator crash?

- A) `init`
- B) `committed`
- C) `aborted`
- D) `prepared`

<details><summary>Answer</summary>

**D.** See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 3. 🟢 How does a saga handle a failure at step three?

- A) compensations of completed steps in reverse order
- B) repeats all steps
- C) a global rollback
- D) ignores it

<details><summary>Answer</summary>

**A.** See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does outbox guarantee?

- A) exactly once
- B) at most once
- C) the write and the event are atomic, delivery "at least once"
- D) global order

<details><summary>Answer</summary>

**C.** See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What happens to 3PC under a partition in the model?

- A) all abort
- B) groups decide differently
- C) all commit
- D) they block

<details><summary>Answer</summary>

**B.** See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What should compensations be like?

- A) one-shot
- B) random
- C) irreversible
- D) idempotent

<details><summary>Answer</summary>

**D.** See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Where should irreversible saga steps go?

- A) last
- B) first
- C) anywhere
- D) not used

<details><summary>Answer</summary>

**A.** ⚠️ From literature. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How many duplicates did outbox give over 20 relay runs?

- A) 0
- B) 200
- C) 19
- D) 219 losses

<details><summary>Answer</summary>

**C.** See [basics](basics.en.md).
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 How does choreography differ from orchestration?

- A) no difference
- B) services react to each other's events
- C) 2PC is needed
- D) no events

<details><summary>Answer</summary>

**B.** See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 10. 🔴 What does Paxos Commit promise?

- A) no participants
- B) fewer messages
- C) a decision without blocking on coordinator failure
- D) saga isolation

<details><summary>Answer</summary>

**C.** ⚠️ From the paper. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>

## 11. 🔴 How does TCC differ from a saga?

- A) the Try step reserves a resource rather than applying it
- B) no difference
- C) no cancel
- D) only one phase

<details><summary>Answer</summary>

**A.** ⚠️ From literature. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>

## 12. 🔴 What achieves "exactly once" on top of outbox?

- A) synchronized clocks
- B) 3PC
- C) the broker's disk
- D) an idempotent consumer

<details><summary>Answer</summary>

**D.** See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>
