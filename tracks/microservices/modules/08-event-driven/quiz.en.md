---
title: "Quiz: Event-driven architecture"
lang: en
track: microservices
kind: module
doc: quiz
slug: 08-event-driven
part: 2
tags: [event-sourcing, cqrs, projection, event-driven, upcasting, snapshot]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Quiz: Event-driven architecture

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which of these is an event?

- A) PayOrder
- B) OrderPaid
- C) GetOrder
- D) CancelOrder

<details><summary>Answer</summary>

**B.** An event is a fact in the past tense; the others are commands or a query.

→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does event sourcing store?

- A) Only the current state
- B) An immutable event log
- C) Only the last event
- D) A database snapshot

<details><summary>Answer</summary>

**B.** The state is obtained by folding the log.

→ [Basics](basics.en.md)

</details>

## 3. 🟢 How do you fix an erroneous event in the log?

- A) Modify it
- B) Delete it
- C) Append a new correcting event
- D) Restart the service

<details><summary>Answer</summary>

**C.** The log is immutable: a correction is a new event.

→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is true about a projection in CQRS?

- [ ] A) It is built from events
- [ ] B) It can be deleted and rebuilt
- [ ] C) It is always instantly consistent with the write side
- [ ] D) It stores the position of processed events

<details><summary>Answer</summary>

**A, B, D.** Reads lag behind writes: eventual consistency.

→ [Basics](basics.en.md)

</details>

## 5. 🟡 What is a snapshot for?

- A) Encryption
- B) So the whole log is not folded on every read
- C) Deleting events
- D) Replacing the log

<details><summary>Answer</summary>

**B.** Take the latest snapshot and apply the events after it; this is an optimisation.

→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 How do you make a projection tolerant of redelivery?

- A) Disable the broker
- B) Write the checkpoint and the result in one transaction, with idempotent updates
- C) Add memory
- D) Shrink the log

<details><summary>Answer</summary>

**B.**

→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why are internal domain events not published outward "as is"?

- A) They are too large
- B) Consumers get tied to the internal model
- C) The broker does not accept them
- D) They are secret

<details><summary>Answer</summary>

**B.** A separate integration contract with a stable schema is needed.

→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does an upcaster do?

- A) Encrypts the event
- B) Converts an old event to the current version on read
- C) Deletes the event
- D) Speeds up the broker

<details><summary>Answer</summary>

**B.**

→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 How can the requirement to delete personal data be met with an immutable log?

- A) Modify events
- B) Keep data outside events or encrypt it with the subject's key and delete the key
- C) Impossible
- D) Delete the whole log

<details><summary>Answer</summary>

**B.** Crypto-shredding or references to data outside the log.

→ [Expert](expert.en.md)

</details>

## 10. 🔴 How do you protect an aggregate from concurrent changes in event sourcing?

<details><summary>Answer</summary>

With optimistic locking: the command carries the expected aggregate version, the write is rejected if the version in the log has already changed; the command is retried or refused.

→ [Expert](expert.en.md)

</details>
