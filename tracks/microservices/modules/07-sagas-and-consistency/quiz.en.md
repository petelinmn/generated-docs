---
title: "Quiz: Sagas and consistency"
lang: en
track: microservices
kind: module
doc: quiz
slug: 07-sagas-and-consistency
part: 2
tags: [saga, outbox, inbox, compensation, choreography, orchestration, idempotency]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Quiz: Sagas and consistency

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What happens in a saga when the third step fails?

- A) Everything is rolled back by a database transaction
- B) Compensations for the completed steps run in reverse order
- C) The saga ignores the failure
- D) All steps are repeated from the start

<details><summary>Answer</summary>

**B.** The completed steps are compensated from last to first; the failed step is not compensated.

→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is a compensation?

- A) A transaction rollback
- B) A new business action that undoes the result of a step
- C) A retry of a step
- D) Deleting data

<details><summary>Answer</summary>

**B.** For example refunding money or releasing a reservation; intermediate states are visible meanwhile.

→ [Basics](basics.en.md)

</details>

## 3. 🟢 What is wrong with a dual write "to the database, then to the broker"?

- A) It is slower
- B) A failure between the two actions loses the event
- C) A broker cannot be used
- D) It costs more

<details><summary>Answer</summary>

**B.** The change is already saved, but the event is not published, so the other services learn nothing.

→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is true about a transactional outbox?

- [ ] A) The event is written in the same transaction as the data
- [ ] B) A separate process publishes the events
- [ ] C) It guarantees exactly one delivery without idempotency
- [ ] D) Publication gives "at least once"

<details><summary>Answer</summary>

**A, B, D.** The consumer must still be idempotent.

→ [Basics](basics.en.md)

</details>

## 5. 🟡 What is saga choreography?

- A) A central coordinator of the steps
- B) Services react to each other's events with no centre
- C) Two-phase commit
- D) A task queue

<details><summary>Answer</summary>

**B.** There is no coordinator; the process is spread over event handlers.

→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What is the step after which the saga must run to the end called?

- A) Compensatable
- B) Pivot
- C) Retryable
- D) Idle

<details><summary>Answer</summary>

**B.** After the point of no return (for example charging money) only retryable steps remain.

→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Which techniques protect against anomalies without isolation in a saga?

- [ ] A) Semantic locks (a PENDING status)
- [ ] B) Entity version checks
- [ ] C) Commutative updates
- [ ] D) Disabling timeouts

<details><summary>Answer</summary>

**A, B, C.**

→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is the inbox table for?

- A) To store incoming mail
- B) To remember processed messages and absorb duplicates
- C) To speed up the broker
- D) To encrypt

<details><summary>Answer</summary>

**B.** The id and the result are written in one transaction.

→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What is wrong with the order "first mark the outbox record as sent, then publish"?

- A) Nothing
- B) A crash between the two actions loses the event
- C) It is slower
- D) The broker will not accept it

<details><summary>Answer</summary>

**B.** The right order: publish, then mark; a possible duplicate is absorbed by idempotency.

→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why does a saga give no isolation and how does that affect business logic?

<details><summary>Answer</summary>

Intermediate states are visible to other operations (a reservation without payment). Hence statuses (PENDING), semantic locks and versions are introduced, and non-undoable steps go last.

→ [Expert](expert.en.md)

</details>
