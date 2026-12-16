---
title: "Quiz: testing distributed systems"
lang: en
track: distributed-systems
kind: module
doc: quiz
slug: 16-testing-distributed-systems
part: 3
tags: [testing, linearizability, jepsen, deterministic-simulation, fault-injection, model-checking, tla-plus, idempotency]
status: draft
updated: 2026-12-16
---

# Quiz: testing distributed systems

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Why one seed for a simulation?

- A) to do without invariants
- B) to reproduce a failure
- C) to speed up the run
- D) to exclude faults

<details><summary>Answer</summary>

**B.** Faults and checks remain.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does a linearizability check of a history verify?

- A) whether there were no network errors
- B) whether replicas are equal at the end
- C) whether a legal order respecting real time exists
- D) whether writes are sorted by timestamp

<details><summary>Answer</summary>

**C.** Convergence at the end is eventual consistency.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What did deduplication do in the simulation?

- A) halved them
- B) nothing
- C) increased the counter
- D) removed all violations

<details><summary>Answer</summary>

**D.** 0 violations of 1000.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is an invariant?

- A) a property true in every state
- B) the test input
- C) the message order
- D) a timeout

<details><summary>Answer</summary>

**A.** It is checked after steps.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What remained after shrinking the schedule?

- A) only losses
- B) one duplicate event
- C) all six
- D) an empty list

<details><summary>Answer</summary>

**B.** A duplicate is enough for the violation.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What did the search find for check-then-set?

- A) a lost message
- B) nothing
- C) both processes in the critical section
- D) a deadlock

<details><summary>Answer</summary>

**C.** A 4-step counterexample.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 The chance to find a bug with `p=0.001` in 1000 runs?

- A) 100%
- B) about 1%
- C) 0.1%
- D) about 63%

<details><summary>Answer</summary>

**D.** `1 - 0.999^1000 ≈ 0.632`.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why is a process pause dangerous?

- A) the node does not know time has passed
- B) the disk is lost
- C) the code changes
- D) DNS stops working

<details><summary>Answer</summary>

**A.** It acts on an old lease or role.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 How should a timed-out operation be recorded?

- A) removed from the history
- B) outcome unknown
- C) as failed
- D) as successful

<details><summary>Answer</summary>

**B.** Otherwise false or missed violations.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What does a TLA+ model not check?

- A) all interleavings of a small model
- B) the shortest counterexample
- C) that the code matches the model
- D) design invariants

<details><summary>Answer</summary>

**C.** The implementation is tested separately.
→ [Expert](expert.en.md)

</details>
